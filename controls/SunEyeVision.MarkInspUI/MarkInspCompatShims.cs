using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Imaging;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.MarkInspUI;

/// <summary>原厂 <c>VM.ModuleControl.ModelTrainStep</c>（旧版训练向导 0 定位模型 / 1 训练区域 / 2 训练目标 / 3 统计训练）。</summary>
public enum ModelTrainStep
{
	LocationModel = 0,
	TrainRegion = 1,
	TrainTarget = 2,
	StatisticsTrain = 3
}

/// <summary>
/// 原厂 <c>VM.ModuleControl.ProgressDialogContext</c> 的最小迁移：消息 + 百分比。
/// 原厂进度动画资源未迁移，本类只承载训练页绑定的数据。
/// </summary>
public class ProgressDialogContext : INotifyPropertyChanged
{
	private string message;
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

	public bool IsShowProgressBar { get; set; } = true;

	public event PropertyChangedEventHandler PropertyChanged;
}

/// <summary>原厂 <c>VM.Controls.ProgressDialog</c> 的最小占位：只显示消息与百分比，不复制原厂进度动画。</summary>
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

/// <summary>原厂 <c>VM.Utility.CreatModel</c> 的运行标志（训练期间禁止重复建模）。</summary>
public sealed class MarkInspCreatModel
{
	private static readonly MarkInspCreatModel instance = new MarkInspCreatModel();

	public static MarkInspCreatModel Instance => instance;

	public bool IsCreatingModel { get; set; }
}

/// <summary>
/// 原厂 <c>ModelCommonHelper.MarkInspModuleCommon</c> 的最小迁移。
///
/// 实装：<see cref="GetCurImage"/>（模块输入端口当前图）、<see cref="GetOneRoiBuffer"/>（5×float ROI 载荷）、
/// <see cref="GetMono8ImageData"/>（[w][h][gray] 缓冲 → ImageData）、<see cref="GenerateUniqueText"/>。
/// 占位：<see cref="GetItemSource"/> / <see cref="GetParamItem"/>（原厂从 AlgorithmTabRoot 取参数页控件树，
/// 本仓控件层不反向依赖 XML 参数页）与 <see cref="GetCacheImageList"/>（原厂图像缓存服务未迁移）。
/// 占位返回空值并写日志，不抛异常，避免训练窗打不开；报告逐条列缺。
/// </summary>
public sealed class MarkInspModuleCommon
{
	private static readonly MarkInspModuleCommon instance = new MarkInspModuleCommon();

	public static MarkInspModuleCommon Instance => instance;

	public static MarkInspImageTool ImageTool { get; } = new MarkInspImageTool();

	public IParamsConfig Param { get; set; }

	public ImageData GetCurImage(object module)
	{
		if (module is not ISevModule sevModule)
		{
			return null;
		}
		try
		{
			SevIO port = sevModule.Inputs?.OfType<SevIO>().FirstOrDefault(p => p.Name == "InputImage")?.Children?["InImage"]
				?? sevModule.Inputs?.OfType<SevIO>().FirstOrDefault(p => p.Name == "InImage");
			if (port?.GetValue(0, 0) is ImageData image && image.ImageBuffer != null)
			{
				return image;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"MarkInspModuleCommon.GetCurImage: {ex.Message}");
		}
		return null;
	}

	/// <summary>本方 ROI 载荷：中心X、中心Y、宽、高、角度，5×float（20 字节）。</summary>
	public byte[] GetOneRoiBuffer(SevCoverRoiParameter roi, float imageWidth, float imageHeight)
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

	/// <summary>原厂 [w][h][gray] 缓冲 → ImageData（训练页 GetMono8ImageData）。</summary>
	public unsafe ImageData GetMono8ImageData(IntPtr pointer)
	{
		if (pointer == IntPtr.Zero)
		{
			return null;
		}
		byte* ptr = (byte*)pointer.ToPointer();
		int width = *(int*)ptr;
		int height = *((int*)ptr + 1);
		if (width <= 0 || height <= 0)
		{
			return null;
		}
		ImageData image = new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = new byte[width * height],
			PixelFormat = PixelFormats.Gray8
		};
		Marshal.Copy(pointer + 8, image.ImageBuffer, 0, image.ImageBuffer.Length);
		return image;
	}

	public string GenerateUniqueText(int length)
	{
		string text = Guid.NewGuid().ToString("N");
		return length > 0 && text.Length > length ? text.Substring(0, length) : text;
	}

	/// <summary>占位：原厂从 AlgorithmTabRoot 取指定页签/分组下的参数条目集合。</summary>
	public IEnumerable GetItemSource(string tabName, string categoryName)
	{
		LogHelper.Info($"MarkInspModuleCommon.GetItemSource 占位：{tabName}/{categoryName}");
		return new List<object>();
	}

	/// <summary>占位：按名称取参数条目；来源为空时返回 null。</summary>
	public object GetParamItem(IEnumerable source, string name)
	{
		if (source == null)
		{
			return null;
		}
		foreach (object item in source)
		{
			if (item == null)
			{
				continue;
			}
			if (item is NameValueItem valueItem && string.Equals(valueItem.Name?.ToString(), name, StringComparison.Ordinal))
			{
				return item;
			}
			var property = item.GetType().GetProperty("Name");
			if (property != null && string.Equals(property.GetValue(item)?.ToString(), name, StringComparison.Ordinal))
			{
				return item;
			}
		}
		return null;
	}

	/// <summary>占位：原厂按模块取服务端图像缓存列表。</summary>
	public List<ImageData> GetCacheImageList(object module)
	{
		return new List<ImageData>();
	}

	/// <summary>原厂 <c>ModuleCommonMethodMgr.ImageTool.BuiltImageSource</c>：字节 + 尺寸 + 像素格式 → WPF ImageSource。</summary>
	public sealed class MarkInspImageTool
	{
		private static readonly Byte2ImageSource converter = new Byte2ImageSource();

		public ImageSource BuiltImageSource(byte[] buffer, int width, int height, PixelFormat pixelFormat)
		{
			return converter.BuiltImageSource(buffer, width, height, pixelFormat);
		}

		public void Clear()
		{
		}

		public void Init()
		{
		}

		public WriteableBitmap Init(int width, int height, PixelFormat pixelFormat)
		{
			return new WriteableBitmap(width, height, 96, 96, pixelFormat, null);
		}
	}
}

