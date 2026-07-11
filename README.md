# SAZConfigPatcher

## English

### Overview

SAZConfigPatcher is a CUI tool that automatically finds the
`SuddenAttackZeroPoint_Playtest` folder installed through Steam and updates its
configuration files.

### Usage

Run `SAZConfigPatcher.exe`. The tool searches Steam for
`SuddenAttackZeroPoint_Playtest` and updates the target config files
automatically from the main menu.

### Main Menu

- `1. Automatically update config files`
- `2. Get system information`
- `0. Exit the program`

After running option `1` or `2`, press Enter to return to the main menu.

### Changes

- Changes `screenwidth` and `screenheight` in `display.cfg` to `800x600`
- Changes `DisPlayMode` in `Player.txt` to `0`
- Changes `ScreenWidth` and `ScreenHeight` in `Player.txt` to `800x600`

Other settings, including the `[Language]` section, are not changed.

### System Information

Option `2` displays PC specs for support requests:

- OS
- CPU
- GPU
- RAM
- Desktop resolution

After displaying the information, the tool asks whether to copy the support
template to the clipboard in `y/n` format.

### Display Language

If the OS UI language is Japanese, messages are shown in Japanese.
For all other OS UI languages, messages are shown in English.

### Build

```powershell
dotnet build
```

### Publish

```powershell
dotnet publish src\SAZConfigPatcher\SAZConfigPatcher.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=false -o artifacts\release\win-x64
```

### Test

```powershell
dotnet run --project tests\SAZConfigPatcher.Tests\SAZConfigPatcher.Tests.csproj
```

## Japanese / 日本語

### 概要

SAZConfigPatcher は、Steamにインストールされた
`SuddenAttackZeroPoint_Playtest` フォルダを自動探索し、設定ファイルを
書き換えるCUIツールです。

### 使い方

`SAZConfigPatcher.exe` を実行すると、Steam内の
`SuddenAttackZeroPoint_Playtest` を自動探索し、対象の設定ファイルを
メインメニューから書き換えます。

### メインメニュー

- `1. ファイルの自動書き換えを行う`
- `2. システム情報の取得`
- `0. プログラムを終了する`

`1` または `2` の処理後は、Enterキーを押すとメインメニューに戻ります。

### 変更内容

- `display.cfg` の `screenwidth` と `screenheight` を `800x600` に変更
- `Player.txt` の `DisPlayMode` を `0` に変更
- `Player.txt` の `ScreenWidth` と `ScreenHeight` を `800x600` に変更

その他の設定や `[Language]` セクションは変更しません。

### システム情報

`2` では、サポート要請時に使うPCスペックを表示します。

- OS
- CPU
- GPU
- RAM
- デスクトップ解像度

表示後、サポート用テンプレートをクリップボードへコピーするか
`y/n` 形式で確認します。

### 表示言語

OSのUI言語が日本語の場合は日本語で表示します。
日本語以外の場合は英語で表示します。

### ビルド

```powershell
dotnet build
```

### 配布用ビルド

```powershell
dotnet publish src\SAZConfigPatcher\SAZConfigPatcher.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=false -o artifacts\release\win-x64
```

### テスト

```powershell
dotnet run --project tests\SAZConfigPatcher.Tests\SAZConfigPatcher.Tests.csproj
```
