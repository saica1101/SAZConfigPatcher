using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace SAZConfigPatcher.Core;

public static partial class SazFolderFinder
{
	public const string InstallFolderName = "SuddenAttackZeroPoint_Playtest";

	public static IReadOnlyList<string> BuildCandidateInstallPaths(
		string? steamRoot,
		string? libraryFoldersContent)
	{
		var libraryRoots = new List<string>();

		if (!string.IsNullOrWhiteSpace(steamRoot))
		{
			libraryRoots.Add(NormalizePath(steamRoot));
		}

		if (!string.IsNullOrWhiteSpace(libraryFoldersContent))
		{
			libraryRoots.AddRange(ParseLibraryRoots(libraryFoldersContent));
		}

		return libraryRoots
			.Where(root => !string.IsNullOrWhiteSpace(root))
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.Select(BuildInstallPath)
			.ToArray();
	}

	public static string? FindInstallDirectory()
	{
		foreach (var candidate in BuildCandidateInstallPaths())
		{
			if (Directory.Exists(candidate))
			{
				return candidate;
			}
		}

		return null;
	}

	public static IReadOnlyList<string> BuildCandidateInstallPaths()
	{
		var steamRoots = GetSteamRootsFromRegistry();
		var candidates = new List<string>();

		foreach (var steamRoot in steamRoots)
		{
			candidates.AddRange(BuildCandidateInstallPaths(
				steamRoot,
				ReadLibraryFolders(steamRoot)));
		}

		candidates.AddRange(BuildFallbackCandidates());

		return candidates
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToArray();
	}

	private static IReadOnlyList<string> ParseLibraryRoots(string content)
	{
		var roots = new List<string>();
		var matches = LibraryPathRegex().Matches(content);

		foreach (Match match in matches)
		{
			var value = match.Groups["path"].Value;
			roots.Add(NormalizePath(value.Replace(@"\\", @"\")));
		}

		return roots;
	}

	private static string? ReadLibraryFolders(string steamRoot)
	{
		var path = Path.Combine(steamRoot, "steamapps", "libraryfolders.vdf");

		if (!File.Exists(path))
		{
			return null;
		}

		return File.ReadAllText(path);
	}

	private static IReadOnlyList<string> GetSteamRootsFromRegistry()
	{
		if (!OperatingSystem.IsWindows())
		{
			return [];
		}

		var roots = new List<string>();
		AddRegistryValue(
			roots,
			Registry.CurrentUser,
			@"Software\Valve\Steam",
			"SteamPath");
		AddRegistryValue(
			roots,
			Registry.LocalMachine,
			@"SOFTWARE\WOW6432Node\Valve\Steam",
			"InstallPath");
		AddRegistryValue(
			roots,
			Registry.LocalMachine,
			@"SOFTWARE\Valve\Steam",
			"InstallPath");

		return roots
			.Where(root => !string.IsNullOrWhiteSpace(root))
			.Select(NormalizePath)
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToArray();
	}

	private static void AddRegistryValue(
		List<string> roots,
		RegistryKey baseKey,
		string keyPath,
		string valueName)
	{
		if (!OperatingSystem.IsWindows())
		{
			return;
		}

		using var key = baseKey.OpenSubKey(keyPath);
		var value = key?.GetValue(valueName)?.ToString();

		if (!string.IsNullOrWhiteSpace(value))
		{
			roots.Add(value);
		}
	}

	private static IEnumerable<string> BuildFallbackCandidates()
	{
		if (!OperatingSystem.IsWindows())
		{
			yield break;
		}

		foreach (var drive in DriveInfo.GetDrives())
		{
			if (!drive.IsReady)
			{
				continue;
			}

			var root = drive.RootDirectory.FullName;
			var libraryRoots = new[]
			{
				Path.Combine(root, "Program Files (x86)", "Steam"),
				Path.Combine(root, "Program Files", "Steam"),
				Path.Combine(root, "Steam"),
				Path.Combine(root, "SteamLibrary")
			};

			foreach (var libraryRoot in libraryRoots)
			{
				yield return BuildInstallPath(libraryRoot);
			}
		}
	}

	private static string BuildInstallPath(string libraryRoot)
	{
		return Path.Combine(
			libraryRoot,
			"steamapps",
			"common",
			InstallFolderName);
	}

	private static string NormalizePath(string path)
	{
		return path.Replace('/', Path.DirectorySeparatorChar);
	}

	[GeneratedRegex(
		"\"path\"\\s+\"(?<path>[^\"]+)\"",
		RegexOptions.IgnoreCase)]
	private static partial Regex LibraryPathRegex();
}
