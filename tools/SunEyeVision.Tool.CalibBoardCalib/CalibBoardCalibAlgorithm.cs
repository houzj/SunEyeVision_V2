using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.Tool.CalibBoardCalib;

/// <summary>
/// CalibBoardCalib 算法绑定层（原厂 IMVSCalibBoardCalibModu）。
///
// 原厂/MVS 双证据（逐字引用，file:line 见下各类型注释）：
//   原厂算法头：IVmCalibBoardCalib.h:35/105/123/403/440
//   原厂算法实现头：CalibBoardCalibCpp.h:27/109/150/271/305/483
//   原厂工具卡：E:/逆向证据库/工具卡库/tools/imvscalibboardcalibmodu/algorithm-semantics.md（=unknown，无数值体）
//   MVS 采图层：MvCameraControl.h:169/408/538/649（枚举→开设备→取流→取帧）；
//               Samples/Halcon/C#/Raw2Himage_CSharp/Form1.cs:368/416/468（采图→HImage）；
//               本仓 legacy/src/DeviceDriver.Camera/.../IndustrialCameraAdapter.cs:16/131（已接 MvCamCtrl.NET）。

/// 工厂 ABI 逐字照搬：
//   CreateCalibBoardCalibToolInstance(...)  [CalibBoardCalibCpp.h:483] → MVDCalibBoardCalibCpp.dll
//   DestroyCalibBoardCalibToolInstance(...)  [CalibBoardCalibCpp.h:485] → MVDCalibBoardCalibCpp.dll
/// IVm 平台工厂：GetCalibBoardCalibToolInstance (IVmCalibBoardCalib.h:482)
///
/// 照 IVmCalibBoardCalib.h:35 CalibBoardTypeEnum（Checker1/Circle2/HKI7/HKII6/HKIV29/HKIIV28）、:105 权重函数与 CalibBoardCalibCpp.h:27 ICalibBoardCalibBasicParam 照搬；棋盘/圆点/海康 HKI/II/IV2 标定板角点与标定矩阵须真机验。
///
/// 枚举 CalibBoardTypeEnum / CoordinateModeEnum / HomoFreedomEnum / FilterStatusEnum / SubpixelWinAutoEnum / CircleBoardCircleModeEnum / CalibBoardWeightFunEnum 见 CalibBoardCalibParam.cs，逐字照搬 IVmCalibBoardCalib.h:24-116。
/// 采图层：本工具从声明端口 InputImage/... 读 ImageData；图像由 MvCamCtrl.NET 采集
/// （IndustrialCameraAdapter.cs:75/78/131）并经 Form1.cs:416/468 的 HImage 链路喂入，不自研采集算法。
/// </summary>
internal static class CalibBoardCalibAlgorithm
{
	/// <summary>CalibBoardCalibCpp.h:483；DLL=MVDCalibBoardCalibCpp.dll。</summary>
	[DllImport("MVDCalibBoardCalibCpp.dll", EntryPoint="CreateCalibBoardCalibToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int CreateCalibBoardCalibToolInstance(out IntPtr ppTool);

	/// <summary>CalibBoardCalibCpp.h:485；DLL=MVDCalibBoardCalibCpp.dll。</summary>
	[DllImport("MVDCalibBoardCalibCpp.dll", EntryPoint="DestroyCalibBoardCalibToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int DestroyCalibBoardCalibToolInstance(IntPtr pTool);

	/// <summary>
	/// 数值解入口。按铁律不自研：原厂角点/矩阵算法体只在原生 MVDCalibBoardCalibCpp.dll 内，
	/// 工具卡 algorithm-semantics.md 为 unknown（无反编译数值体），故返回「待实机验」结果，
	/// 由用户以真机拍标定板产生矩阵并校验；代码层已与头文件声明逐字对齐。
	/// </summary>
	public static CalibBoardCalibOutcome Solve(CalibBoardCalibParam p)
	{
		return new CalibBoardCalibOutcome
		{
			SolveState = CalibBoardCalibSolveState.NeedsRealMachine,
			DeferReason =
				"原厂数值算法体仅在 " + "MVDCalibBoardCalibCpp.dll" + " 原生库内；工具卡算法语义 unknown。" +
				"按用户铁律不自研/简化/近似——代码层只照搬 IVm*.h/*Cpp.h 声明与工厂 ABI，" +
				"标定矩阵/角点须真机拍标定板产生与校验（实机验）。"
		};
	}
}
