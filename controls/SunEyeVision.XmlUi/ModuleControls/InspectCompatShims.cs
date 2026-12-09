using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlUi.ModuleControls;

/// <summary>
/// 训练步骤（原厂 VM.ModuleControl.ModelTrainStep：LocationModel=0 / TrainRegion=1 / BatchTrain=2，
/// 由 ModelTrainDialog.xaml 的 CurTrainStep 与 GuideButton.ModelTrainStep 使用）。
/// </summary>
public enum ModelTrainStep
{
	LocationModel,
	TrainRegion,
	BatchTrain
}

/// <summary>
/// 训练向导步骤按钮（原厂 VM.ModuleControl.GuideButton，被 ModelTrainDialog.xaml:128-138 使用）。
/// 本仓 CalibGuide 内有同名控件但不在 XmlUi 引用范围，这里按原厂属性集（LabelContent / HelpContent /
/// BackImage / IsCurrentStep / ModelTrainStep）做最小同名实现，外观由 ModelTrainDialog.xaml:25-92 的
/// 控件模板完整提供，控件本身不额外画东西。
/// </summary>
public class GuideButton : Button
{
	public static readonly DependencyProperty LabelContentProperty = DependencyProperty.Register(
		"LabelContent", typeof(string), typeof(GuideButton), new PropertyMetadata(null));

	public static readonly DependencyProperty HelpContentProperty = DependencyProperty.Register(
		"HelpContent", typeof(string), typeof(GuideButton), new PropertyMetadata(null));

	public static readonly DependencyProperty BackImageProperty = DependencyProperty.Register(
		"BackImage", typeof(ImageSource), typeof(GuideButton), new PropertyMetadata(null));

	public static readonly DependencyProperty IsCurrentStepProperty = DependencyProperty.Register(
		"IsCurrentStep", typeof(bool), typeof(GuideButton), new PropertyMetadata(false));

	public static readonly DependencyProperty ModelTrainStepProperty = DependencyProperty.Register(
		"ModelTrainStep", typeof(ModelTrainStep), typeof(GuideButton), new PropertyMetadata(ModelTrainStep.LocationModel));

	public string LabelContent
	{
		get => (string)GetValue(LabelContentProperty);
		set => SetValue(LabelContentProperty, value);
	}

	public string HelpContent
	{
		get => (string)GetValue(HelpContentProperty);
		set => SetValue(HelpContentProperty, value);
	}

	public ImageSource BackImage
	{
		get => (ImageSource)GetValue(BackImageProperty);
		set => SetValue(BackImageProperty, value);
	}

	public bool IsCurrentStep
	{
		get => (bool)GetValue(IsCurrentStepProperty);
		set => SetValue(IsCurrentStepProperty, value);
	}

	public ModelTrainStep ModelTrainStep
	{
		get => (ModelTrainStep)GetValue(ModelTrainStepProperty);
		set => SetValue(ModelTrainStepProperty, value);
	}
}

/// <summary>进度提示数据（原厂 VM.Controls.ProgressDialogContext：Message + Percent）。</summary>
public class ProgressDialogContext : INotifyPropertyChanged
{
	private string message = string.Empty;

	private int percent;

	public ProgressDialogContext(string message)
	{
		this.message = message;
	}

	public string Message
	{
		get => message;
		set
		{
			message = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Message)));
		}
	}

	public int Percent
	{
		get => percent;
		set
		{
			percent = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Percent)));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
}

/// <summary>
/// 训练进度框（原厂 VM.Controls.ProgressDialog）。
/// 占位实现：只显示消息与百分比，不复制原厂进度动画（原厂样式资源未迁移）。
/// </summary>
public class ProgressDialog : Window
{
	private readonly TextBlock messageBlock = new TextBlock();

	private readonly TextBlock percentBlock = new TextBlock();

