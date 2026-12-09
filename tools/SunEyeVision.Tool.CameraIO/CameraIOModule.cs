using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.CameraIO;

/// <summary>
/// 相机IO通信模块（原厂 Communication/CameraIOModule，工具箱名 CameraIOOutput）。
///
/// 端口（CameraIOModule.xml:29-42）：
///   输入 io1,io2,io0,io3,io4（注意声明顺序是 io1,io2,io0,io3,io4，本模块按声明同名读取，不重排）；
///   输出 ModuRunTime(float)/ModuStatus(int)/StrResult(string)。
/// 参数（CameraIOModuleAlgorithm.xml:3-30）：
///   IOOutType=2、DurationTimeEnable=True、IODurationTime=500(1..10000)、CameraType=1、CameraID=-1。
/// 语义（.tools/vm-manual.txt:17089-17118）：
///   按相机类型读取 2/3/4 路 io 条件；订阅串与 IOOutType 一致时对该路做电平反转，
///   可选持续时间；所有条件项都是 OK 才输出 StrResult=OK，否则 NG。
///
/// 执行侧边界：本仓没有相机 IO 写通道——
///   · v2 无相机契约，ICameraAdapter 仅存在于 legacy/src/DeviceDriver.Camera，且没有 IO 写方法；
///   · ImageSourceModule 目前只读本地文件，不能代表「关联全局相机」并下发 LineSelector/LineInverter；
///   因此 ExecuteModule 完成参数解析、条件求值与 StrResult 后显式抛 NotSupportedException，
///   绝不以「空跑成功」冒充已输出相机 IO。纯逻辑见 CameraIOLogic（可单测）。
/// </summary>
public class CameraIOModule : SevModule
{
	// 原厂声明顺序（CameraIOModule.xml:31-35）：io1,io2,io0,io3,io4，必须逐字保留。
	internal static readonly string[] DeclaredInputPorts = { "io1", "io2", "io0", "io3", "io4" };

	public CameraIOModule(object param)
		: base(param, "CameraIOModule")
	{
	}

	protected override void OnModuleCreated()
	{
		// 原厂 CameraIOModuTool 构造时 new CameraIOParam(ID)（CameraIOModuleCs.decompiled.cs:63-72、251-259）。
		_ = new CameraIOParam(ID);
	}

	public override void ExecuteModule()
	{
		foreach (string inputName in DeclaredInputPorts)
		{
			if (Inputs[inputName] == null)
			{
				throw new InvalidOperationException(
					$"相机IO通信缺少输入端口 {inputName}（检查 CameraIOModule.xml:29-36 声明）");
			}
		}
		RequireOutput("ModuRunTime");
		RequireOutput("ModuStatus");
		SevIO resultPort = RequireOutput("StrResult");

		CameraIOParameters parameters = CameraIOLogic.Parse(key =>
			TryGetParam(key, out string value) ? value : null);
		CameraIOPlan plan = CameraIOLogic.BuildPlan(parameters, name =>
			Inputs[name]?.GetValue(ExecuteCount, 0) as string);

		// 原厂 Process 在相机写失败时仍写 StrResult/ModuStatus（CameraIOModule.dll
		// CCameraIOModule::Process 0x18000ae60 的 LAB_18000b6c4）；这里保留 StrResult，
		// 执行状态由抛异常置 NG，避免结果端口空白但节点却显示成功。
		PublishStringOutputValue(resultPort, plan.StrResult);
		ReportedResultOk = false;

		string conditionText = string.Join(",", plan.Conditions.Select(p => $"{p.InputName}={p.Value}({(p.Invert ? "反转" : "保持")})"));
		throw new NotSupportedException(
			"相机IO输出未实现：本仓未迁移相机 IO 写通道，不能对关联全局相机下发 LineSelector/LineInverter 或电平反转。"
			+ $" 已解析 CameraID={parameters.CameraID}，CameraType={(int)parameters.CameraType}，"
			+ $"IOOutType={(int)parameters.IOOutType}，DurationTimeEnable={parameters.DurationTimeEnable}，"
			+ $"IODurationTime={parameters.IODurationTime}ms，条件=[{conditionText}]，StrResult={plan.StrResult}。"
			+ " 原因：v2 无相机契约（ICameraAdapter 仅存在于 legacy/src/DeviceDriver.Camera，且无 IO 写方法），"
			+ "ImageSourceModule 目前只读本地文件；本模块显式拒绝，不空跑成功。");
	}

	private SevIO RequireOutput(string name)
	{
		return Outputs[name] ?? throw new InvalidOperationException(
			$"相机IO通信缺少输出端口 {name}（检查 CameraIOModule.xml:38-42 声明）");
	}
}
