using System.Text;
using SAZConfigPatcher.Core;

Console.OutputEncoding = Encoding.UTF8;
var messages = LocalizedMessages.ForCurrentUiCulture();

var exitCode = Run(messages);
WaitForKeyBeforeExit(messages);
return exitCode;

static int Run(LocalizedMessages messages)
{
	try
	{
		Console.WriteLine(messages.Title);
		Console.WriteLine(messages.SearchingInstallDirectory);

		var installDirectory = SazFolderFinder.FindInstallDirectory();

		if (installDirectory is null)
		{
			Console.Error.WriteLine(messages.InstallDirectoryNotFound);
			return 1;
		}

		var result = SazConfigFilePatcher.PatchInstallDirectory(installDirectory);

		Console.WriteLine(messages.PatchCompleted);
		Console.WriteLine(
			$"{messages.InstallDirectoryLabel}: {result.InstallDirectory}");
		Console.WriteLine(
			$"{messages.PatchedFileLabel}: {result.DisplayConfigPath}");
		Console.WriteLine(
			$"{messages.PatchedFileLabel}: {result.PlayerTextPath}");

		return 0;
	}
	catch (Exception ex) when (IsKnownFailure(ex))
	{
		Console.Error.WriteLine(messages.PatchFailed);
		Console.Error.WriteLine(messages.GetFailureDetail(ex));
		return 1;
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

static void WaitForKeyBeforeExit(LocalizedMessages messages)
{
	var shouldWait = ConsoleExitPause.ShouldWaitForKey(
		Console.IsInputRedirected);

	if (!shouldWait)
	{
		return;
	}

	Console.WriteLine();
	Console.WriteLine(messages.PressAnyKey);
	Console.ReadKey(intercept: true);
}