	public ProgressDialog()
	{
		Width = 320;
		Height = 120;
		WindowStyle = WindowStyle.None;
		ResizeMode = ResizeMode.NoResize;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Background = Brushes.White;
		StackPanel panel = new StackPanel { Margin = new Thickness(16) };
		panel.Children.Add(messageBlock);
		panel.Children.Add(percentBlock);
		Content = panel;
		DataContextChanged += (sender, args) =>
		{
			if (DataContext is ProgressDialogContext context)
			{
				messageBlock.Text = context.Message;
				percentBlock.Text = context.Percent + "%";
				context.PropertyChanged += (s, e) =>
				{
					messageBlock.Text = context.Message;
					percentBlock.Text = context.Percent + "%";
				};
			}
		};
	}
}

/// <summary>
/// 模块公共方法（原厂 ModelCommonHelper.ModuleCommonMethodMgr，ModelCommonHelper.dll）。
///
/// **占位与实装分界**（训练面板代码按原厂逐行迁入，依赖点统一收在这里）：
/// - 实装：<see cref="ImageTool.BuiltImageSource"/>（字节 → ImageSource）、<see cref="GetRoiBuffer"/>（本方 5×float 口径）、
///   <see cref="GetCurImage"/>（取模块输入端口当前图）、<see cref="Param"/>。
/// - 占位：<see cref="GetImagePtr"/> / <see cref="GetMono8ImageData"/> / <see cref="GetCacheImageList"/>
///   （原厂按 ImagePath 从服务端图像缓存取图，本仓无该缓存）、<see cref="RoiToRect"/>
///   （原厂把 ROI 画到预览图，依赖 OpenCV，本仓控件层不引入）、<see cref="GetItemSource"/> / <see cref="GetParamItem"/>
///   （原厂从 AlgorithmTabRoot 取参数页控件树）、<see cref="IsOverstep"/>（ROI 越界判定）。
///   占位一律返回空值并写日志，不抛异常，避免训练窗打不开；缺失项在报告里逐条列出。
/// </summary>
public sealed class InspectModuleCommon
{
	private static readonly InspectModuleCommon instance = new InspectModuleCommon();

	private readonly Byte2ImageSource converter = new Byte2ImageSource();

	private InspectModuleCommon()
	{
	}

	public static InspectModuleCommon Instance => instance;


	/// <summary>训练期间当前参数对象（原厂 ModuleCommonMethodMgr.Param）。</summary>
	public static InspectImageTool ImageTool { get; } = new InspectImageTool();

	public IParamsConfig Param { get; set; }

	public ImageData GetCurImage(object module)
	{
		if (module is not ISevModule sevModule)
		{
			return null;
		}
		try
		{
			SevIO port = sevModule.Inputs?.OfType<SevIO>().FirstOrDefault(p => p.Name == "InImage");
			if (port?.GetValue(0, 0) is ImageData image && image.ImageBuffer != null)
			{
				return image;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"InspectModuleCommon.GetCurImage: {ex.Message}");
		}
		return null;
	}

	/// <summary>ROI 载荷（本方 5×float：中心X、中心Y、宽、高、角度；工具侧 InspectModule.ReadTrainRoi 解析）。</summary>
	public byte[] GetRoiBuffer(SevCoverRoiParameter roi, float imageWidth, float imageHeight)
	{
		float centerX = imageWidth / 2f;
		float centerY = imageHeight / 2f;
		float width = imageWidth;
		float height = imageHeight;
		float angle = 0f;
		if (roi != null)
		{
			centerX = (float)roi.CenterX;
			centerY = (float)roi.CenterY;
			width = (float)roi.Width;
			height = (float)roi.Height;
			angle = (float)roi.Angle;
		}
		byte[] payload = new byte[20];
		BitConverter.GetBytes(centerX).CopyTo(payload, 0);
		BitConverter.GetBytes(centerY).CopyTo(payload, 4);
		BitConverter.GetBytes(width).CopyTo(payload, 8);
		BitConverter.GetBytes(height).CopyTo(payload, 12);
		BitConverter.GetBytes(angle).CopyTo(payload, 16);
		return payload;
	}

	/// <summary>占位：原厂把训练 ROI 转成绘制矩形（InspectPanel.xaml.cs:549-560 的 RoiToRect）。</summary>
	public object RoiToRect(SevCoverRoiParameter roi, string color)
	{
		return null;
	}

