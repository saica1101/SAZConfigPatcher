namespace SAZConfigPatcher.Core;

public enum MainMenuAction
{
	Invalid,
	PatchFiles,
	SystemInfo,
	Exit
}

public static class MainMenu
{
	public static MainMenuAction ParseSelection(string? selection)
	{
		return selection?.Trim() switch
		{
			"1" => MainMenuAction.PatchFiles,
			"2" => MainMenuAction.SystemInfo,
			"0" => MainMenuAction.Exit,
			_ => MainMenuAction.Invalid
		};
	}
}
