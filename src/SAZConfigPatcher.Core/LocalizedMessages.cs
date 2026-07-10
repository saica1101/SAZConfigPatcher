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
	string PressAnyKey,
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
		PressAnyKey: "終了するには何かキーを押してください...",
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
		PressAnyKey: "Press any key to exit...",
		EmptyInstallPath: "SAZ folder path is empty.",
		MissingInstallDirectory: "SAZ folder was not found",
		MissingDisplayConfig: "Required config file was not found",
		MissingPlayerText: "Required config file was not found",
		UnknownError: "An unknown error occurred.");
}
