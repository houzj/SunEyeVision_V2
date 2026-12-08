using System;
using System.Globalization;
using SunEyeVision.Core;
using SevImageData = SunEyeVision.Data.ImageData;

namespace SunEyeVision.Tool.ShellModule.Scripting;

/// <summary>
/// 脚本入口契约（原厂 <c>Script.Methods.IProcessMethods</c>：<c>void Init()</c> / <c>bool Process()</c>）。
/// </summary>
public interface IProcessMethods
{
	void Init();

	bool Process();
}

/// <summary>
/// 像素格式（原厂 <c>Script.Methods.ImagePixelFormate</c>，拼写保留原件）。
/// 取值即平台协议码：MONO8 = 17301505、RGB24 = 35127316。
/// </summary>
public enum ImagePixelFormate : uint
{
	MONO8 = 17301505,
	RGB24 = 35127316
}

/// <summary>
/// 脚本侧图像数据（原厂 <c>Script.Methods.ImageData</c>：Buffer / Width / Height / PixelFormat）。
/// 与端口承载 <see cref="SevImageData"/> 分开：脚本只用像素缓冲与协议码，不接触平台渲染对象。
/// </summary>
public sealed class ImageData
{
	public byte[] Buffer { get; set; } = Array.Empty<byte>();

	public int Width { get; set; }

	public int Height { get; set; }

	public ImagePixelFormate PixelFormat { get; set; }

	internal static ImageData From(SevImageData source)
	{
		// 端口图像可能只带 WPF 像素格式（DetailedPixelFormat=0，如工具直写的 ImageData），
		// 此时按框架既有协议码映射还原 MONO8/RGB24，脚本侧才能拿到有效枚举。
		uint protocol = source.DetailedPixelFormat != 0
			? source.DetailedPixelFormat
			: SevImageData.GetPixelFormatProtocolCode(source.PixelFormat);
		return new ImageData
		{
			Buffer = source.ImageBuffer ?? Array.Empty<byte>(),
			Width = source.Width,
			Height = source.Height,
			PixelFormat = (ImagePixelFormate)protocol
		};
	}

	internal SevImageData ToPortValue()
	{
		if (Width <= 0 || Height <= 0)
		{
			throw new InvalidOperationException($"脚本输出图像宽高非法：{Width}x{Height}");
		}
		if (Buffer == null || Buffer.Length == 0)
		{
			throw new InvalidOperationException("脚本输出图像的像素数据为空");
		}
		string pixFormat = PixelFormat == ImagePixelFormate.RGB24 ? "Rgb24" : "Gray8";
		int expected = PixelFormat == ImagePixelFormate.RGB24 ? Width * Height * 3 : Width * Height;
		if (Buffer.Length != expected)
		{
			throw new InvalidOperationException(
				$"脚本输出图像像素字节数 {Buffer.Length} 与 {Width}x{Height}/{PixelFormat} 不一致（应为 {expected}）");
		}
		SevImageData image = new SevImageData(Width, Height, Buffer, pixFormat)
		{
			DetailedPixelFormat = (uint)PixelFormat
		};
		return image;
	}
}

/// <summary>
/// 脚本变量访问基类（原厂 <c>Script.Methods.ScriptMethods</c>）。
///
/// 取证：原厂 <c>Logic/ShellModule/ScriptDemo.cs</c> 的调用形态——
/// <c>GetIntValue("in0", ref a)</c>、<c>SetIntValue("out0", a)</c>、
/// <c>GetIntArrayValue("in3", ref arr, out count)</c>、<c>SetIntArrayValue("out3", arr, 0, arr.Length)</c>、
/// <c>GetImageValue("in6", ref imagedata)</c>、<c>SetImageValue("out6", imagedata)</c>；
/// <c>Script.Methods.dll</c> 反射清单给出全部重载（返回值统一为错误码 0=成功）。
///
/// 本侧落到 <see cref="ShellScriptVariableBridge"/>：变量名即端口名，读写由模块执行期注入。
/// 本批只实现标注变量（标量 / 数组 / byte[] / IMAGE）；ROI 族与点集见后续批次。
/// </summary>
public abstract class ScriptMethods
{
	/// <summary>错值码：0 表示成功（与原件返回 int 的口径一致）。</summary>
	protected const int Success = 0;

	private ShellScriptRuntimeServices _services;

	private ModuleGroup _currentProcess;

	private VarModule _globalVariable;

	private VarModule _localVariable;

	/// <summary>宿主注入运行时服务（模块查找、变量通道等）；未注入的能力在调用处显式报错。</summary>
	internal void ConfigureServices(ShellScriptRuntimeServices services)
	{
		_services = services;
		_currentProcess = null;
		_globalVariable = null;
		_localVariable = null;
	}