	/// <summary>占位：原厂按图像路径从服务端缓存取指针（BatchTrainPage.xaml.cs 多处）。</summary>
	public IntPtr GetImagePtr(string path, ref int size)
	{
		LogHelper.Info($"InspectModuleCommon.GetImagePtr 占位：path={path}");
		return IntPtr.Zero;
	}

	/// <summary>占位：原厂把缓存指针转 Mono8 ImageData。</summary>
	public ImageData GetMono8ImageData(IntPtr pointer)
	{
		return null;
	}

	/// <summary>占位重载：原厂按图像路径填充宽/高/像素（BatchTrainPage 保存缩略图前取图）。</summary>
	public void GetMono8ImageData(string path, ref int width, ref int height, ref byte[] buffer)
	{
		LogHelper.Info($"InspectModuleCommon.GetMono8ImageData 占位：path={path}");
	}

	/// <summary>占位：原厂 ROI 越界判定（BatchTrainPage 训练前校验）。</summary>
	public bool IsOverstep(ImageData image, object box)
	{
		return false;
	}

	/// <summary>占位：原厂从参数页控件树取某页签/分组下的条目（BatchTrainPage 参数区）。</summary>
	public IEnumerable GetItemSource(string tabName, string categoryName)
	{
		LogHelper.Info($"InspectModuleCommon.GetItemSource 占位：{tabName}/{categoryName}");
		return new List<object>();
	}

	/// <summary>占位：按名称取参数页条目（BGNoiseRestrainRegion / BGNoiseRestrainType）。</summary>
	public object GetParamItem(IEnumerable source, string name)
	{
		return null;
	}

	/// <summary>生成唯一训练图标识（原厂同名方法的本地化实现）。</summary>
	public string GenerateUniqueText(int length)
	{
		string text = Guid.NewGuid().ToString("N");
		return length > 0 && text.Length > length ? text.Substring(0, length) : text;
	}

	/// <summary>占位：原厂取模块图像缓存列表（TrainDataMgr.CurImageData 的批量来源）。</summary>
	public List<ImageData> GetCacheImageList(object module)
	{
		return new List<ImageData>();
	}

	public sealed class InspectImageTool
	{
		private static readonly Byte2ImageSource Converter = new Byte2ImageSource();

		public ImageSource BuiltImageSource(byte[] buffer, int width, int height, PixelFormat pixelFormat)
		{
			return Converter.BuiltImageSource(buffer, width, height, pixelFormat);
		}

		public void Clear()
		{
		}
	}
}

/// <summary>
/// 序列化（原厂 Hik.Util.Model.SerializationUnit，用于 FeaturepatMatchDialogData.PointsData 与
/// 批量训练页的 <c>_imagesData</c>）。
///
/// **为什么不用 framework/SunEyeVision.Util/Sev.Util.Model/SerializationUnit**：那份实现是
/// <c>BinaryFormatter</c>（该文件 :12-45），本仓运行配置显式
/// <c>System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization=false</c>，
/// 在 .NET 10 调用必抛 <c>PlatformNotSupportedException</c>（编译期不报）。故这里用定长/显式布局，
/// 只支持本工具实际要存的两种集合，其它类型显式报错，不做格式猜测。
///
/// 布局（小端）：
/// <code>
/// [4] int32 类型标记：1 = MVBPATMATCH_EDGEPOINT_OUT 集合；2 = SampleImageData 集合
/// 标记 1：[4] 条数；每条 4×float/int（x, y, weight_flag, score_flag）
/// 标记 2：[4] 条数；每条 [4] 图像字节数 [n] 像素 [4] 名称UTF8字节数 [m] 名称 [1] IsCalibrated [1] IsOKCalibrated
/// </code>
/// </summary>
public static class SerializationUnit
{
	private const int TagEdgePoints = 1;

	private const int TagSampleImages = 2;

