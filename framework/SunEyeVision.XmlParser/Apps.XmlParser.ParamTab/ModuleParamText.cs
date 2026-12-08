using System;
using System.Text;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 模块二进制文本参数读写（原厂 StringUtil.UTF8GetBytesPadZero / UTF8GetString 的口径：
/// UTF-8 编码后补一个 0 字节，读取时截到第一个 0）。
/// 数据排序的 InputText/SortText、数据分类的 InputText/ClassText/GroupText/ConditionText/IsIncompatible
/// 在原厂都是 IUserBytesData 二进制参数。
/// </summary>
internal static class ModuleParamText
{
	internal static string Read(SevModule module, string key)
	{
		if (module == null)
		{
			return string.Empty;
		}
		byte[] raw;
		try
		{
			raw = ((IUserBytesData)module.Params)[key];
		}
		catch (Exception)
		{
			// 参数尚未写入（新建模块）：按空串处理。
			return string.Empty;
		}
		if (raw == null || raw.Length == 0)
		{
			return string.Empty;
		}
		string text = Encoding.UTF8.GetString(raw);
		int zero = text.IndexOf('\0');
		return zero >= 0 ? text.Substring(0, zero) : text;
	}

	internal static void Write(SevModule module, string key, string text)
	{
		if (module == null)
		{
			return;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
		byte[] buffer = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
		((IUserBytesData)module.Params)[key] = buffer;
	}
}