	/// <summary>当前流程（原厂 <c>ScriptMethods.CurrentProcess</c> 字段）。</summary>
	public ModuleGroup CurrentProcess
	{
		get
		{
			if (_currentProcess != null)
			{
				return _currentProcess;
			}
			if (_services?.ResolveModule == null)
			{
				throw new NotSupportedException(
					"脚本访问 CurrentProcess 的通道未注入：当前执行环境没有提供方案模块查找。");
			}
			_currentProcess = new ModuleGroup(_services.ResolveModule);
			return _currentProcess;
		}
	}

	/// <summary>
	/// 全局变量（原厂 <c>ScriptMethods.GlobalVariableModule</c>）：模块 ID 固定 13000
	/// （<c>Script.Methods.decompiled.cs:954</c>）。
	/// </summary>
	public VarModule GlobalVariableModule => _globalVariable ??= new VarModule(
		_services, SunEyeVision.Core.SevScriptVariableChannel.GlobalVariableModuleId);

	/// <summary>
	/// 局部变量（原厂 <c>ScriptMethods.LocalVariable</c>）：模块 ID 由宿主按当前流程/组解析
	/// （<c>Shell_GetLocalVarModuleByID</c>，<c>Script.Algorithm.decompiled.cs:5171</c>）。
	/// </summary>
	public VarModule LocalVariable => _localVariable ??= new VarModule(_services, ResolveLocalVariableModuleId);

	private uint ResolveLocalVariableModuleId()
	{
		if (_services?.ResolveLocalVariableModuleId == null)
		{
			throw new NotSupportedException(
				"脚本访问 LocalVariable 的通道未注入：当前执行环境没有提供局部变量模块解析。");
		}
		return _services.ResolveLocalVariableModuleId();
	}

	/// <summary>
	/// 通信模块（原厂 <c>ScriptMethods.GlobalCommunicateModule</c>，固定 11000）。
	/// 写请求按原厂键格式经 <see cref="SevCommWriteBridge"/> 转给主程序进程的网关；
	/// 通道不可用时 SendData 返回错误码，不伪造成功。
	/// </summary>
	public GlobalCommModule GlobalCommunicateModule => GlobalCommModule.Instance;

	protected static object ReadVariable(string paramName)
	{
		return ShellScriptVariableBridge.Read(paramName);
	}

	protected static void WriteVariable(string key, object value)
	{
		ShellScriptVariableBridge.Write(key, value);
	}

	public int GetIntValue(string paramName, ref int paramValue)
	{
		object raw = ReadVariable(paramName);
		if (raw is null)
		{
			return Success;
		}
		paramValue = Convert.ToInt32(raw, CultureInfo.InvariantCulture);
		return Success;
	}

	public int SetIntValue(string key, int value)
	{
		WriteVariable(key, value);
		return Success;
	}

	public int GetFloatValue(string paramName, ref float paramValue)
	{
		object raw = ReadVariable(paramName);
		if (raw is null)
		{
			return Success;
		}
		paramValue = Convert.ToSingle(raw, CultureInfo.InvariantCulture);
		return Success;
	}

	public int SetFloatValue(string key, float value)
	{
		WriteVariable(key, value);
		return Success;
	}

	public int GetStringValue(string paramName, ref string paramValue)
	{
		object raw = ReadVariable(paramName);
		if (raw is null)
		{
			return Success;
		}
		paramValue = Convert.ToString(raw, CultureInfo.InvariantCulture);
		return Success;
	}

	public int SetStringValue(string key, string value)
	{
		WriteVariable(key, value ?? string.Empty);
		return Success;
	}

	public int GetBytesValue(string paramName, ref byte[] paramValue)
	{
		object raw = ReadVariable(paramName);
		if (raw is null)
		{
			return Success;
		}
		paramValue = raw as byte[] ?? throw new InvalidOperationException(
			$"脚本变量 {paramName} 不是二进制数据（实际 {raw.GetType().Name}）");
		return Success;
	}

	public int SetBytesValue(string key, byte[] value)
	{
		WriteVariable(key, value ?? Array.Empty<byte>());
		return Success;
	}

	public int GetIntArrayValue(string paramName, ref int[] paramValue, ref int arrayCount)
	{
		int[] values = ToIntArray(ReadVariable(paramName));
		paramValue = values;
		arrayCount = values.Length;
		return Success;
	}

	public int SetIntArrayValue(string key, int[] valueArray, int index, int len)
	{
		WriteVariable(key, Slice(valueArray, index, len, key));
		return Success;
	}

	public int GetFloatArrayValue(string paramName, ref float[] paramValue, ref int arrayCount)
	{
		float[] values = ToFloatArray(ReadVariable(paramName));
		paramValue = values;
		arrayCount = values.Length;
		return Success;
	}

	public int SetFloatArrayValue(string key, float[] valueArray, int index, int len)
	{
		WriteVariable(key, Slice(valueArray, index, len, key));
		return Success;
	}

	public int GetStringArrayValue(string paramName, ref string[] paramValue, ref int arrayCount)
	{
		string[] values = ToStringArray(ReadVariable(paramName));
		paramValue = values;
		arrayCount = values.Length;
		return Success;
	}

