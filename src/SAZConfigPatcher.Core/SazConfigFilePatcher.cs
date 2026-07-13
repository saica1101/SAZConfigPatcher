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

		var playerPath = Path.Combine(
			installDirectory,
			"Profiles",
			"Player.txt");

		EnsureFileExists(playerPath, SazConfigErrorCode.PlayerTextMissing);

		var playerContent = File.ReadAllText(playerPath);

		File.WriteAllText(
			playerPath,
			ConfigPatcher.PatchPlayerText(playerContent));

		return new PatchResult(installDirectory, playerPath);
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
