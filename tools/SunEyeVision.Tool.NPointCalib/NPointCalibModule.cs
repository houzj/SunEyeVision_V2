using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.NPointCalib;

/// <summary>
/// N点标定模块（原厂 Calibration/IMVSNPointCalibModu）。
/// 端口逐字沿用 modules/Calibration/IMVSNPointCalibModu/IMVSNPointCalibModu.xml 声明；参数沿用 IMVSNPointCalibModuAlgorithm.xml。
/// 采图层：InputImage 端口的 ImageData 由本仓 IndustrialCameraAdapter（MvCamCtrl.NET，
/// IndustrialCameraAdapter.cs:16/75/78/131）+ MVS→HImage 范例（Form1.cs:368/416/468）供给，不自研采集。
/// 执行链读端口→装载原厂参数→调 NPointCalibAlgorithm.Solve；数值解按铁律标「待实机验」不自研。
/// </summary>
public class NPointCalibModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public NPointCalibModule(object param)
		: base(param, "IMVSNPointCalibModu")
	{
	}

	/// <summary>
	/// 建模块时写入原厂 C++ 构造函数设定的标定点数结构（平移9 + 旋转3，共12个槽位）。
	/// 证据（全链路追溯 2026-12-13）：原厂 DLL CIMVSNPointCalibModu.dll
	/// 构造函数 CIMVSNPointCalibModu::CIMVSNPointCalibModu @0x180038500 明写：
	///   *(this+0x164b8)=9  → CalibPointTotalNum（平移点数）
	///   *(this+0x164bc)=3  → RotPointTotalNum（旋转点数）
	/// GetAllParamList @0x180038880 / GetParam @0x180039c20 把这两个字段作为默认参数表交给
	/// 服务端写进方案；客户端 NPointList.Init()（本仓与原厂反编译逐字一致）读
	/// CalibPointTotalNum + RotPointTotalNum = 9+3 建 0~11 共12行，运行时只更新各点的值。
	/// 本仓无服务端（SevModule.cs:1866 注释），ApplyDefaultParams 只照搬了 AlgorithmTab 声明
	/// （其 CurValue/DefaultValue=0 是界面模板值，会被服务端写入的构造值覆盖），故需在
	/// OnModuleCreated 按原厂构造函数补齐。仅键不存在时写，重开已有方案不覆盖用户保存值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		// 仅当参数仍是 AlgorithmTab 声明的模板值时才用原厂构造值覆盖：
		// 新建模块时 ApplyDefaultParams 已按声明写入 CalibPointTotalNum=9 / RotPointTotalNum=0，
		// 这里把 rot 补成原厂构造函数的 3；用户改过并保存的方案值（≠模板值）保持不动。
		if (!TryGetParam("RotPointTotalNum", out string rotText) || rotText == "0")
		{
			SetParamValue("RotPointTotalNum", "3");
		}
	}

	public override void ExecuteModule()
	{
		long started = Stopwatch.GetTimestamp();
		NPointCalibParam p = NPointCalibParam.Load(Params);
		ValidateInputs();
		NPointCalibOutcome outcome = NPointCalibAlgorithm.Solve(p);
		outcome.ModuRunTimeMs = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;
		Publish(outcome);
	}

	/// <summary>校验声明端口存在并触发一次取值，缺端口时显式报错（不静默回退）。</summary>
	private void ValidateInputs()
	{
		{
			SevIO g = Inputs["Image Point"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 Image Point（检查 IMVSNPointCalibModu.xml 声明）");
			_ = (g.Children["ImagePointX"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 Image Point/ImagePointX")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["Physical Point"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 Physical Point（检查 IMVSNPointCalibModu.xml 声明）");
			_ = (g.Children["PhysicalPointX"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 Physical Point/PhysicalPointX")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["ImageRotateAngle"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 ImageRotateAngle（检查 IMVSNPointCalibModu.xml 声明）");
			_ = (g.Children["ImageRotateAngle"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 ImageRotateAngle/ImageRotateAngle")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["WorldRotateAngle"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 WorldRotateAngle（检查 IMVSNPointCalibModu.xml 声明）");
			_ = (g.Children["WorldRotateAngle"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 WorldRotateAngle/WorldRotateAngle")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["Trigger"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 Trigger（检查 IMVSNPointCalibModu.xml 声明）");
			_ = (g.Children["Trigger"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 Trigger/Trigger")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["TeachFlagInput"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 TeachFlagInput（检查 IMVSNPointCalibModu.xml 声明）");
			_ = (g.Children["TeachFlagInput"] ?? throw new InvalidOperationException("NPointCalib缺少输入端口 TeachFlagInput/TeachFlagInput")).GetValue(ExecuteCount, 0);
		}
	}

	/// <summary>只写声明中存在的输出端口；数值字段为真机标定前的「待实机验」占位，不伪造结果。</summary>
	private void Publish(NPointCalibOutcome outcome)
	{
		PublishInt("ModuStatus", outcome.ModuStatus);
		PublishDouble("ModuRunTime", outcome.ModuRunTimeMs);
		PublishDouble("CalibStatus", 0.0);
		PublishDouble("CalibCurIndex", 0.0);
		PublishDouble("CalibTotalNum", 0.0);
		PublishDouble("CalibErrStatus", 0.0);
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