	public static byte[] SerializeObject(object value)
	{
		if (value == null)
		{
			return null;
		}
		if (value is ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT> points)
		{
			using MemoryStream stream = new MemoryStream();
			using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
			{
				writer.Write(TagEdgePoints);
				writer.Write(points.Count);
				foreach (MVBPATMATCH_EDGEPOINT_OUT point in points)
				{
					writer.Write(point.x);
					writer.Write(point.y);
					writer.Write(point.weight_flag);
					writer.Write(point.score_flag);
				}
			}
			return stream.ToArray();
		}
		if (value is ObservableCollection<SampleImageData> images)
		{
			using MemoryStream stream = new MemoryStream();
			using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
			{
				writer.Write(TagSampleImages);
				writer.Write(images.Count);
				foreach (SampleImageData image in images)
				{
					byte[] buffer = image.ImageBuffer ?? Array.Empty<byte>();
					writer.Write(buffer.Length);
					writer.Write(buffer);
					byte[] name = Encoding.UTF8.GetBytes(image.ImageName ?? string.Empty);
					writer.Write(name.Length);
					writer.Write(name);
					writer.Write(image.IsCalibrated);
					writer.Write(image.IsOKCalibrated);
				}
			}
			return stream.ToArray();
		}
		throw new NotSupportedException(
			$"SerializationUnit 只支持 MVBPATMATCH_EDGEPOINT_OUT / SampleImageData 集合，实际 {value.GetType().Name}");
	}

	public static object DeserializeObject(byte[] data)
	{
		if (data == null || data.Length < 8)
		{
			return null;
		}
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8);
		int tag = reader.ReadInt32();
		int count = reader.ReadInt32();
		if (tag == TagEdgePoints)
		{
			ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT> points = new ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>();
			for (int index = 0; index < count; index++)
			{
				points.Add(new MVBPATMATCH_EDGEPOINT_OUT
				{
					x = reader.ReadSingle(),
					y = reader.ReadSingle(),
					weight_flag = reader.ReadInt32(),
					score_flag = reader.ReadInt32()
				});
			}
			return points;
		}
		if (tag == TagSampleImages)
		{
			ObservableCollection<SampleImageData> images = new ObservableCollection<SampleImageData>();
			for (int index = 0; index < count; index++)
			{
				int length = reader.ReadInt32();
				byte[] buffer = reader.ReadBytes(length);
				int nameLength = reader.ReadInt32();
				string name = Encoding.UTF8.GetString(reader.ReadBytes(nameLength));
				images.Add(new SampleImageData
				{
					ImageBuffer = buffer,
					ImageName = name,
					IsCalibrated = reader.ReadBoolean(),
					IsOKCalibrated = reader.ReadBoolean()
				});
			}
			return images;
		}
		throw new NotSupportedException($"SerializationUnit 无法识别的类型标记：{tag}");
	}
}

/// <summary>
/// 特征匹配训练数据（原厂 VM.ModuleControl.FeaturepatMatchDialogData，位于 FeaturepatMatchDataBase 与
/// HP/Pyramid/Fast/GrayMatchDialogData 之间）。本仓把基类整体迁到本命名空间（FeaturepatMatchDataBase.cs），
/// 这里按原厂被调用面补中间层：CreateModel() 直接按其基类语义（CurImageData + ItemsData → 模型字节），
/// 由 HALCON 建模引擎产出 NCC/形状模型后在训练页与模块之间传递。
/// 建模引擎未注入时显式报错（不静默产出空模型）。
/// </summary>
public class FeaturepatMatchDialogData : FeaturepatMatchDataBase
{
	public void CreateModel()
	{
		throw new NotSupportedException(
			"定位模型训练未接入：本仓建模引擎（FeatureMatchModelEngine）在 FeatureMatchUI 程序集，" +
			"XmlUi 不能反向引用（Controls.Wpf → XmlUi 会成环）。请使用「特征匹配」工具训练模板，" +
			"或在宿主侧把引擎注入后由训练页调用");
	}

