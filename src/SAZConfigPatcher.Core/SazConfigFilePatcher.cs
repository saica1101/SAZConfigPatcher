namespace SAZConfigPatcher.Core;

public static class SazConfigFilePatcher
{
	public static PatchResult PatchInstallDirectory(string installDirectory)
	{
		if (string.IsNullOrWhiteSpace(installDirectory))
		{
			throw new ArgumentException(
				"SAZフォルダのパスが空です。",
				nameof(installDirectory));
		}

		if (!Directory.Exists(installDirectory))
		{
			throw new DirectoryNotFoundException(
				$"SAZフォルダが見つかりません: {installDirectory}");
		}

		var displayPath = Path.Combine(installDirectory, "display.cfg");
		var playerPath = Path.Combine(
			installDirectory,
			"Profiles",
			"Player.txt");

		EnsureFileExists(displayPath);
		EnsureFileExists(playerPath);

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

	private static void EnsureFileExists(string path)
	{
		if (File.Exists(path))
		{
			return;
		}

		throw new FileNotFoundException(
			$"必要な設定ファイルが見つかりません: {path}",
			path);
	}
}
