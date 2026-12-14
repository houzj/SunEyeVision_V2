using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.CoordinateModule;

/// <summary>
/// 坐标系模块（原厂 Calibration/CoordinateModule）。
/// 端口逐字沿用 modules/Calibration/CoordinateModule/CoordinateModule.xml 声明；参数沿用 CoordinateModuleAlgorithm.xml。
/// 采图层：InputImage 端口的 ImageData 由本仓 IndustrialCameraAdapter（MvCamCtrl.NET，
/// IndustrialCameraAdapter.cs:16/75/78/131）+ MVS→HImage 范例（Form1.cs:368/416/468）供给，不自研采集。
/// 执行链读端口→装载原厂参数→调 CoordinateModuleAlgorithm.Solve；数值解按铁律标「待实机验」不自研。
/// </summary>
public class CoordinateModuleModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public CoordinateModuleModule(object param)
		: base(param, "CoordinateModule")
	{
	}

	/// <summary>
	/// 新建节点时写 RoiType 原厂默认二进制。
	/// 取证：原厂 CoordinateModule.dll 反编译仅编译入基类 CVmAlgModuleBase::ResetDefaultRoi，无本工具的 CxxxModu::ResetDefaultRoi 覆写符号（已证明无覆写）；
	/// 基类实现 VmAlgModuBase.cpp:3347-3365 / VmAlgModuBase.h:49-66 设 iRoiTypeIndex=IMVS_ROI_TYPE_IMAGE(1)，
	/// GenerateMultipleROIMsg :3109-3115 对 IMAGE 序列化为 2 字节 [1][0]（字节级印证 moduleframe-pseudocode/01648:19-33）。
	/// 仅键不存在时写，重开方案不覆盖用户已保存值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		SetBinaryParamDefault("RoiType", new byte[] { 1, 0 });
	}

	public override void ExecuteModule()
	{
		long started = Stopwatch.GetTimestamp();
		CoordinateModuleParam p = CoordinateModuleParam.Load(Params);
		ValidateInputs();
		CoordinateModuleOutcome outcome = CoordinateModuleAlgorithm.Solve(p);
		outcome.ModuRunTimeMs = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;
		Publish(outcome);
	}

	/// <summary>校验声明端口存在并触发一次取值，缺端口时显式报错（不静默回退）。</summary>
	private void ValidateInputs()
	{
		{
			SevIO g = Inputs["InputImage"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 InputImage（检查 CoordinateModule.xml 声明）");
			_ = (g.Children["InImage"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 InputImage/InImage")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["CalibMatrix"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 CalibMatrix（检查 CoordinateModule.xml 声明）");
			_ = (g.Children["CalibMatrix"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 CalibMatrix/CalibMatrix")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["Src Input Point"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 Src Input Point（检查 CoordinateModule.xml 声明）");
			_ = (g.Children["SrcPointX"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 Src Input Point/SrcPointX")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["Src Input Point"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 Src Input Point（检查 CoordinateModule.xml 声明）");
			_ = (g.Children["SrcPointY"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 Src Input Point/SrcPointY")).GetValue(ExecuteCount, 0);
		}
		{
			SevIO g = Inputs["SrcAngle"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 SrcAngle（检查 CoordinateModule.xml 声明）");
			_ = (g.Children["SrcAngle"] ?? throw new InvalidOperationException("CoordinateModule缺少输入端口 SrcAngle/SrcAngle")).GetValue(ExecuteCount, 0);
		}
	}

	/// <summary>只写声明中存在的输出端口；数值字段为真机标定前的「待实机验」占位，不伪造结果。</summary>
	private void Publish(CoordinateModuleOutcome outcome)
	{
		PublishInt("ModuStatus", outcome.ModuStatus);
		PublishDouble("ModuRunTime", outcome.ModuRunTimeMs);
		PublishDouble("CorCalibMatrix", 0.0);
		PublishDouble("CoordinateOriPointX", 0.0);
		PublishDouble("CoordinateOriPointY", 0.0);
		PublishDouble("CoordinateAxisXX", 0.0);
		PublishDouble("CoordinateAxisXY", 0.0);
		PublishDouble("CoordinateAxisYX", 0.0);
		PublishDouble("CoordinateAxisYY", 0.0);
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
