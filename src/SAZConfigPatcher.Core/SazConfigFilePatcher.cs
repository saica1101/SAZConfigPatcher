namespace SAZConfigPatcher.Core;

public static class SazConfigFilePatcher
{
	public static PatchResult PatchInstallDirectory(string installDirectory)
	{
		if (string.IsNullOrWhiteSpace(installDirectory))
		{
			throw new SazConfigException(
				SazConfigErrorCode.InstallDirectoryPathEmpty,
				installDirectory);
		}

		if (!Directory.Exists(installDirectory))
		{
			throw new SazConfigException(
				SazConfigErrorCode.InstallDirectoryMissing,
				installDirectory);
		}

		var displayPath = Path.Combine(installDirectory, "display.cfg");
		var playerPath = Path.Combine(
			installDirectory,
			"Profiles",
			"Player.txt");

		EnsureFileExists(displayPath, SazConfigErrorCode.DisplayConfigMissing);
		EnsureFileExists(playerPath, SazConfigErrorCode.PlayerTextMissing);

		var displayContent = File.ReadAllText(displayPath);
		var playerContent = File.ReadAllText(playerPath);

		File.WriteAllText(
			displayPath,
			ConfigPatcher.PatchDisplayConfig(displayContent));
		File.WriteAllText(
			playerPath,
			ConfigPatcher.PatchPlayerText(playerContent));

		return new PatchResult(installDirectory, displayPath, playerPath);
	}

	private static void EnsureFileExists(string path, SazConfigErrorCode errorCode)
	{
		if (File.Exists(path))
		{
			return;
		}

		throw new SazConfigException(errorCode, path);
	}
}
