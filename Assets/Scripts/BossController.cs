using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BossController : MonoBehaviour
{
    [SerializeField] GameObject enemyBulletPrefab;
    [SerializeField] float maxHealth = 300f;
    [SerializeField] float fireInterval = 1.35f;
    [SerializeField] float spawnOffset = 0.7f;
    [SerializeField] float normalBulletDamage = 8f;
    [SerializeField] float moveSpeed = 1.15f;
    [SerializeField] float moveAmplitude = 1.05f;

    float health;
    float fireTimer;
    Vector3 startPosition;
    bool defeated;

    // UI表示用に現在のHPと最大HPを公開
    public float Health { get { return health; } }
    public float MaxHealth { get { return maxHealth; } }

    void Start()
    {
        // コース2では CourseManager の設定値で上書きする。コース1は今まで通り。
        maxHealth = CourseManager.BossHealth;
        fireInterval = CourseManager.FireInterval;
        moveSpeed = CourseManager.BossMoveSpeed;
        moveAmplitude = CourseManager.BossMoveAmplitude;

        health = maxHealth;
        startPosition = transform.position;
        fireTimer = 0.7f;
    }

    void Update()
    {
        // 上下にゆらゆら移動させる
        float offsetY = Mathf.Sin(Time.time * moveSpeed) * moveAmplitude;
        transform.position = startPosition + Vector3.up * offsetY;

        // 一定時間ごとに弾を発射
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            FireAtPlayer();
            fireTimer = fireInterval;
        }
    }

    // プレイヤーの方向を狙って弾を撃つ
    void FireAtPlayer()
    {
        if (!enemyBulletPrefab) return;

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (!player) return;

        Vector2 dir = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
        Vector3 spawn = transform.position + (Vector3)(dir * spawnOffset);
        Instantiate(enemyBulletPrefab, spawn, Quaternion.identity);
    }

    // ダメージ処理
    public void TakeDamage(float damage)
    {
        if (defeated) return;

        health = Mathf.Max(0f, health - damage);
        if (health <= 0f)
        {
            // 同じフレームに複数の弾が当たっても撃破処理は一度だけ行う
            defeated = true;
            // コース1ならコース2へ進み、コース2なら全クリになる
            CourseManager.EnsureExists();
            CourseManager.Instance.OnBossDefeated();
            Destroy(gameObject);
        }
    }

    // プレイヤーの通常弾が当たった時の判定
    void OnTriggerEnter2D(Collider2D other)
    {
        NormalBullet normal = other.GetComponent<NormalBullet>();
        if (normal)
        {
            TakeDamage(normal.Damage);
            Destroy(normal.gameObject);
        }
    }
}
