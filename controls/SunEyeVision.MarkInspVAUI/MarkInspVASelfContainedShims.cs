using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows.Media;
using SunEyeVision.Controls.Interface;
using SunEyeVision.PcUi.ImageView;

namespace SunEyeVision.MarkInspVAUI;

// 原厂 IMVSMarkInspModuVAControl.dll 是自包含控件：SerializationUnit 来自 Hik.Util.Model(VM.Util.dll)、
// ImageEntity 来自 VMControls.WPF、CreatModel 来自 VM.Utility、IVMRun.IsRunning 来自 VM.PlatformSDKCS，
// 全部为运行时基目录下可解析的公共 DLL，不引用同族的非 VA 控件程序集。
// 本仓此前把这四类支撑类型只放在 SunEyeVision.MarkInspUI（非 VA 控件）工程里，VA 工程通过
// `using SunEyeVision.MarkInspUI;` 跨程序集借用，导致 IMVSMarkInspModuVAControl.dll 带上了
// 对 IMVSMarkInspModuControl.dll 的 AssemblyRef；该 DLL 位于兄弟模块目录而非 VA 模块目录，
// LoadFrom 解析不到 → 切 tab 抛 FileNotFoundException（实测栈：OCRDefectPanel.LoadModuleData/SaveModuleData）。
// 照原厂「控件自包含」口径，在 VA 命名空间内补齐本工程私有副本；VA 其余公共支撑类型
// （ModelImage / ModuleTrainData / OCRTrainDataMgr / FloatToIntConvert 等）本就如此。

/// <summary>原厂 <c>VM.Utility.CreatModel</c> 的运行标志；与 MarkInspUI 实现逐字一致。</summary>
public sealed class MarkInspCreatModel
{
	private static readonly MarkInspCreatModel instance = new MarkInspCreatModel();

	public static MarkInspCreatModel Instance => instance;

	public bool IsCreatingModel { get; set; }
}

/// <summary>模块运行状态（原厂 IVMRun.IsRunning）；与 MarkInspUI 实现逐字一致。</summary>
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
/// 特征匹配点集序列化（原厂 <c>Hik.Util.Model.SerializationUnit</c>）；与 MarkInspUI 实现逐字一致。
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
/// 训练页批量图片条目显示面（原厂 <c>VMControls.WPF.ImageEntity</c>）；与 MarkInspUI 实现逐字一致。
/// </summary>
public class ImageEntity : INotifyPropertyChanged
{
	private string imagePath;
	private ImageSource imageSource;
	private int imageWidth;
	private int imageHeight;
	private bool isCalibrated;
	private bool isOkCalibrated;
	private bool isChecked;

	public string ImagePath
	{
		get => imagePath;
		set
		{
			imagePath = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImagePath)));
		}
	}

	public string ImageName
	{
		get => imagePath;
		set => ImagePath = value;
	}

	public ImageSource ImageSource
	{
		get => imageSource;
		set
		{
			imageSource = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageSource)));
		}
	}

	public int ImageWidth
	{
		get => imageWidth;
		set
		{
			imageWidth = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageWidth)));
		}
	}

	public int ImageHeight
	{
		get => imageHeight;
		set
		{
			imageHeight = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageHeight)));
		}
	}

	public bool IsCalibrated
	{
		get => isCalibrated;
		set
		{
			isCalibrated = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCalibrated)));
		}
	}

	public bool IsOKCalibrated
	{
		get => isOkCalibrated;
		set
		{
			isOkCalibrated = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsOKCalibrated)));
		}
	}

	public bool IsChecked
	{
		get => isChecked;
		set
		{
			isChecked = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsChecked)));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
}
