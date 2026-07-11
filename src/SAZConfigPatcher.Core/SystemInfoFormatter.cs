namespace SAZConfigPatcher.Core;

public static class SystemInfoFormatter
{
	public static string FormatDisplay(
		SystemInfo systemInfo,
		LocalizedMessages messages)
	{
		return string.Join(
			Environment.NewLine,
			[
				$"{messages.OperatingSystemLabel}: {systemInfo.OperatingSystem}",
				$"{messages.CpuLabel}: {systemInfo.Cpu}",
				$"{messages.GpuLabel}: {systemInfo.Gpu}",
				$"{messages.RamLabel}: {systemInfo.Ram}",
				$"{messages.ResolutionLabel}: {systemInfo.Resolution}"
			]);
	}

	public static string FormatSupportText(SystemInfo systemInfo)
	{
		return string.Join(
			Environment.NewLine,
			[
				"* In-Game Nickname : ",
				"* 17-digit Steam ID : ",
				"* PC Specs :",
				$"  * OS : {systemInfo.OperatingSystem}",
				$"  * CPU : {systemInfo.Cpu}",
				$"  * GPU : {systemInfo.Gpu}",
				$"  * RAM : {systemInfo.Ram}",
				$"  * Resolution : {systemInfo.Resolution}"
			]);
	}
}
