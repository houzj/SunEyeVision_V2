using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.SinglePointMapAlign;

/// <summary>
/// 单点映射对位模块（原厂 Calculation/SinglePointMapAlignModu）。
///
/// 端口逐字沿用 modules/Calculation/SinglePointMapAlignModu/ 声明：
///   ObjImagePoint/ObjImagePointA、TarImagePoint、TarImageLineS、TarImageLineE、TeachPoint/TeachPointA、
///   NPointCalibMatrix、MapCalibMatrix、RefreshSignal；
///   输出 OffsetX/Y/R、AbssetX/Y/R；
///   参数 FilePath（N 点标定文件）、FilePathMap（映射标定文件）。
/// 矩阵来源：端口 NPointCalibMatrix / MapCalibMatrix 优先，缺任一个则读对应文件（仅 .iwcal）。
/// RotDirectionState 原厂只在 .xml 标定文件里有，本实现不支持 .xml，因此取 1（角度差直通）。
/// </summary>
public class SinglePointMapAlignModule : SevModule
{

	public SinglePointMapAlignModule(object param)
		: base(param, "SinglePointMapAlignModu")
	{
	}

	public override void ExecuteModule()
	{
		double[] npoint = ResolveMatrix("NPointCalibMatrix", "FilePath", "N 点标定矩阵");
		double[] map = ResolveMatrix("MapCalibMatrix", "FilePathMap", "映射标定矩阵");

		double objX = ReadLeaf("ObjImagePoint", "ObjImagePointX", "对象点 X");
		double objY = ReadLeaf("ObjImagePoint", "ObjImagePointY", "对象点 Y");
		double objAngle = ReadScalar("ObjImagePointA");
		double tarX = ReadLeaf("TarImagePoint", "TarImagePointX", "目标点 X");
		double tarY = ReadLeaf("TarImagePoint", "TarImagePointY", "目标点 Y");
		double lineStartX = ReadLeaf("TarImageLineS", "TarImageLineSX", "目标直线起点 X");
		double lineStartY = ReadLeaf("TarImageLineS", "TarImageLineSY", "目标直线起点 Y");
		double lineEndX = ReadLeaf("TarImageLineE", "TarImageLineEX", "目标直线终点 X");
		double lineEndY = ReadLeaf("TarImageLineE", "TarImageLineEY", "目标直线终点 Y");
		double teachX = ReadLeaf("TeachPoint", "TeachPointX", "示教点 X");
		double teachY = ReadLeaf("TeachPoint", "TeachPointY", "示教点 Y");
		double teachAngle = ReadScalar("TeachPointA");

		long started = Stopwatch.GetTimestamp();
		MapAlignAlgorithm.Output outcome = MapAlignAlgorithm.Run(new MapAlignAlgorithm.Input(
			npoint, map,
			objX, objY, objAngle,
			tarX, tarY,
			lineStartX, lineStartY, lineEndX, lineEndY,
			teachX, teachY, teachAngle,
			1.0));
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		ReportedResultOk = true;
		PublishOutputValue(RequireOutput("OffsetX"), new object[] { (float)outcome.OffsetX });
		PublishOutputValue(RequireOutput("OffsetY"), new object[] { (float)outcome.OffsetY });
		PublishOutputValue(RequireOutput("OffsetR"), new object[] { (float)outcome.OffsetR });
		PublishOutputValue(RequireOutput("AbssetX"), new object[] { (float)outcome.AbssetX });
		PublishOutputValue(RequireOutput("AbssetY"), new object[] { (float)outcome.AbssetY });
		PublishOutputValue(RequireOutput("AbssetR"), new object[] { (float)outcome.AbssetR });
	}

	private double[] ResolveMatrix(string portName, string paramName, string displayName)
	{
		List<float> values = new List<float>();
		SevIO port = Inputs[portName];
		if (port != null)
		{
			int count = port.GetValueCount();
			for (int i = 0; i < count; i++)
			{
				object value = port.GetValue(ExecuteCount, i);
				if (value == null)
				{
					break;
				}
				values.Add(Convert.ToSingle(value, CultureInfo.InvariantCulture));
			}
		}
		if (values.Count > 0)
		{
			return CalibMatrix.Parse(values, $"端口 {portName}");
		}
		string path = Params[paramName];
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException(
				$"单点映射对位没有{displayName}：端口 {portName} 无值且 {paramName} 为空");
		}
		return CalibMatrix.LoadIwcal(path);
	}

	private double ReadLeaf(string groupName, string leafName, string displayName)
	{
		SevIO group = Inputs[groupName] ?? throw new InvalidOperationException(
			$"单点映射对位缺少输入端口 {groupName}（检查 SinglePointMapAlignModu.xml 声明）");
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"单点映射对位缺少输入端口 {groupName}/{leafName}（检查 SinglePointMapAlignModu.xml 声明）");
		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"单点映射对位输入 {displayName} 本次执行无值");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private double ReadScalar(string portName)
	{
		SevIO port = Inputs[portName] ?? throw new InvalidOperationException(
			$"单点映射对位缺少输入端口 {portName}（检查 SinglePointMapAlignModu.xml 声明）");
		object value = port.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"单点映射对位输入 {portName} 本次执行无值");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"单点映射对位缺少输出端口 {portName}（检查 SinglePointMapAlignModu.xml 声明）");
	}
}
