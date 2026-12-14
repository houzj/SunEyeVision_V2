using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.NImageCalib;

/// <summary>
/// N图像标定模块（原厂 Calibration/IMVSNImageCalibModu）。
/// 端口逐字沿用 modules/Calibration/IMVSNImageCalibModu/IMVSNImageCalibModu.xml 声明；参数沿用 IMVSNImageCalibModuAlgorithm.xml。
/// 采图层：InputImage 端口的 ImageData 由本仓 IndustrialCameraAdapter（MvCamCtrl.NET，
/// IndustrialCameraAdapter.cs:16/75/78/131）+ MVS→HImage 范例（Form1.cs:368/416/468）供给，不自研采集。
/// 执行链读端口→装载原厂参数→调 NImageCalibAlgorithm.Solve；数值解按铁律标「待实机验」不自研。
/// </summary>
public class NImageCalibModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public NImageCalibModule(object param)
		: base(param, "IMVSNImageCalibModu")
	{
	}

	public override void ExecuteModule()
	{
		long started = Stopwatch.GetTimestamp();
		NImageCalibParam p = NImageCalibParam.Load(Params);
		ValidateInputs();
		NImageCalibOutcome outcome = NImageCalibAlgorithm.Solve(p);
		outcome.ModuRunTimeMs = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;
		Publish(outcome);
	}

	/// <summary>校验声明端口存在并触发一次取值，缺端口时显式报错（不静默回退）。</summary>
	private void ValidateInputs()
	{
		{
			SevIO g = Inputs["InputImage"] ?? throw new InvalidOperationException("NImageCalib缺少输入端口 InputImage（检查 IMVSNImageCalibModu.xml 声明）");
			_ = (g.Children["InImage"] ?? throw new InvalidOperationException("NImageCalib缺少输入端口 InputImage/InImage")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["Image Point"] ?? throw new InvalidOperationException("NImageCalib缺少输入端口 Image Point（检查 IMVSNImageCalibModu.xml 声明）");
			_ = (g.Children["PicPointX"] ?? throw new InvalidOperationException("NImageCalib缺少输入端口 Image Point/PicPointX")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["Physical Point"] ?? throw new InvalidOperationException("NImageCalib缺少输入端口 Physical Point（检查 IMVSNImageCalibModu.xml 声明）");
			_ = (g.Children["PhysicalPointX"] ?? throw new InvalidOperationException("NImageCalib缺少输入端口 Physical Point/PhysicalPointX")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["MoveDirec"] ?? throw new InvalidOperationException("NImageCalib缺少输入端口 MoveDirec（检查 IMVSNImageCalibModu.xml 声明）");
			_ = (g.Children["MovePhysicalPointX"] ?? throw new InvalidOperationException("NImageCalib缺少输入端口 MoveDirec/MovePhysicalPointX")).GetValue(ExecuteCount, 0);
		}
	}

	/// <summary>只写声明中存在的输出端口；数值字段为真机标定前的「待实机验」占位，不伪造结果。</summary>
	private void Publish(NImageCalibOutcome outcome)
	{
		PublishInt("ModuStatus", outcome.ModuStatus);
		PublishDouble("ModuRunTime", outcome.ModuRunTimeMs);
		PublishDouble("CalibStatus", 0.0);
		PublishDouble("CalibErrStatus", 0.0);
		PublishDouble("CornerPairsNum", 0.0);
		PublishDouble("CurNum", 0.0);
		PublishDouble("TotalNum", 0.0);
		PublishDouble("TransError", 0.0);
		PublishDouble("TransWorldError", 0.0);
		PublishDouble("RotError", 0.0);
		PublishDouble("RotWorldError", 0.0);
		PublishDouble("RotAngleError", 0.0);
		ReportedResultOk = false; // 数值解未产生，按原厂 ModuStatus=NG 口径上报
	}

	private void PublishInt(string name, int value)
	{
		if (Outputs[name] is SevIO io) PublishOutputValue(io, new object[] { value });
	}

	private void PublishDouble(string name, double value)
	{
		if (Outputs[name] is SevIO io) PublishOutputValue(io, new object[] { (float)value });
	}
}
