using System.Text.RegularExpressions;

namespace SAZConfigPatcher.Core;

public static partial class ConfigPatcher
{
	public const string TargetWidth = "800";
	public const string TargetHeight = "600";
	public const string TargetDisplayMode = "0";

	public static string PatchDisplayConfig(string content)
	{
		var patched = ReplaceQuotedSetting(
			content,
			"screenwidth",
			TargetWidth);

		return ReplaceQuotedSetting(
			patched,
			"screenheight",
			TargetHeight);
	}

	public static string PatchPlayerText(string content)
	{
		var patched = ReplacePlainSetting(
			content,
			"DisPlayMode",
			TargetDisplayMode);

		patched = ReplacePlainSetting(patched, "ScreenWidth", TargetWidth);
		return ReplacePlainSetting(patched, "ScreenHeight", TargetHeight);
	}

	private static string ReplaceQuotedSetting(
		string content,
		string key,
		string value)
	{
		var pattern = "^(?<prefix>\\s*\"" +
			Regex.Escape(key) +
			"\"\\s*\"\\s*)[^\"]*(?<suffix>\"[^\\r\\n]*)(?<lineEnd>\\r?)$";

		return Regex.Replace(
			content,
			pattern,
			$"${{prefix}}{value}${{suffix}}${{lineEnd}}",
			RegexOptions.IgnoreCase | RegexOptions.Multiline);
	}

	private static string ReplacePlainSetting(
		string content,
		string key,
		string value)
	{
		var pattern = "^(?<prefix>\\s*" +
			Regex.Escape(key) +
			"\\s*=\\s*)\\S+(?<suffix>[^\\r\\n]*)(?<lineEnd>\\r?)$";

		return Regex.Replace(
			content,
			pattern,
			$"${{prefix}}{value}${{suffix}}${{lineEnd}}",
			RegexOptions.Multiline);
	}
}
