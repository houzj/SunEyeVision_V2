using System;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

internal static class ShellIIDGuid
{
	public static Guid IShellItem2 = new Guid("7E9FB0D3-919F-4307-AB2E-9B1860310C93");

	public static Guid IShellFolder = new Guid("000214E6-0000-0000-C000-000000000046");

	public static Guid IStream = new Guid("0000000c-0000-0000-C000-000000000046");

	public static Guid IStreamAsync = new Guid("fe0b6665-e0ca-49b9-a178-2b5cb48d92a5");
}
