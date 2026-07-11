using System.Text;
using SAZConfigPatcher.Core;

Console.OutputEncoding = Encoding.UTF8;
var messages = LocalizedMessages.ForCurrentUiCulture();

return RunMainMenu(messages);

static int RunMainMenu(LocalizedMessages messages)
{
	while (true)
	{
		WriteMainMenu(messages);
		var selection = Console.ReadLine();

		if (selection is null)
		{
			return 0;
		}

		switch (MainMenu.ParseSelection(selection))
		{
			case MainMenuAction.PatchFiles:
				RunPatchFiles(messages);
				WaitForEnterBeforeMenu(messages);
				break;
			case MainMenuAction.SystemInfo:
				RunSystemInfo(messages);
				WaitForEnterBeforeMenu(messages);
				break;
			case MainMenuAction.Exit:
				return 0;
			default:
				Console.WriteLine(messages.InvalidMenuSelection);
				WaitForEnterBeforeMenu(messages);
				break;
		}
	}
}

static void WriteMainMenu(LocalizedMessages messages)
{
	Console.WriteLine();
	Console.WriteLine(messages.Title);
	Console.WriteLine(messages.MainMenuTitle);
	Console.WriteLine(messages.MenuPatchFiles);
	Console.WriteLine(messages.MenuSystemInfo);
	Console.WriteLine(messages.MenuExit);
	Console.Write(messages.MenuPrompt);
}

static void RunPatchFiles(LocalizedMessages messages)
{
	try
	{
		Console.WriteLine();
		Console.WriteLine(messages.SearchingInstallDirectory);

		var installDirectory = SazFolderFinder.FindInstallDirectory();

		if (installDirectory is null)
		{
			Console.Error.WriteLine(messages.InstallDirectoryNotFound);
			return;
		}

		var result = SazConfigFilePatcher.PatchInstallDirectory(
			installDirectory);

		Console.WriteLine(messages.PatchCompleted);
		Console.WriteLine(
			$"{messages.InstallDirectoryLabel}: {result.InstallDirectory}");
		Console.WriteLine(
			$"{messages.PatchedFileLabel}: {result.DisplayConfigPath}");
		Console.WriteLine(
			$"{messages.PatchedFileLabel}: {result.PlayerTextPath}");
	}
	catch (Exception ex) when (IsKnownFailure(ex))
	{
		Console.Error.WriteLine(messages.PatchFailed);
		Console.Error.WriteLine(messages.GetFailureDetail(ex));
	}
}

static void RunSystemInfo(LocalizedMessages messages)
{
	Console.WriteLine();
	Console.WriteLine(messages.SystemInfoTitle);
	Console.WriteLine(messages.SystemInfoSupportNotice);
	Console.WriteLine();

	var systemInfo = SystemInfoProvider.GetCurrent(messages.UnknownValue);
	Console.WriteLine(SystemInfoFormatter.FormatDisplay(systemInfo, messages));
	Console.WriteLine();

	AskToCopySystemInfo(systemInfo, messages);
}

static void AskToCopySystemInfo(
	SystemInfo systemInfo,
	LocalizedMessages messages)
{
	while (true)
	{
		Console.Write(messages.CopySystemInfoPrompt);
		var input = Console.ReadLine();

		if (input is null)
		{
			return;
		}

		var answer = input.Trim().ToLowerInvariant();

		if (answer is "n" or "no")
		{
			return;
		}

		if (answer is not ("y" or "yes"))
		{
			Console.WriteLine(messages.InvalidMenuSelection);
			continue;
		}

		var text = SystemInfoFormatter.FormatSupportText(systemInfo);

		if (ClipboardService.TrySetText(text, out var errorMessage))
		{
			Console.WriteLine(messages.ClipboardCopied);
			return;
		}

		Console.WriteLine(messages.ClipboardCopyFailed);

		if (!string.IsNullOrWhiteSpace(errorMessage))
		{
			Console.WriteLine(errorMessage);
		}

		return;
	}
}

static bool IsKnownFailure(Exception ex)
{
	return ex is ArgumentException
		or DirectoryNotFoundException
		or FileNotFoundException
		or SazConfigException
		or IOException
		or UnauthorizedAccessException;
}

static void WaitForEnterBeforeMenu(LocalizedMessages messages)
{
	var shouldWait = ConsoleExitPause.ShouldWaitForKey(
		Console.IsInputRedirected);

	if (!shouldWait)
	{
		return;
	}

	Console.WriteLine();
	Console.WriteLine(messages.PressEnterToReturn);
	Console.ReadLine();
}
