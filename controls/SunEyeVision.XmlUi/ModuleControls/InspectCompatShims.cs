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
using SunEyeVision.ModuleControl;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlUi.ModuleControls;

// 训练步骤 / 向导按钮 / 进度框 / 进度数据 已收敛到 framework/SunEyeVision.ControlCompat
// （namespace SunEyeVision.ModuleControl，原厂 VM.ModuleControl.dll 的同名同签名实现）：
// 面板 XAML 用 xmlns:moduleControl 指向垫层程序集，代码侧走 using SunEyeVision.ModuleControl。

// 模块公共方法已按原厂完整实现迁到 framework/SunEyeVision.ControlCompat：
// `SunEyeVision.ModuleControl.ModuleCommonMethodMgr`（原厂 VM.ModuleControl.ModuleCommonMethodMgr，
// ModuleCommonMethodMgr.cs:1-398）。本文件原先的 InspectModuleCommon 占位已删除，
// 面板直接调用原厂同名 API（GetItemSource / GetCurImage / GetImagePtr / GetMono8ImageData /
// GetCacheImageList / IsOverstep / RoiToRect / BoxToRect / GetRoiBuffer / GetOneRoiBuffer）。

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

// 特征匹配训练数据（原厂 VM.ModuleControl.FeaturepatMatchDialogData）已随基类下沉到
// framework/SunEyeVision.FeatureMatch.Core（namespace SunEyeVision.ModuleControl），
// 其 CreateModel() 直接调用宿主注入的 FeatureMatchModelEngine，不在本工程保留副本。

// OK/NG 阈值滑块（OkNgSlider）、检测框（MVBI_BOX_F）、全屏窗（FullScreen）已收敛到
// framework/SunEyeVision.ControlCompat（namespace SunEyeVision.ModuleControl）。
// 原厂出处：VM.ModuleControl.dll → OkNgSlider.xaml.cs:1-120 / MVBI_BOX_F.cs:1-58 / FullScreen.xaml.cs:1-58。
