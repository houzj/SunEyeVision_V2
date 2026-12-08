using System;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ShellModule.Scripting;

/// <summary>
/// 脚本 pointset 变量与模块端口之间的转换。
///
/// 取证：原厂 <c>GenerateUserPropertyCs</c>（Script.Support.decompiled.cs:790）把 <c>pointset</c>
/// 属性生成为 <c>byte[]</c>；隐藏方法 <c>Conceal.InternalMethods.Get/SetContourPointArrayValue(String, Byte[]&amp;/Byte[])</c>
/// 负责点集块与字节的互转。端口承载是 chunk（与工具侧点集输出同形态）。
/// </summary>
internal static class ShellScriptPointSetBridge
{
	/// <summary>读点集输入：chunk 取原始字节，已是 byte[] 则原样返回。</summary>
	internal static byte[] Read(SevIO port, uint executeCount)
	{
		object raw = port.GetValue(executeCount, 0);
		if (raw is null)
		{
			return Array.Empty<byte>();
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			return chunk.GetData() ?? Array.Empty<byte>();
		}
		if (raw is byte[] bytes)
		{
			return bytes;
		}
		throw new NotSupportedException(
			$"点集输入变量 {port.Name} 的值类型不受支持：{raw.GetType().Name}");
	}

	/// <summary>
	/// 写点集输出：字节块装入 chunk 发到端口。返回非托管缓冲指针，
	/// 由调用方在本轮结果上报后释放（chunk.GetData 直接按指针读）。
	/// </summary>
	internal static IntPtr Write(SevIO port, byte[] buffer, Action<SevIO, object[]> publish)
	{
		if (buffer is null || buffer.Length == 0)
		{
			throw new InvalidOperationException($"点集输出变量 {port.Name} 的字节块为空");
		}
		IntPtr pointer = Marshal.AllocHGlobal(buffer.Length);
		Marshal.Copy(buffer, 0, pointer, buffer.Length);
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
		// 与工具侧点集输出一致：先按公开入口绑定指针（内部置 IsMemory=true），
		// 再置回 false 让 GetData 直接按指针复制；跨进程由结果通道搬进命名共享内存。
		chunk.SetSharedMemoryReference(null, pointer, buffer.Length);
		chunk.IsMemory = false;
		publish(port, new object[] { chunk });
		return pointer;
	}
}
