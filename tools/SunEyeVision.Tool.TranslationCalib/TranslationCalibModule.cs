using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.TranslationCalib;

/// <summary>
/// 平移旋转标定模块（原厂 Calibration/TranslationCalibModu）。
/// 端口逐字沿用 modules/Calibration/TranslationCalibModu/TranslationCalibModu.xml 声明；参数沿用 TranslationCalibModuAlgorithm.xml。
/// 采图层：InputImage 端口的 ImageData 由本仓 IndustrialCameraAdapter（MvCamCtrl.NET，
/// IndustrialCameraAdapter.cs:16/75/78/131）+ MVS→HImage 范例（Form1.cs:368/416/468）供给，不自研采集。
/// 执行链读端口→装载原厂参数→调 TranslationCalibAlgorithm.Solve；数值解按铁律标「待实机验」不自研。
/// </summary>
public class TranslationCalibModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public TranslationCalibModule(object param)
		: base(param, "TranslationCalibModu")
	{
	}

	public override void ExecuteModule()
	{
		long started = Stopwatch.GetTimestamp();
		TranslationCalibParam p = TranslationCalibParam.Load(Params);
		ValidateInputs();
		TranslationCalibOutcome outcome = TranslationCalibAlgorithm.Solve(p);
		outcome.ModuRunTimeMs = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;
		Publish(outcome);
	}

	/// <summary>校验声明端口存在并触发一次取值，缺端口时显式报错（不静默回退）。</summary>
	private void ValidateInputs()
	{
		{
			SevIO g = Inputs["Image Point"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 Image Point（检查 TranslationCalibModu.xml 声明）");
			_ = (g.Children["ImagePointX"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 Image Point/ImagePointX")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["Physical Point"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 Physical Point（检查 TranslationCalibModu.xml 声明）");
			_ = (g.Children["PhysicalPointX"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 Physical Point/PhysicalPointX")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["ImageRotateAngle"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 ImageRotateAngle（检查 TranslationCalibModu.xml 声明）");
			_ = (g.Children["ImageRotateAngle"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 ImageRotateAngle/ImageRotateAngle")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["WorldRotateAngle"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 WorldRotateAngle（检查 TranslationCalibModu.xml 声明）");
			_ = (g.Children["WorldRotateAngle"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 WorldRotateAngle/WorldRotateAngle")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["Trigger"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 Trigger（检查 TranslationCalibModu.xml 声明）");
			_ = (g.Children["Trigger"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 Trigger/Trigger")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["TeachFlag"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 TeachFlag（检查 TranslationCalibModu.xml 声明）");
			_ = (g.Children["TeachFlag"] ?? throw new InvalidOperationException("TranslationCalib缺少输入端口 TeachFlag/TeachFlag")).GetValue(ExecuteCount, 0);
		}
	}

	/// <summary>只写声明中存在的输出端口；数值字段为真机标定前的「待实机验」占位，不伪造结果。</summary>
	private void Publish(TranslationCalibOutcome outcome)
	{
		PublishInt("ModuStatus", outcome.ModuStatus);
		PublishDouble("ModuRunTime", outcome.ModuRunTimeMs);
		PublishDouble("CalibStatus", 0.0);
		PublishDouble("CalibCurIndex", 0.0);
		PublishDouble("CalibTotalNum", 0.0);
		PublishDouble("Scale", 0.0);
		PublishDouble("Rotate", 0.0);
		PublishDouble("TranslateX", 0.0);
		PublishDouble("TranslateY", 0.0);
		PublishDouble("DeltaX", 0.0);
		PublishDouble("DeltaY", 0.0);
		PublishDouble("Tilt", 0.0);
		PublishDouble("DirectionRatio", 0.0);
		PublishDouble("PixelPrecision", 0.0);
		PublishDouble("RotDirectionState", 0.0);
		PublishDouble("RotError", 0.0);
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
