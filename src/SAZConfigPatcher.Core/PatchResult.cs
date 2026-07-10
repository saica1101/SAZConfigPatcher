namespace SAZConfigPatcher.Core;

public sealed record PatchResult(
	string InstallDirectory,
	string DisplayConfigPath,
	string PlayerTextPath);
