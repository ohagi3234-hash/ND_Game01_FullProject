# CourseManager

対象スクリプト：`Assets/Scripts/CourseManager.cs`

## 役割

コース進行を管理します。コース1のボスを倒すとコース2へ進み、コース2のボスを倒すと全クリになります。

## 処理の流れ

1. `CurrentCourse` は静的なコース番号で、1から始まります。シーンを読み直しても値は残ります。
2. ボスを倒すと `BossController` が `CourseManager.Instance.OnBossDefeated()` を呼びます。
3. コース1なら `CurrentCourse` を2に増やし、「BOSS DEFEATED!  COURSE 2 START!」を表示して、2.5秒後に同じシーンを読み直します。
4. 読み直したシーンでは、ボスと敵弾がコース2の設定値で作り直されます。
5. コース2なら「ALL CLEAR!」を表示して終わります。最初から遊び直す時は、Playを止めてもう一度Playしてください。

## コースごとの設定値

| 項目 | コース1 | コース2 |
| --- | --- | --- |
| ボスHP | 300 | 500 |
| 発射間隔 | 1.35秒 | 0.95秒 |
| 敵弾の速さ | 3.1 | 4.2 |
| ボスの移動速度 | 1.15 | 1.6 |
| ボスの移動幅 | 1.05 | 1.4 |

数値を変えたい時は、`CourseManager.cs` の `BossHealth` などの行を変更してください。

## 関連クラス

ボスのHPと攻撃は [BossController](BossController.md)、敵弾の速さは [EnemyBullet](EnemyBullet.md)、画面のコース表示は [GameHUD](GameHUD.md) が担当します。
