using Microsoft.Win32;

namespace SunEyeVision.CodeBuild;

public static class DotnetDetection
{
	public static bool IsDotnet35SP1Installed()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v3.5");
		return registryKey != null && registryKey.GetValue("SP") as int? >= 1;
	}

	public static bool IsDotnet40Installed()
	{
		return true;
	}

	public static bool IsDotnet45Installed()
	{
		return GetDotnet4Release() >= 378389;
	}

	public static bool IsDotnet451Installed()
	{
		return GetDotnet4Release() >= 378675;
	}

	public static bool IsDotnet452Installed()
	{
		return GetDotnet4Release() >= 379893;
	}

	public static bool IsDotnet461Installed()
	{
		return GetDotnet4Release() >= 394254;
	}

	private static int? GetDotnet4Release()
	{
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full"))
		{
			if (registryKey != null)
			{
				return registryKey.GetValue("Release") as int?;
			}
		}
		return null;
	}
}
