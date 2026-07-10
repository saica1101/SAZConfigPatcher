using System.Text;
using SAZConfigPatcher.Core;

Console.OutputEncoding = Encoding.UTF8;

var exitCode = Run();
WaitForKeyBeforeExit();
return exitCode;

static int Run()
{
	try
	{
		Console.WriteLine("SAZ設定変更ツール");
		Console.WriteLine("SuddenAttackZeroPoint_Playtest フォルダを探索しています...");

		var installDirectory = SazFolderFinder.FindInstallDirectory();

		if (installDirectory is null)
		{
			Console.Error.WriteLine(
				"SAZフォルダが見つかりませんでした。Steamのインストール状態を確認してください。");
			return 1;
		}

		var result = SazConfigFilePatcher.PatchInstallDirectory(installDirectory);

		Console.WriteLine("設定ファイルの書き換えが完了しました。");
		Console.WriteLine($"SAZフォルダ: {result.InstallDirectory}");
		Console.WriteLine($"変更済み: {result.DisplayConfigPath}");
		Console.WriteLine($"変更済み: {result.PlayerTextPath}");

		return 0;
	}
	catch (Exception ex) when (IsKnownFailure(ex))
	{
		Console.Error.WriteLine("設定ファイルの書き換えに失敗しました。");
		Console.Error.WriteLine(ex.Message);
		return 1;
	}
}

static bool IsKnownFailure(Exception ex)
{
	return ex is ArgumentException
		or DirectoryNotFoundException
		or FileNotFoundException
		or IOException
		or UnauthorizedAccessException;
}

static void WaitForKeyBeforeExit()
{
	var shouldWait = ConsoleExitPause.ShouldWaitForKey(
		Console.IsInputRedirected);

	if (!shouldWait)
	{
		return;
	}

	Console.WriteLine();
	Console.WriteLine("終了するには何かキーを押してください...");
	Console.ReadKey(intercept: true);
}
