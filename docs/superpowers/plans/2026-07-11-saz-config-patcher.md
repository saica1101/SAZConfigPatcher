# SAZ Config Patcher Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** SAZの設定ファイルを自動検出して指定値に書き換えるCUIツールを作る。

**Architecture:** 設定書き換えとフォルダ探索をCoreライブラリへ分離し、
CUIプロジェクトは表示と終了コードだけを扱う。テストは外部パッケージなしの
軽量コンソールランナーで実行する。

**Tech Stack:** C# / .NET 9 / PowerShell / Git

---

### Task 1: プロジェクト構成

**Files:**
- Create: `SAZConfigPatcher.sln`
- Create: `src/SAZConfigPatcher.Core/SAZConfigPatcher.Core.csproj`
- Create: `src/SAZConfigPatcher/SAZConfigPatcher.csproj`
- Create: `tests/SAZConfigPatcher.Tests/SAZConfigPatcher.Tests.csproj`

- [ ] .NET solutionと3プロジェクトを作成する
- [ ] Core参照をCUIとTestsへ追加する
- [ ] `dotnet build` で空構成が通ることを確認する

### Task 2: 設定書き換えロジック

**Files:**
- Create: `tests/SAZConfigPatcher.Tests/Program.cs`
- Create: `src/SAZConfigPatcher.Core/ConfigPatcher.cs`

- [ ] `Player.txt` の3項目だけが変更される失敗テストを書く
- [ ] `display.cfg` の2項目だけが変更される失敗テストを書く
- [ ] テストが想定どおり失敗することを確認する
- [ ] 最小実装でテストを通す
- [ ] 余白やタブを維持するテストを追加する

### Task 3: SAZフォルダ探索

**Files:**
- Modify: `tests/SAZConfigPatcher.Tests/Program.cs`
- Create: `src/SAZConfigPatcher.Core/SazFolderFinder.cs`

- [ ] `libraryfolders.vdf` からライブラリ候補を取得する失敗テストを書く
- [ ] テストが想定どおり失敗することを確認する
- [ ] 最小実装でテストを通す
- [ ] 代表的なSteamライブラリ候補を組み立てる処理を追加する

### Task 4: CUI

**Files:**
- Modify: `src/SAZConfigPatcher/Program.cs`

- [ ] 成功時メッセージと対象パス表示を実装する
- [ ] 未検出やファイル不足の日本語エラーを実装する
- [ ] 終了コードを成功0、失敗1にする

### Task 5: 検証

**Files:**
- Modify: `README.md`

- [ ] `dotnet run --project tests/SAZConfigPatcher.Tests` を実行する
- [ ] `dotnet build` を実行する
- [ ] READMEに使い方とビルド方法を書く
- [ ] `git status` で差分を確認する
- [ ] Conventional Commitsでコミットする

