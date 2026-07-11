using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace SAZConfigPatcher.Core;

public static class SystemInfoProvider
{
	private const int DisplayDeviceActive = 0x00000001;
	private const int SmCxScreen = 0;
	private const int SmCyScreen = 1;

	public static SystemInfo GetCurrent(string unknownValue)
	{
		return new SystemInfo(
			OperatingSystem: GetOperatingSystem(unknownValue),
			Cpu: GetCpu(unknownValue),
			Gpu: GetGpu(unknownValue),
			Ram: GetRam(unknownValue),
			Resolution: GetResolution(unknownValue));
	}

	private static string GetOperatingSystem(string unknownValue)
	{
		var description = RuntimeInformation.OSDescription.Trim();
		return string.IsNullOrWhiteSpace(description)
			? unknownValue
			: description;
	}

	private static string GetCpu(string unknownValue)
	{
		if (!OperatingSystem.IsWindows())
		{
			return unknownValue;
		}

		using var key = Registry.LocalMachine.OpenSubKey(
			@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
		var value = key?.GetValue("ProcessorNameString")?.ToString()?.Trim();

		return string.IsNullOrWhiteSpace(value)
			? unknownValue
			: value;
	}

	private static string GetGpu(string unknownValue)
	{
		if (!OperatingSystem.IsWindows())
		{
			return unknownValue;
		}

		var activeDevices = new List<string>();
		var fallbackDevices = new List<string>();

		for (uint index = 0; ; index++)
		{
			var displayDevice = CreateDisplayDevice();

			if (!EnumDisplayDevices(null, index, ref displayDevice, 0))
			{
				break;
			}

			var name = displayDevice.DeviceString?.Trim();

			if (string.IsNullOrWhiteSpace(name))
			{
				continue;
			}

			fallbackDevices.Add(name);

			if ((displayDevice.StateFlags & DisplayDeviceActive) != 0)
			{
				activeDevices.Add(name);
			}
		}

		var devices = activeDevices.Count > 0 ? activeDevices : fallbackDevices;
		var value = string.Join(
			", ",
			devices.Distinct(StringComparer.OrdinalIgnoreCase));

		return string.IsNullOrWhiteSpace(value) ? unknownValue : value;
	}

	private static string GetRam(string unknownValue)
	{
		if (!OperatingSystem.IsWindows())
		{
			return unknownValue;
		}

		var memoryStatus = new MemoryStatusEx
		{
			Length = (uint)Marshal.SizeOf<MemoryStatusEx>()
		};

		if (!GlobalMemoryStatusEx(ref memoryStatus)
			|| memoryStatus.TotalPhys == 0)
		{
			return unknownValue;
		}

		var gigabytes = memoryStatus.TotalPhys / 1024d / 1024d / 1024d;
		return $"{gigabytes:0.0} GB";
	}

	private static string GetResolution(string unknownValue)
	{
		if (!OperatingSystem.IsWindows())
		{
			return unknownValue;
		}

		var width = GetSystemMetrics(SmCxScreen);
		var height = GetSystemMetrics(SmCyScreen);

		return width <= 0 || height <= 0
			? unknownValue
			: $"{width} x {height}";
	}

	private static DisplayDevice CreateDisplayDevice()
	{
		return new DisplayDevice
		{
			Size = Marshal.SizeOf<DisplayDevice>()
		};
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GlobalMemoryStatusEx(
		ref MemoryStatusEx buffer);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern bool EnumDisplayDevices(
		string? deviceName,
		uint deviceIndex,
		ref DisplayDevice displayDevice,
		uint flags);

	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int index);

	[StructLayout(LayoutKind.Sequential)]
	private struct MemoryStatusEx
	{
		public uint Length;
		public uint MemoryLoad;
		public ulong TotalPhys;
		public ulong AvailPhys;
		public ulong TotalPageFile;
		public ulong AvailPageFile;
		public ulong TotalVirtual;
		public ulong AvailVirtual;
		public ulong AvailExtendedVirtual;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct DisplayDevice
	{
		public int Size;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string DeviceName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string DeviceString;

		public int StateFlags;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string DeviceId;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string DeviceKey;
	}
}
