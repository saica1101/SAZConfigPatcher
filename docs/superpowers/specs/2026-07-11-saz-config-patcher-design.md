# SAZ設定変更ツール設計

## 目的

Steamにインストールされた
`SuddenAttackZeroPoint_Playtest` の設定ファイルを自動検出し、起動前に
解像度関連の値を固定値へ書き換えるCUIツールを作る。

## 対象ファイル

- `display.cfg`
- `Profiles\Player.txt`

## 変更内容

`display.cfg` は次の項目だけ変更する。

- `"screenwidth"` を `"800"` にする
- `"screenHeight"` または `"screenheight"` を `"600"` にする

`Profiles\Player.txt` は次の項目だけ変更する。

- `DisPlayMode` を `0` にする
- `ScreenWidth` を `800` にする
- `ScreenHeight` を `600` にする

その他の行、空行、タブ、`[Language]` セクションは維持する。

## 技術選定

C# / .NET 9 のコンソールアプリとして実装する。Windows上でSteamの
インストール情報を扱いやすく、単体exeとして配布しやすい。

外部NuGetパッケージは追加しない。テストは軽量なコンソール
テストランナーで行い、`dotnet run --project tests/...` だけで検証できる
構成にする。

## 構成

- `src/SAZConfigPatcher.Core`
  - 設定ファイル書き換えとSAZフォルダ探索を担当する
- `src/SAZConfigPatcher`
  - CUI表示、終了コード、例外メッセージを担当する
- `tests/SAZConfigPatcher.Tests`
  - ファイル書き換えと探索ロジックの自動テストを担当する

## SAZフォルダ探索

次の順番で候補を探す。

1. Steamのレジストリからインストールパスを取得する
2. `steamapps\libraryfolders.vdf` からライブラリ候補を取得する
3. 各ライブラリの
   `steamapps\common\SuddenAttackZeroPoint_Playtest` を確認する
4. 見つからない場合は代表的なドライブ配下のSteamライブラリ候補を
   限定的に確認する

探索結果がなければ、ユーザーに対象フォルダが見つからないことを日本語で
表示して終了する。

## エラー処理

対象フォルダ、`display.cfg`、`Profiles\Player.txt` が存在しない場合は
何が不足しているかを表示する。書き込み権限や読み取り失敗も握りつぶさず、
原因を表示する。

## 完了表示

書き換えが成功したら、CUIに変更完了メッセージと対象フォルダを表示する。

