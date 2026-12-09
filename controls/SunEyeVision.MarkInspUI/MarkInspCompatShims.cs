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
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.ModuleControl;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.MarkInspUI;

// 训练步骤（ModelTrainStep）、向导按钮（GuideButton）、进度框（ProgressDialog/ProgressDialogContext）、
// 检测框（MVBI_BOX_F）、常量（ModuleDefine）已收敛到 framework/SunEyeVision.ControlCompat
// （namespace SunEyeVision.ModuleControl，按原厂 VM.ModuleControl.dll 同名同签名）；
// 模块公共方法（原厂 ModuleCommonMethodMgr）也由 ControlCompat 按原厂完整实现，面板直接调用；
// 原厂 Hik.Util.Model.VmException 按改名表映射到 SevCoreException（using SunEyeVision.PlatformSDKCS）。

/// <summary>原厂 <c>VM.Utility.CreatModel</c> 的运行标志（训练期间禁止重复建模）。</summary>
public sealed class MarkInspCreatModel
{
	private static readonly MarkInspCreatModel instance = new MarkInspCreatModel();

	public static MarkInspCreatModel Instance => instance;

	public bool IsCreatingModel { get; set; }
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

// MVBI_BOX_F（检测框）已收敛到 framework/SunEyeVision.ControlCompat（原厂 VM.ModuleControl.MVBI_BOX_F.cs:1-58）：
// 字段顺序 5×float 一致，GetBoxesWithNum/GetBoxesWithoutNum 的解析口径按原厂（空入参返回 null，截断入参显式报错）。

/// <summary>
/// 原厂 <c>Hik.Util.Model.VmException</c> 按改名表映射为 <c>SevCoreException</c>（framework/SunEyeVision.PlatformSDKCS），
/// 训练页的 catch 分支直接捕获它，不再保留本地同名占位类。
/// </summary>
