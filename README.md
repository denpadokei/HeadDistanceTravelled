# HeadDistanceTravelled

[![Build and Release](https://github.com/denpadokei/HeadDistanceTravelled/actions/workflows/build-and-release.yml/badge.svg)](https://github.com/denpadokei/HeadDistanceTravelled/actions/workflows/build-and-release.yml)

HMD と左右の手の移動距離をプレイ中に記録し、ゲーム中のフローティングスクリーンとメニュー画面に表示する MOD です。曲ごとの履歴をデータベースに保存し、手動計測（Start / Stop / Reset）にも対応しています。

## 機能

- HMD の移動距離を記録し、頭上（HMD の少し上）のフローティングスクリーンに表示
- 左右それぞれの手の移動距離を記録し、手の位置を起点にしたフローティングスクリーンに表示
- メニュー画面の **HeadDistanceTravelled** から履歴ビューを開ける
  - メイン: HMD の累計距離と左右の手の累計距離
  - 左: 今日（ゲーム起動日以降）の HMD 移動距離
  - 右: 手動計測の Start / Stop / Reset、計測状態、計測中の合計距離
- フローティングスクリーンに表示する距離の種類を「曲 / 今日 / 合計 / 手動計測」から選択
- 最初のノートから最後のノートまでの間だけ記録（ライトショーなどで距離が増えない）
- ポーズ中と FPFC（一人称視点）中は記録しない
- 曲終了時に曲名・難易度・ビートマップ特性・距離を LiteDB に保存
- 手のトラッキングが切れている間は、その手の距離を加算せずスクリーンにも表示しない

## 動作環境

| 項目 | 内容 |
| --- | --- |
| Beat Saber | 1.40.8 |
| 依存 MOD | BSIPA 4.3.5 / SiraUtil 3.2.0 / System.Buffers 4.6.0 |

## インストール

1. Beat Saber を 1.40.8 に合わせる (BSManager などのバージョン管理ツールを推奨)
2. BSIPA と上記の依存 MOD をインストールする
3. [Releases](https://github.com/denpadokei/HeadDistanceTravelled/releases) から `HeadDistanceTravelled-3.0.1-bs1.40.8.zip` をダウンロードし、`Plugins` と `Libs` フォルダをゲームフォルダへ上書きコピーする

zip には `Plugins/HeadDistanceTravelled.dll`、`Plugins/System.Buffers.manifest`、`Libs/System.Buffers.dll` が含まれます。

## 使い方

- プレイ中、HMD の移動距離が頭上のスクリーンに表示されます。手の移動距離は左右それぞれの手元に表示されます。
- 表示したくない場合は設定で `ShowDistanceOnHMD` / `ShowHandDistance` を false にしてください。ゲーム内の設定からも切り替えられます（反映は次のプレイから）。
- メニューの **HeadDistanceTravelled** ボタンから履歴ビューを開けます。メインビューには左右の手の累計移動距離が表示されます（ハンドトラッキングが切れている場合、手のスクリーンには何も表示されません）。
- 右側のビューで **Start** を押すと手動計測を開始し、**Stop** で終了、**Reset** で新しいセッションを開始します。計測中の曲は同じセッションとして合計されます。
- 距離データは `Application.persistentDataPath/HMDDistance.litedb` に保存されます。

## 設定

設定は `UserData/HeadDistanceTravelled.json` に保存されます。ゲーム内の Mod Settings の **HeadDistanceTravelled** から変更できます。

| 項目 | 型 | 既定値 | 説明 |
| --- | --- | --- | --- |
| ShowDistanceOnHMD | bool | true | HMD の頭上に移動距離を表示する |
| ShowHandDistance | bool | true | 左右の手に移動距離のフローティングスクリーンを表示する |
| DisplayViews | list | Main, Left, Right | メニューに表示するビュー（`Main` / `Left` / `Right`） |
| DistanceTypeValue | enum | Song | スクリーンに表示する距離の種類（`Song` / `Today` / `Total` / `Manual`） |
| MeasurementStatusValue | enum | NotMeasuring | 手動計測の状態（`Measuring` / `NotMeasuring`）。通常はゲーム内の Start / Stop で変更 |

## ビルド

```powershell
git clone https://github.com/denpadokei/HeadDistanceTravelled.git
cd HeadDistanceTravelled
dotnet build .\HeadDistanceTravelled\HeadDistanceTravelled.csproj -c Release
```

`BeatSaberDir` に Beat Saber のインストール先を設定すると、ゲームの参照アセンブリを解決できます。プロジェクトは `netstandard2.1` で、LiteDB 5.0.21 のソースを同梱してビルドします。

GitHub Actions の `build-and-release.yml` が push ごとにビルドし、`X.X.X` 形式のタグを push するとリリースを作成します。

## ライセンス

MIT License（`LICENSE`）。同梱する LiteDB は MIT License です（`LiteDB-5.0.21/LICENSE`）。
