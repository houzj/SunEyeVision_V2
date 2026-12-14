using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.ReadCalibFile;

/// <summary>
/// 标定加载模块（原厂 Calibration/ReadCalibFileModu）。
/// 端口逐字沿用 modules/Calibration/ReadCalibFileModu/ReadCalibFileModu.xml 声明；参数沿用 ReadCalibFileModuAlgorithm.xml。
/// 采图层：InputImage 端口的 ImageData 由本仓 IndustrialCameraAdapter（MvCamCtrl.NET，
/// IndustrialCameraAdapter.cs:16/75/78/131）+ MVS→HImage 范例（Form1.cs:368/416/468）供给，不自研采集。
/// 执行链读端口→装载原厂参数→调 ReadCalibFileAlgorithm.Solve；数值解按铁律标「待实机验」不自研。
/// </summary>
public class ReadCalibFileModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ReadCalibFileModule(object param)
		: base(param, "ReadCalibFileModu")
	{
	}

	public override void ExecuteModule()
	{
		long started = Stopwatch.GetTimestamp();
		ReadCalibFileParam p = ReadCalibFileParam.Load(Params);
		ValidateInputs();
		ReadCalibFileOutcome outcome = ReadCalibFileAlgorithm.Solve(p);
		outcome.ModuRunTimeMs = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;
		Publish(outcome);
	}

	/// <summary>校验声明端口存在并触发一次取值，缺端口时显式报错（不静默回退）。</summary>
	private void ValidateInputs()
	{
		{
			SevIO g = Inputs["RefreshSignal"] ?? throw new InvalidOperationException("ReadCalibFile缺少输入端口 RefreshSignal（检查 ReadCalibFileModu.xml 声明）");
			_ = (g.Children["RefreshSignal"] ?? throw new InvalidOperationException("ReadCalibFile缺少输入端口 RefreshSignal/RefreshSignal")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["SnapImage"] ?? throw new InvalidOperationException("ReadCalibFile缺少输入端口 SnapImage（检查 ReadCalibFileModu.xml 声明）");
			_ = (g.Children["SnapImagePointX1"] ?? throw new InvalidOperationException("ReadCalibFile缺少输入端口 SnapImage/SnapImagePointX1")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["TeachWorld"] ?? throw new InvalidOperationException("ReadCalibFile缺少输入端口 TeachWorld（检查 ReadCalibFileModu.xml 声明）");
			_ = (g.Children["TeachWorldPointX1"] ?? throw new InvalidOperationException("ReadCalibFile缺少输入端口 TeachWorld/TeachWorldPointX1")).GetValue(ExecuteCount, 0);
		}
	}

	/// <summary>只写声明中存在的输出端口；数值字段为真机标定前的「待实机验」占位，不伪造结果。</summary>
	private void Publish(ReadCalibFileOutcome outcome)
	{
		PublishInt("ModuStatus", outcome.ModuStatus);
		PublishDouble("ModuRunTime", outcome.ModuRunTimeMs);
		PublishDouble("CalibMatrix", 0.0);
		PublishDouble("PixelPrecision", 0.0);
		PublishDouble("PixelPrecisionX", 0.0);
		PublishDouble("PixelPrecisionY", 0.0);
		PublishDouble("RotDirectionState", 0.0);
		PublishDouble("IsRightCoorA", 0.0);
		PublishDouble("RotError", 0.0);
		PublishDouble("RotWorldError", 0.0);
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
