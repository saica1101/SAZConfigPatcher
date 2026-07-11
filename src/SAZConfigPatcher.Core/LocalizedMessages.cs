using System.Globalization;

namespace SAZConfigPatcher.Core;

public sealed record LocalizedMessages(
	string Title,
	string SearchingInstallDirectory,
	string InstallDirectoryNotFound,
	string PatchCompleted,
	string InstallDirectoryLabel,
	string PatchedFileLabel,
	string PatchFailed,
	string MainMenuTitle,
	string MenuPatchFiles,
	string MenuSystemInfo,
	string MenuExit,
	string MenuPrompt,
	string InvalidMenuSelection,
	string PressEnterToReturn,
	string SystemInfoTitle,
	string SystemInfoSupportNotice,
	string CopySystemInfoPrompt,
	string ClipboardCopied,
	string ClipboardCopyFailed,
	string OperatingSystemLabel,
	string CpuLabel,
	string GpuLabel,
	string RamLabel,
	string ResolutionLabel,
	string UnknownValue,
	string EmptyInstallPath,
	string MissingInstallDirectory,
	string MissingDisplayConfig,
	string MissingPlayerText,
	string UnknownError)
{
	public static LocalizedMessages ForCurrentUiCulture()
	{
		return ForCulture(CultureInfo.CurrentUICulture);
	}

	public static LocalizedMessages ForCulture(CultureInfo culture)
	{
		return IsJapanese(culture) ? Japanese : English;
	}

	public string GetFailureDetail(Exception exception)
	{
		if (exception is not SazConfigException sazException)
		{
			return exception.Message;
		}

		return sazException.ErrorCode switch
		{
			SazConfigErrorCode.InstallDirectoryPathEmpty => EmptyInstallPath,
			SazConfigErrorCode.InstallDirectoryMissing =>
				$"{MissingInstallDirectory}: {sazException.Path}",
			SazConfigErrorCode.DisplayConfigMissing =>
				$"{MissingDisplayConfig}: {sazException.Path}",
			SazConfigErrorCode.PlayerTextMissing =>
				$"{MissingPlayerText}: {sazException.Path}",
			_ => UnknownError
		};
	}

	private static bool IsJapanese(CultureInfo culture)
	{
		return string.Equals(
			culture.TwoLetterISOLanguageName,
			"ja",
			StringComparison.OrdinalIgnoreCase);
	}

	private static readonly LocalizedMessages Japanese = new(
		Title: "SAZ設定変更ツール",
		SearchingInstallDirectory:
			"SuddenAttackZeroPoint_Playtest フォルダを探索しています...",
		InstallDirectoryNotFound:
			"SAZフォルダが見つかりませんでした。Steamのインストール状態を確認してください。",
		PatchCompleted: "設定ファイルの書き換えが完了しました。",
		InstallDirectoryLabel: "SAZフォルダ",
		PatchedFileLabel: "変更済み",
		PatchFailed: "設定ファイルの書き換えに失敗しました。",
		MainMenuTitle: "メインメニュー",
		MenuPatchFiles: "1. ファイルの自動書き換えを行う",
		MenuSystemInfo: "2. システム情報の取得",
		MenuExit: "0. プログラムを終了する",
		MenuPrompt: "実行する処理を選択してください: ",
		InvalidMenuSelection: "無効な選択です。",
		PressEnterToReturn: "Enterキーを押すとメインメニューに戻ります...",
		SystemInfoTitle: "システム情報",
		SystemInfoSupportNotice:
			"SAZ運営へサポートを要請する際に利用してください。",
		CopySystemInfoPrompt:
			"表示したシステム情報をクリップボードへコピーしますか？ (y/n): ",
		ClipboardCopied: "クリップボードへコピーしました。",
		ClipboardCopyFailed: "クリップボードへのコピーに失敗しました。",
		OperatingSystemLabel: "OS",
		CpuLabel: "CPU",
		GpuLabel: "GPU",
		RamLabel: "RAM",
		ResolutionLabel: "デスクトップ解像度",
		UnknownValue: "不明",
		EmptyInstallPath: "SAZフォルダのパスが空です。",
		MissingInstallDirectory: "SAZフォルダが見つかりません",
		MissingDisplayConfig: "必要な設定ファイルが見つかりません",
		MissingPlayerText: "必要な設定ファイルが見つかりません",
		UnknownError: "不明なエラーが発生しました。");

	private static readonly LocalizedMessages English = new(
		Title: "SAZ Config Patcher",
		SearchingInstallDirectory:
			"Searching for the SuddenAttackZeroPoint_Playtest folder...",
		InstallDirectoryNotFound:
			"SAZ folder was not found. Check your Steam installation.",
		PatchCompleted: "Config files were updated successfully.",
		InstallDirectoryLabel: "SAZ folder",
		PatchedFileLabel: "Updated",
		PatchFailed: "Failed to update config files.",
		MainMenuTitle: "Main Menu",
		MenuPatchFiles: "1. Automatically update config files",
		MenuSystemInfo: "2. Get system information",
		MenuExit: "0. Exit the program",
		MenuPrompt: "Select an option: ",
		InvalidMenuSelection: "Invalid selection.",
		PressEnterToReturn: "Press Enter to return to the main menu...",
		SystemInfoTitle: "System Information",
		SystemInfoSupportNotice:
			"Use this information when requesting support from SAZ operations.",
		CopySystemInfoPrompt:
			"Copy the displayed system information to the clipboard? (y/n): ",
		ClipboardCopied: "Copied to the clipboard.",
		ClipboardCopyFailed: "Failed to copy to the clipboard.",
		OperatingSystemLabel: "OS",
		CpuLabel: "CPU",
		GpuLabel: "GPU",
		RamLabel: "RAM",
		ResolutionLabel: "Desktop resolution",
		UnknownValue: "Unknown",
		EmptyInstallPath: "SAZ folder path is empty.",
		MissingInstallDirectory: "SAZ folder was not found",
		MissingDisplayConfig: "Required config file was not found",
		MissingPlayerText: "Required config file was not found",
		UnknownError: "An unknown error occurred.");
}
