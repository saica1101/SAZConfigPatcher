# SAZConfigPatcher

`SuddenAttackZeroPoint_Playtest` の設定ファイルを自動検出して、
解像度関連の設定を書き換えるCUIツールです。

## 変更内容

`display.cfg`

- `"screenwidth"` を `"800"` に変更
- `"screenHeight"` または `"screenheight"` を `"600"` に変更

`Profiles\Player.txt`

- `DisPlayMode` を `0` に変更
- `ScreenWidth` を `800` に変更
- `ScreenHeight` を `600` に変更

その他の設定や `[Language]` セクションは変更しません。

## 表示言語

OSのUI言語が日本語の場合は日本語で表示します。
日本語以外の場合は英語で表示します。

## 実行

```powershell
dotnet run --project src\SAZConfigPatcher\SAZConfigPatcher.csproj
```

ツールはSteamのインストール情報とSteamライブラリ設定から
`SuddenAttackZeroPoint_Playtest` フォルダを探索します。書き換えが完了すると、
対象フォルダと変更済みファイルのパスを表示します。

exeを直接実行した場合、結果を確認できるように最後にキー入力を待ちます。

## テスト

```powershell
dotnet run --project tests\SAZConfigPatcher.Tests\SAZConfigPatcher.Tests.csproj
```

## ビルド

```powershell
dotnet build
```
