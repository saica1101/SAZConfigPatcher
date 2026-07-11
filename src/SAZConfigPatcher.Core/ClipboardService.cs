using System.Runtime.InteropServices;
using System.Text;

namespace SAZConfigPatcher.Core;

public static class ClipboardService
{
	private const uint CfUnicodeText = 13;
	private const uint GmemMoveable = 0x0002;

	public static bool TrySetText(string text, out string? errorMessage)
	{
		errorMessage = null;

		if (!OperatingSystem.IsWindows())
		{
			errorMessage = "Clipboard is supported only on Windows.";
			return false;
		}

		if (!OpenClipboard(IntPtr.Zero))
		{
			errorMessage = "Could not open the clipboard.";
			return false;
		}

		var handle = IntPtr.Zero;

		try
		{
			if (!EmptyClipboard())
			{
				errorMessage = "Could not clear the clipboard.";
				return false;
			}

			var bytes = Encoding.Unicode.GetBytes(text + '\0');
			handle = GlobalAlloc(GmemMoveable, (UIntPtr)bytes.Length);

			if (handle == IntPtr.Zero)
			{
				errorMessage = "Could not allocate clipboard memory.";
				return false;
			}

			var pointer = GlobalLock(handle);

			if (pointer == IntPtr.Zero)
			{
				errorMessage = "Could not lock clipboard memory.";
				return false;
			}

			try
			{
				Marshal.Copy(bytes, 0, pointer, bytes.Length);
			}
			finally
			{
				GlobalUnlock(handle);
			}

			if (SetClipboardData(CfUnicodeText, handle) == IntPtr.Zero)
			{
				errorMessage = "Could not set clipboard data.";
				return false;
			}

			handle = IntPtr.Zero;
			return true;
		}
		finally
		{
			if (handle != IntPtr.Zero)
			{
				GlobalFree(handle);
			}

			CloseClipboard();
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool OpenClipboard(IntPtr newOwner);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool EmptyClipboard();

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr SetClipboardData(uint format, IntPtr memory);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool CloseClipboard();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GlobalAlloc(uint flags, UIntPtr bytes);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GlobalLock(IntPtr memory);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GlobalUnlock(IntPtr memory);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GlobalFree(IntPtr memory);
}
