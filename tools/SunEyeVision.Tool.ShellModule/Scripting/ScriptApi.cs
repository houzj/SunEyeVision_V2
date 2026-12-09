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
		// 原厂参数页在 Loaded 时把自身 IRender 注册到 RenderManager.Instance（ShellRun.xaml.cs:415），
		// 这里把宿主提供的跨进程出口接到同一位置；为空即渲染通道未接入。
		ScriptRenderManager.Instance.SetRenderSink(services?.RenderSink);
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

	/// <summary>
	/// 在参数页右栏显示图像（原厂 <c>ScriptMethods.ShowImage</c>，
	/// <c>Script.Methods.decompiled.cs:1492-1508</c>）：
	/// RGB24 用 <c>Rgb24</c>，其余用 <c>Gray8</c>；<paramref name="imageData"/> 为 null 时
	/// 按原厂口径下发 0×0 空图。
	/// 本侧脚本在服务端进程，渲染出口未接入时抛 <see cref="NotSupportedException"/>，
	/// 不返回 true 冒充已显示。
	/// </summary>
	public bool ShowImage(ImageData imageData)
	{
		if (imageData != null)
		{
			string format = imageData.PixelFormat == ImagePixelFormate.RGB24 ? "Rgb24" : "Gray8";
			return ScriptRenderManager.Instance.ShowImage(imageData.Width, imageData.Height, imageData.Buffer, format);
		}
		return ScriptRenderManager.Instance.ShowImage(0, 0, null, "Gray8");
	}

	/// <summary>
	/// 在参数页右栏绘制图形（原厂 <c>ScriptMethods.DrawShape</c>，
	/// <c>Script.Methods.decompiled.cs:1510-1740</c>）。
	/// 入参类型与原件一致：<see cref="RoiboxData"/> / <see cref="AnnulusData"/> / <see cref="PolygonData"/> /
	/// <see cref="PointData"/> / <see cref="LineData"/> / <see cref="FixtureData"/> / <see cref="CircleData"/> /
	/// <see cref="RectData"/> / <see cref="EllipseData"/> / <c>string</c> / <c>byte[]</c>，标量或数组均可。
	/// 传 <paramref name="shapeConfig"/> 时按原件取值；为 null 时用该形状的原厂默认样式。
	/// 不支持的形状类型按原厂口径返回 false（原件日志记录后返回 false）。
	/// </summary>
	public bool DrawShape(object shapeData, ShapeConfig shapeConfig = null)
	{
		if (shapeData is null)
		{
			// 原厂直接 shapeData.GetType() 会抛空引用；这里给出可读的参数异常，失败语义相同（不返回 true）。
			throw new ArgumentNullException(nameof(shapeData));
		}
		bool result = false;
		Type shapeType = shapeData.GetType();
		if (shapeType == typeof(RoiboxData[]) || shapeType == typeof(RoiboxData))
		{
			RoiboxData[] array = shapeType == typeof(RoiboxData)
				? new RoiboxData[1] { (RoiboxData)shapeData }
				: (RoiboxData[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawRoiBox(array);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.Blue;
				}
				result = DrawRoiBox(array, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeType == typeof(AnnulusData[]) || shapeType == typeof(AnnulusData))
		{
			AnnulusData[] array = shapeType == typeof(AnnulusData)
				? new AnnulusData[1] { (AnnulusData)shapeData }
				: (AnnulusData[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawAnnulus(array);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.Blue;
				}
				result = DrawAnnulus(array, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeType == typeof(PolygonData[]) || shapeType == typeof(PolygonData))
		{
			PolygonData[] array = shapeType == typeof(PolygonData)
				? new PolygonData[1] { (PolygonData)shapeData }
				: (PolygonData[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawPolygon(array);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.Blue;
				}
				if (shapeConfig.FillColor == ShapeColor.None)
				{
					shapeConfig.FillColor = ShapeColor.OrangeRed;
				}
				result = DrawPolygon(array, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeType == typeof(PointData[]) || shapeType == typeof(PointData))
		{
			PointData[] array = shapeType == typeof(PointData)
				? new PointData[1] { (PointData)shapeData }
				: (PointData[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawPoint(array);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawPoint(array, shapeConfig.Color, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeType == typeof(LineData[]) || shapeType == typeof(LineData))
		{
			LineData[] array = shapeType == typeof(LineData)
				? new LineData[1] { (LineData)shapeData }
				: (LineData[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawLine(array);
			}
			else
			{
				bool isThroughLine = shapeConfig is LineConfig lineConfig && lineConfig.IsThroughLine;
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawLine(array, shapeConfig.Color, shapeConfig.Thickness, shapeConfig.Opacity, isThroughLine);
			}
		}
		else if (shapeType == typeof(FixtureData[]) || shapeType == typeof(FixtureData))
		{
			FixtureData[] array = shapeType == typeof(FixtureData)
				? new FixtureData[1] { (FixtureData)shapeData }
				: (FixtureData[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawFixture(array);
			}
			else
			{
				ShapeColor initColor = ShapeColor.LightGreen;
				ShapeColor runColor = ShapeColor.Red;
				if (shapeConfig is FixtureConfig fixtureConfig)
				{
					initColor = fixtureConfig.InitColor;
					runColor = fixtureConfig.RunColor;
				}
				result = DrawFixture(array, initColor, runColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeType == typeof(CircleData[]) || shapeType == typeof(CircleData))
		{
			CircleData[] array = shapeType == typeof(CircleData)
				? new CircleData[1] { (CircleData)shapeData }
				: (CircleData[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawCircle(array);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawCircle(array, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeType == typeof(RectData[]) || shapeType == typeof(RectData))
		{
			RectData[] array = shapeType == typeof(RectData)
				? new RectData[1] { (RectData)shapeData }
				: (RectData[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawRect(array);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawRect(array, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeType == typeof(EllipseData[]) || shapeType == typeof(EllipseData))
		{
			EllipseData[] array = shapeType == typeof(EllipseData)
				? new EllipseData[1] { (EllipseData)shapeData }
				: (EllipseData[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawEllipse(array);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawEllipse(array, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeType == typeof(string[]) || shapeType == typeof(string))
		{
			string[] array = shapeType == typeof(string)
				? new string[1] { (string)shapeData }
				: (string[])shapeData;
			if (array != null && array.Length > 0)
			{
				if (shapeConfig == null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						result = DrawText(array[i]);
					}
				}
				else
				{
					float positionX = 0f;
					float positionY = 0f;
					int fontSize = 10;
					if (shapeConfig is TextConfig textConfig)
					{
						positionX = textConfig.PositionX;
						positionY = textConfig.PositionY;
						fontSize = textConfig.FontSize;
					}
					if (shapeConfig.Color == ShapeColor.None)
					{
						shapeConfig.Color = ShapeColor.LightGreen;
					}
					for (int i = 0; i < array.Length; i++)
					{
						result = DrawText(array[i], positionX, positionY, shapeConfig.Color, fontSize, shapeConfig.Opacity);
					}
				}
			}
		}
		else if (shapeType == typeof(byte[]))
		{
			byte[] byteArray = (byte[])shapeData;
			if (shapeConfig == null)
			{
				result = DrawPointset(byteArray);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawPointset(byteArray, shapeConfig.Color, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		return result;
	}

	private bool DrawRoiBox(RoiboxData[] roiBoxDataArray, ShapeColor color = ShapeColor.Blue, ShapeColor fillColor = ShapeColor.None, double thickness = 2.0, int opacity = 100)
	{
		bool result = false;
		if (roiBoxDataArray != null && roiBoxDataArray.Length > 0)
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			string fill = ScriptRenderManager.ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			for (int i = 0; i < roiBoxDataArray.Length; i++)
			{
				result = ScriptRenderManager.Instance.DrawRect(roiBoxDataArray[i].CenterX, roiBoxDataArray[i].CenterY, roiBoxDataArray[i].Width, roiBoxDataArray[i].Height, roiBoxDataArray[i].Angle, stroke, fill, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawAnnulus(AnnulusData[] annulusDataArray, ShapeColor color = ShapeColor.Blue, ShapeColor fillColor = ShapeColor.None, double thickness = 2.0, int opacity = 100)
	{
		bool result = false;
		if (annulusDataArray != null && annulusDataArray.Length > 0)
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			string fill = ScriptRenderManager.ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			for (int i = 0; i < annulusDataArray.Length; i++)
			{
				result = ScriptRenderManager.Instance.DrawAnnular(annulusDataArray[i].CenterX, annulusDataArray[i].CenterY, annulusDataArray[i].InnerRadius, annulusDataArray[i].OuterRadius, annulusDataArray[i].StartAngle, annulusDataArray[i].AngleExtend, stroke, fill, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawPolygon(PolygonData[] polygonDataArray, ShapeColor color = ShapeColor.Blue, ShapeColor fillColor = ShapeColor.OrangeRed, double thickness = 2.0, int opacity = 50)
	{
		bool result = false;
		if (polygonDataArray != null && polygonDataArray.Length > 0)
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			string fill = ScriptRenderManager.ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			for (int i = 0; i < polygonDataArray.Length; i++)
			{
				result = ScriptRenderManager.Instance.DrawPolygon(polygonDataArray[i].PointXArray, polygonDataArray[i].PointYArray, stroke, fill, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawPoint(PointData[] pointDataArray, ShapeColor color = ShapeColor.LightGreen, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (pointDataArray != null && pointDataArray.Length > 0)
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			for (int i = 0; i < pointDataArray.Length; i++)
			{
				result = ScriptRenderManager.Instance.DrawPoint(pointDataArray[i].PointX, pointDataArray[i].PointY, stroke, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawLine(LineData[] lineDataArray, ShapeColor color = ShapeColor.LightGreen, double thickness = 2.0, int opacity = 100, bool isThroughLine = false)
	{
		bool result = false;
		if (lineDataArray != null && lineDataArray.Length > 0)
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			for (int i = 0; i < lineDataArray.Length; i++)
			{
				result = ScriptRenderManager.Instance.DrawLine(lineDataArray[i].StartPointX, lineDataArray[i].StartPointY, lineDataArray[i].EndPointX, lineDataArray[i].EndPointY, stroke, dThickness, dOpacity, isThroughLine);
			}
		}
		return result;
	}

	private bool DrawFixture(FixtureData[] fixtureDataArray, ShapeColor initColor = ShapeColor.LightGreen, ShapeColor runColor = ShapeColor.Red, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (fixtureDataArray != null && fixtureDataArray.Length > 0)
		{
			string initStroke = ScriptRenderManager.ConvertColor(initColor);
			string runStroke = ScriptRenderManager.ConvertColor(runColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			for (int i = 0; i < fixtureDataArray.Length; i++)
			{
				result = ScriptRenderManager.Instance.DrawPoint(fixtureDataArray[i].InitPointX, fixtureDataArray[i].InitPointY, initStroke, dThickness, dOpacity);
				result = ScriptRenderManager.Instance.DrawPoint(fixtureDataArray[i].RunPointX, fixtureDataArray[i].RunPointY, runStroke, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawCircle(CircleData[] circleDataArray, ShapeColor color = ShapeColor.LightGreen, ShapeColor fillColor = ShapeColor.None, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (circleDataArray != null && circleDataArray.Length > 0)
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			string fill = ScriptRenderManager.ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			for (int i = 0; i < circleDataArray.Length; i++)
			{
				result = ScriptRenderManager.Instance.DrawCircle(circleDataArray[i].CenterX, circleDataArray[i].CenterY, circleDataArray[i].Radius, stroke, fill, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawRect(RectData[] rectDataArray, ShapeColor color = ShapeColor.LightGreen, ShapeColor fillColor = ShapeColor.None, double thickness = 2.0, int opacity = 100)
	{
		bool result = false;
		if (rectDataArray != null && rectDataArray.Length > 0)
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			string fill = ScriptRenderManager.ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			for (int i = 0; i < rectDataArray.Length; i++)
			{
				result = ScriptRenderManager.Instance.DrawRect(rectDataArray[i].CenterX, rectDataArray[i].CenterY, rectDataArray[i].Width, rectDataArray[i].Height, 0f, stroke, fill, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawEllipse(EllipseData[] ellipseDataArray, ShapeColor color = ShapeColor.LightGreen, ShapeColor fillColor = ShapeColor.None, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (ellipseDataArray != null && ellipseDataArray.Length > 0)
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			string fill = ScriptRenderManager.ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			for (int i = 0; i < ellipseDataArray.Length; i++)
			{
				result = ScriptRenderManager.Instance.DrawEllipse(ellipseDataArray[i].CenterX, ellipseDataArray[i].CenterY, ellipseDataArray[i].MajorRadius, ellipseDataArray[i].MinorRadius, ellipseDataArray[i].Angle, stroke, fill, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawText(string text, float positionX = 0f, float positionY = 0f, ShapeColor color = ShapeColor.LightGreen, int fontSize = 10, int opacity = 100)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(text))
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			float x = positionX < 0f ? 0f : positionX;
			float y = positionY < 0f ? 0f : positionY;
			int nFontSize = fontSize;
			int nOpacity = opacity;
			CheckFontSize(ref nFontSize);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			result = ScriptRenderManager.Instance.DrawText(text, x, y, stroke, nFontSize, dOpacity);
		}
		return result;
	}

	private bool DrawPointset(byte[] byteArray, ShapeColor color = ShapeColor.LightGreen, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (byteArray != null && byteArray.Length > 0)
		{
			string stroke = ScriptRenderManager.ConvertColor(color);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = nOpacity / 100.0;
			result = ScriptRenderManager.Instance.DrawPointset(byteArray, stroke, dThickness, dOpacity);
		}
		return result;
	}

	private static void CheckThickness(ref double dThickness)
	{
		if (dThickness < 1.0)
		{
			dThickness = 1.0;
		}
		else if (dThickness > 10.0)
		{
			dThickness = 10.0;
		}
	}

	private static void CheckOpacity(ref int nOpacity)
	{
		if (nOpacity < 0)
		{
			nOpacity = 0;
		}
		else if (nOpacity > 100)
		{
			nOpacity = 100;
		}
	}

	private static void CheckFontSize(ref int nFontSize)
	{
		if (nFontSize < 6)
		{
			nFontSize = 6;
		}
		else if (nFontSize > 72)
		{
			nFontSize = 72;
		}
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