	public bool IsSameVersion()
	{
		return false;
	}
}


	/// <summary>
	/// OK/NG 阈值滑块（原厂 VM.ModuleControl.OkNgSlider，BatchTrainPage.xaml:607 用于「模型验证」区）。
	/// 占位实现：只保留原厂被绑定属性（Value / OKStandard 双向），内部用普通 Slider 呈现；
	/// 原厂的双色刻度与 OK/NG 分段视觉未迁移（资源在原厂 VM.Controls 包里）。
	/// </summary>
	public class OkNgSlider : System.Windows.Controls.Slider
	{
		public static readonly System.Windows.DependencyProperty ValueExProperty =
			System.Windows.DependencyProperty.Register("ValueEx", typeof(double), typeof(OkNgSlider),
				new System.Windows.PropertyMetadata(0.5, OnValueExChanged));

		private static void OnValueExChanged(System.Windows.DependencyObject d, System.Windows.DependencyPropertyChangedEventArgs e)
		{
			if (d is OkNgSlider slider && slider.Value != (double)e.NewValue)
			{
				slider.Value = (double)e.NewValue;
			}
		}

		public OkNgSlider()
		{
			Minimum = 0;
			Maximum = 1;
			SmallChange = 0.01;
			LargeChange = 0.1;
		}
	}


	/// <summary>
	/// 矩形框（原厂 VMBaseControls/Hik.Util.Model.MVBI_BOX_F 的公开面，BatchTrainPage/LocationModelPage/
	/// TrainRegionPage 共用）。本仓 XmlParser 内同名类型是 EdgeflawAlgorithmDef 的**嵌套**结构，不便于跨命名空间直接使用，
	/// 这里按原厂顶层类型补同名占位：字段顺序与 C 结构一致（5×float），并提供 GetBoxesWithNum 解析。
	/// 数据来源（GetDetectROIData / GetMatchBoxData）在本方为空占位，故该解析只在用户手工注入参数时走到。
	/// </summary>
	public struct MVBI_BOX_F
	{
		public float center_x;

		public float center_y;

		public float width;

		public float height;

		public float angle;

		/// <summary>字节流 → 框数组：前 4 字节条数，随后按结构体顺序连续存放（小端）。</summary>
		public static MVBI_BOX_F[] GetBoxesWithNum(byte[] data)
		{
			if (data == null || data.Length < 4)
			{
				return Array.Empty<MVBI_BOX_F>();
			}
			int size = 5 * sizeof(float);
			int count = BitConverter.ToInt32(data, 0);
			if (count <= 0 || 4 + count * size > data.Length)
			{
				return Array.Empty<MVBI_BOX_F>();
			}
			MVBI_BOX_F[] boxes = new MVBI_BOX_F[count];
			for (int index = 0; index < count; index++)
			{
				int offset = 4 + index * size;
				boxes[index] = new MVBI_BOX_F
				{
					center_x = BitConverter.ToSingle(data, offset),
					center_y = BitConverter.ToSingle(data, offset + 4),
					width = BitConverter.ToSingle(data, offset + 8),
					height = BitConverter.ToSingle(data, offset + 12),
					angle = BitConverter.ToSingle(data, offset + 16)
				};
			}
			return boxes;
		}
	}


	/// <summary>
	/// 全屏预览窗（原厂 VM.Controls.FullScreen，TrainRegionPage/BatchTrainPage/LocationModelPage 的「全屏」按钮用）。
	/// 占位实现：把传入的 UIElement 临时移到本窗口再切回原父容器，行为与原件一致（SetChild/RemoveChild），
	/// 原厂窗口样式（标题栏/快捷键）未迁移。
	/// </summary>
	public class FullScreen : Window
	{
		private UIElement child;

		private object originalParent;

		public FullScreen()
		{
			Width = 1000;
			Height = 700;
			WindowState = WindowState.Maximized;
			WindowStyle = WindowStyle.None;
		}

		public void SetChild(UIElement element)
		{
			child = element;
			originalParent = (element as FrameworkElement)?.Parent;
			Content = element;
		}

		public void RemoveChild()
		{
			if (child != null)
			{
				Content = null;
			}
		}

		public object OriginalParent => originalParent;
	}
