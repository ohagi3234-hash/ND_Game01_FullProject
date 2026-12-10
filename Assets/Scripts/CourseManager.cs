using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// コース進行を管理する。シーンをまたいで現在のコース番号を保持する。
// コース1のボスを倒すとコース2へ進み、コース2のボスを倒すと全クリになる。
public class CourseManager : MonoBehaviour
{
    public static CourseManager Instance { get; private set; }

    // 現在のコース番号（1から始まる）。シーンを読み直しても値は残る。
    public static int CurrentCourse = 1;
    public const int MaxCourse = 2;

    public static bool IsLastCourse { get { return CurrentCourse >= MaxCourse; } }

    // コースごとの設定値。コース1は今まで通りの値。
    public static float BossHealth { get { return CurrentCourse == 1 ? 300f : 500f; } }
    public static float FireInterval { get { return CurrentCourse == 1 ? 1.35f : 0.95f; } }
    public static float EnemyBulletSpeed { get { return CurrentCourse == 1 ? 3.1f : 4.2f; } }
    public static float BossMoveSpeed { get { return CurrentCourse == 1 ? 1.15f : 1.6f; } }
    public static float BossMoveAmplitude { get { return CurrentCourse == 1 ? 1.05f : 1.4f; } }
    public static string CourseLabel { get { return "COURSE " + CurrentCourse; } }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // シーンに Course Manager が無ければ作る。
    // 既存の Main.unity を開いたままでも、ボス撃破時にここから作られる。
    public static void EnsureExists()
    {
        if (Instance != null) return;

        GameObject go = new GameObject("Course Manager");
        go.AddComponent<CourseManager>();
    }

    // ボス撃破時に呼ぶ。コース2へ進むか、全クリにするかを決める。
    public void OnBossDefeated()
    {
        if (IsLastCourse)
        {
            GameHUD.ShowMessage("ALL CLEAR!");
            return;
        }

        CurrentCourse++;
        GameHUD.ShowMessage("BOSS DEFEATED!  COURSE 2 START!");
        StartCoroutine(ReloadAfterDelay(2.5f));
    }

    IEnumerator ReloadAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 最初から遊び直す時に使う。Play を止めてもう一度 Play すると自動で 1 に戻る。
    public static void ResetCourse()
    {
        CurrentCourse = 1;
    }
}
