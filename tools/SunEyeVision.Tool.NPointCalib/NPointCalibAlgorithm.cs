using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.Tool.NPointCalib;

/// <summary>
/// NPointCalib 算法绑定层（原厂 IMVSNPointCalibModu）。
///
// 原厂/MVS 双证据（逐字引用，file:line 见下各类型注释）：
//   原厂算法头：IVmNPointCalib.h:24/95/306/387/419
//   原厂算法实现头：NPointCalibCpp.h:21/35/67/417/508
//   原厂工具卡：E:/逆向证据库/工具卡库/tools/imvsnpointcalibmodu/algorithm-semantics.md（=unknown，无数值体）
//   MVS 采图层：MvCameraControl.h:169/408/538/649（枚举→开设备→取流→取帧）；
//               Samples/Halcon/C#/Raw2Himage_CSharp/Form1.cs:368/416/468（采图→HImage）；
//               本仓 legacy/src/DeviceDriver.Camera/.../IndustrialCameraAdapter.cs:16/131（已接 MvCamCtrl.NET）。

/// 工厂 ABI 逐字照搬：
//   CreateNPointCalibToolInstance(...)  [NPointCalibCpp.h:508] → MVDNPointCalibCpp.dll
//   DestroyNPointCalibToolInstance(...)  [NPointCalibCpp.h:511] → MVDNPointCalibCpp.dll
/// IVm 平台工厂：GetNPointCalibToolInstance (IVmNPointCalib.h:447)
///
/// 照 IVmNPointCalib.h:24 CalibPointGetEnum（触发采集0/手工输入1）、NPointCalibCpp.h:21/35/67（相机模式/原点/偏移点）照搬；触发采集点位与标定矩阵真机验，MVS 触发走 MvCameraControl.h:398 TriggerSoftware + IndustrialCameraAdapter.cs:398。
///
/// 枚举 CalibPointGetEnum / CameraModeEnum / HomoFreedomEnum / WeightFunEnum（含 Ransac4）见 NPointCalibParam.cs，逐字照搬 IVmNPointCalib.h:24-86。
/// 采图层：本工具从声明端口 InputImage/... 读 ImageData；图像由 MvCamCtrl.NET 采集
/// （IndustrialCameraAdapter.cs:75/78/131）并经 Form1.cs:416/468 的 HImage 链路喂入，不自研采集算法。
/// </summary>
internal static class NPointCalibAlgorithm
{
	/// <summary>NPointCalibCpp.h:508；DLL=MVDNPointCalibCpp.dll。</summary>
	[DllImport("MVDNPointCalibCpp.dll", EntryPoint="CreateNPointCalibToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int CreateNPointCalibToolInstance(out IntPtr ppTool);

	/// <summary>NPointCalibCpp.h:511；DLL=MVDNPointCalibCpp.dll。</summary>
	[DllImport("MVDNPointCalibCpp.dll", EntryPoint="DestroyNPointCalibToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int DestroyNPointCalibToolInstance(IntPtr pTool);

	/// <summary>
	/// 数值解入口。按铁律不自研：原厂角点/矩阵算法体只在原生 MVDNPointCalibCpp.dll 内，
	/// 工具卡 algorithm-semantics.md 为 unknown（无反编译数值体），故返回「待实机验」结果，
	/// 由用户以真机拍标定板产生矩阵并校验；代码层已与头文件声明逐字对齐。
	/// </summary>
	public static NPointCalibOutcome Solve(NPointCalibParam p)
	{
		return new NPointCalibOutcome
		{
			SolveState = NPointCalibSolveState.NeedsRealMachine,
			DeferReason =
				"原厂数值算法体仅在 " + "MVDNPointCalibCpp.dll" + " 原生库内；工具卡算法语义 unknown。" +
				"按用户铁律不自研/简化/近似——代码层只照搬 IVm*.h/*Cpp.h 声明与工厂 ABI，" +
				"标定矩阵/角点须真机拍标定板产生与校验（实机验）。"
		};
	}
}