	public int SetStringArrayValue(string key, string[] valueArray, int index, int len)
	{
		WriteVariable(key, Slice(valueArray, index, len, key));
		return Success;
	}

	public int GetImageValue(string key, ref ImageData imageData)
	{
		object raw = ReadVariable(key);
		if (raw is null)
		{
			return Success;
		}
		if (raw is SevImageData source)
		{
			imageData = ImageData.From(source);
			return Success;
		}
		throw new InvalidOperationException($"脚本变量 {key} 不是图像（实际 {raw.GetType().Name}）");
	}

	public int SetImageValue(string key, ImageData imageData)
	{
		if (imageData is null)
		{
			throw new ArgumentNullException(nameof(imageData));
		}
		WriteVariable(key, imageData.ToPortValue());
		return Success;
	}

	/// <summary>读带角度矩形（原厂 <c>Script.Methods.ScriptMethods.GetRoiboxValue</c>）。</summary>
	public int GetRoiboxValue(string key, ref RoiboxData roiboxData)
	{
		object raw = ReadVariable(key);
		if (raw is null)
		{
			return Success;
		}
		roiboxData = raw as RoiboxData
			?? throw new InvalidOperationException($"脚本变量 {key} 不是带角度矩形（实际 {raw.GetType().Name}）");
		return Success;
	}

	/// <summary>写带角度矩形（原厂 <c>SetRoiboxValue</c>）。</summary>
	public int SetRoiboxValue(string key, RoiboxData roiboxData)
	{
		if (roiboxData is null)
		{
			throw new ArgumentNullException(nameof(roiboxData));
		}
		WriteVariable(key, roiboxData);
		return Success;
	}

	/// <summary>读带角度矩形数组（原厂 <c>GetRoiBoxArrayValue</c>）。</summary>
	public int GetRoiBoxArrayValue(string paramName, ref RoiboxData[] roiboxData, ref int arrayCount)
	{
		object raw = ReadVariable(paramName);
		RoiboxData[] values = AsRoiArray<RoiboxData>(raw, paramName);
		roiboxData = values;
		arrayCount = values.Length;
		return Success;
	}

	/// <summary>写带角度矩形数组（原厂 <c>SetRoiBoxArrayValue</c>，index/len 为区间）。</summary>
	public int SetRoiBoxArrayValue(string key, RoiboxData[] valueArray, int index, int len)
	{
		WriteVariable(key, Slice(valueArray, index, len, key));
		return Success;
	}

	private static T[] AsRoiArray<T>(object raw, string paramName) where T : class
	{
		if (raw is null)
		{
			return new T[0];
		}
		if (raw is T[] typed)
		{
			return typed;
		}
		throw new InvalidOperationException($"脚本变量 {paramName} 不是 {typeof(T).Name}[]（实际 {raw.GetType().Name}）");
	}

	private static object[] Slice<T>(T[] values, int index, int len, string key)
	{
		if (values is null)
		{
			throw new ArgumentNullException(key);
		}
		int start = index < 0 ? 0 : index;
		int count = len < 0 ? values.Length - start : len;
		if (start + count > values.Length)
		{
			throw new ArgumentOutOfRangeException(key, $"脚本写入 {key} 的区间越界：index={index}, len={len}, 数组长度={values.Length}");
		}
		object[] slice = new object[count];
		for (int i = 0; i < count; i++)
		{
			slice[i] = values[start + i];
		}
		return slice;
	}

	private static object[] AsItems(object raw)
	{
		if (raw is null)
		{
			return Array.Empty<object>();
		}
		if (raw is object[] items)
		{
			return items;
		}
		if (raw is Array array && array.GetType() != typeof(byte[]))
		{
			object[] converted = new object[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				converted[i] = array.GetValue(i);
			}
			return converted;
		}
		return new object[1] { raw };
	}

	private static int[] ToIntArray(object raw)
	{
		object[] items = AsItems(raw);
		int[] values = new int[items.Length];
		for (int i = 0; i < items.Length; i++)
		{
			values[i] = items[i] is null ? 0 : Convert.ToInt32(items[i], CultureInfo.InvariantCulture);
		}
		return values;
	}

	private static float[] ToFloatArray(object raw)
	{
		object[] items = AsItems(raw);
		float[] values = new float[items.Length];
		for (int i = 0; i < items.Length; i++)
		{
			values[i] = items[i] is null ? 0f : Convert.ToSingle(items[i], CultureInfo.InvariantCulture);
		}
		return values;
	}

	private static string[] ToStringArray(object raw)
	{
		object[] items = AsItems(raw);
		string[] values = new string[items.Length];
		for (int i = 0; i < items.Length; i++)
		{
			values[i] = Convert.ToString(items[i], CultureInfo.InvariantCulture) ?? string.Empty;
		}
		return values;
	}
}
