# Beacon Pines 日本語化パッチ

『Beacon Pines』の Windows 版（Steam）を日本語で遊ぶための非公式パッチです。動作確認版は **Build 20277995 / x64** です。

[紹介とスクリーンショット](https://zarame0141.github.io/Beacon-Pines-JP/) ・ [パッチのダウンロード](https://github.com/zarame0141/Beacon-Pines-JP/releases/latest/download/BeaconPines-JP.zip) ・ [Steam ストア](https://store.steampowered.com/app/1269640/Beacon_Pines/)

## 導入方法

1. ゲームを終了し、Steam ライブラリで Beacon Pines を右クリックして「管理」→「ローカルファイルを閲覧」を開きます。
2. フォルダーの中にもう一つ「Beacon Pines」があれば開き、**Beacon Pines.exe** を探します。
3. Releases の **BeaconPines-JP.zip** を展開し、中の BepInEx フォルダー、winhttp.dll、doorstop_config.ini、.doorstop_version、BeaconJP-README.txt を実行ファイルと同じ場所にコピーします。GitHub の「Source code」は開発用です。
4. Steam から起動します。言語の切り替えは不要です。冒頭で「親愛なる読者のあなたへ」と表示されれば適用されています。

同名ファイルや既存の MOD がある場合は、上書きせずに競合を確認してください。パッチ単体は通信せず、翻訳モデルも不要です。ゲーム本体と Steam の起動条件は変わりません。

## 翻訳範囲と確認状況

会話、本の文章、吹き出し、やること、チャーム、分岐の選択肢、メニュー、設定画面などに対応します。辞書は表記違いを含めて 7,301 件です。PLaMo 3 Translate 2B GGUF で翻訳し、Gemma 4 E4B で校正した後、一部を手作業で調整しました。

1280×720 で序文、第1章冒頭の会話、ポーズメニュー、設定、二択・三択のチャーム計3組を確認しました。分岐はテスト用に直接呼び出しました。全編・全分岐の通しプレイは未確認です。誤訳、口調の揺れ、改行や表示の乱れが残る可能性があります。音声、画像内の文字、スタッフロールなどは英語が残ります。ゲームの更新で適用できなくなる場合があります。

## 英語に戻すには

ゲームを終了し、導入時に追加した上記5項目をゲームフォルダーの外へ移してください。導入前からあったファイルやセーブデータは削除しないでください。

## 不具合の報告

[Issues](https://github.com/zarame0141/Beacon-Pines-JP/issues) にゲームのビルド番号、パッチの版、場面、表示された文章と再現手順をお知らせください。個人情報が写っていないか確認し、物語の核心に触れる内容にはネタバレの注意書きをお願いします。

## 配布内容とクレジット

ゲーム本体、英語の台本、セーブ、翻訳モデルは含みません。辞書 ja.tsv は原文の SHA-256 と訳文をタブで区切った UTF-8 ファイルです。インストール用 ZIP 内の BepInEx/plugins/BeaconJP にあります。

- フォントは BIZ UDPGothic Regular（SIL OFL 1.1）です。ライセンスは OFL-BIZ-UDPGothic.txt にあります。
- BepInEx 5.4.23.6、UnityDoorstop 4.6.0、HarmonyX、Mono.Cecil、MonoMod、Unity 2021.3.45f2 向け Mono 標準ライブラリを使用します。各ライセンスは同梱の Notices にあります。UnityDoorstop の対応ソースは同じリリースの UnityDoorstop-4.6.0-source.zip から取得できます。
- プラグインを再ビルドする場合は Windows SDK と .NET Framework 4.x のある環境で、PowerShell から `./src/build.ps1 -Game "実行ファイルのあるフォルダー" -Patch "配布ZIPの展開先"` を実行してください。出力先は src/BeaconJP.dll です。

[Beacon Pines](https://www.fellowtravellerpresskit.com/beacon-pines) は Hiding Spot Games 開発、Fellow Traveller 販売の作品です。ゲームと掲載画像の権利は各権利者に帰属します。本パッチは開発元・販売元とは関係のない非公式のファン制作物です。
