namespace SAZConfigPatcher.Core;

public sealed class SazConfigException : Exception
{
	public SazConfigException(SazConfigErrorCode errorCode, string? path)
		: base(path)
	{
		ErrorCode = errorCode;
		Path = path;
	}

	public SazConfigErrorCode ErrorCode { get; }

	public string? Path { get; }
}
