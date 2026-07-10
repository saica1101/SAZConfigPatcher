namespace SAZConfigPatcher.Core;

public static class ConsoleExitPause
{
	public static bool ShouldWaitForKey(bool isInputRedirected)
	{
		return !isInputRedirected;
	}
}