/// <summary>
/// 原厂 <c>HikExternalCall.ImageProcess.ImageProcessManager</c> 的最小迁移：
/// 本仓没有该外部调用程序集，图像文件读取走 System.Drawing；文件对话框沿用 WinForms。
/// </summary>
public static class MarkInspImageProcess
{
	public static void GetMono8ImageDataByFileDialog(ref int width, ref int height, ref byte[] imageBuffer, ref string path)
	{
		using System.Windows.Forms.OpenFileDialog dialog = new System.Windows.Forms.OpenFileDialog
		{
			Filter = "图像文件|*.bmp;*.png;*.jpg;*.jpeg;*.tif;*.tiff|所有文件|*.*"
		};
		if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
		{
			return;
		}
		path = dialog.FileName;
		GetMono8ImageData(path, ref width, ref height, ref imageBuffer);
	}

	public static void GetMono8ImageData(string path, ref int width, ref int height, ref byte[] imageBuffer)
	{
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			throw new FileNotFoundException($"字符缺陷检测训练图不存在：{path}");
		}
		using System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap(path);
		width = bitmap.Width;
		height = bitmap.Height;
		imageBuffer = new byte[width * height];
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				System.Drawing.Color color = bitmap.GetPixel(x, y);
				imageBuffer[y * width + x] = (byte)((color.R * 299 + color.G * 587 + color.B * 114) / 1000);
			}
		}
	}
}

/// <summary>原厂 <c>ModuleDefine.RECT_ROI_SIZE</c>：矩形 ROI 的 5×float 载荷（中心X/Y、宽、高、角度）。</summary>
public static class ModuleDefine
{
	public const int RECT_ROI_SIZE = 20;
}

/// <summary>模块运行状态（原厂 IVMRun.IsRunning）；宿主未暴露该属性时按未运行处理。</summary>
public static class ModuleRunState
{
	public static bool IsRunning(ISevModule module)
	{
		if (module == null)
		{
			return false;
		}
		var property = module.GetType().GetProperty("IsRunning");
		if (property != null && property.PropertyType == typeof(bool))
		{
			return (bool)property.GetValue(module);
		}
		return false;
	}
}

/// <summary>
/// 特征匹配点集序列化（原厂 <c>Hik.Util.Model.SerializationUnit</c>；本仓该源文件已被 csproj 移除）。
/// 只支持 <see cref="ObservableCollection{T}"/>（MVBPATMATCH_EDGEPOINT_OUT），其它类型显式报错。
/// </summary>
public static class SerializationUnit
{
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
		throw new NotSupportedException($"SerializationUnit 只支持 MVBPATMATCH_EDGEPOINT_OUT 集合，实际 {value.GetType().Name}");
	}

	public static object DeserializeObject(byte[] data)
	{
		if (data == null || data.Length < 4)
		{
			return null;
		}
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8);
		int count = reader.ReadInt32();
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
}

/// <summary>
/// 原厂 <c>MVBI_BOX_F</c>（本仓同名结构只嵌套在 <c>EdgeflawAlgorithmDef</c> 内，参数页需要顶层同名类型）。
/// 载荷为连续 5×float：center_x、center_y、width、height、angle。
/// </summary>
public struct MVBI_BOX_F
{
	public float center_x;
	public float center_y;
	public float width;
	public float height;
	public float angle;

	public static MVBI_BOX_F[] GetBoxesWithoutNum(byte[] data)
	{
		if (data == null || data.Length < 20)
		{
			return Array.Empty<MVBI_BOX_F>();
		}
		int count = data.Length / 20;
		MVBI_BOX_F[] boxes = new MVBI_BOX_F[count];
		for (int i = 0; i < count; i++)
		{
			boxes[i].center_x = BitConverter.ToSingle(data, i * 20);
			boxes[i].center_y = BitConverter.ToSingle(data, i * 20 + 4);
			boxes[i].width = BitConverter.ToSingle(data, i * 20 + 8);
			boxes[i].height = BitConverter.ToSingle(data, i * 20 + 12);
			boxes[i].angle = BitConverter.ToSingle(data, i * 20 + 16);
		}
		return boxes;
	}

	public static MVBI_BOX_F[] GetBoxesWithNum(byte[] data)
	{
		if (data == null || data.Length < 4)
		{
			return Array.Empty<MVBI_BOX_F>();
		}
		int count = BitConverter.ToInt32(data, 0);
		if (count <= 0 || data.Length < 4 + count * 20)
		{
			return Array.Empty<MVBI_BOX_F>();
		}
		byte[] payload = new byte[count * 20];
		Array.Copy(data, 4, payload, 0, payload.Length);
		return GetBoxesWithoutNum(payload);
	}
}

/// <summary>原厂 <c>Hik.Util.Model.VmException</c>（错误码 + 消息）的最小占位，仅用于训练页异常分支编译。</summary>
public class VmException : Exception
{
	public int errorCode;

	public VmException()
	{
	}

	public VmException(int errorCode, string message) : base(message)
	{
		this.errorCode = errorCode;
	}
}
