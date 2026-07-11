namespace SAZConfigPatcher.Core;

public sealed record SystemInfo(
	string OperatingSystem,
	string Cpu,
	string Gpu,
	string Ram,
	string Resolution);
