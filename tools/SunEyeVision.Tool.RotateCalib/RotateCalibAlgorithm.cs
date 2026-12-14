using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.Tool.RotateCalib;

/// <summary>
/// RotateCalib 算法绑定层（原厂 RotateCalibModu）。
///
// 原厂/MVS 双证据（逐字引用，file:line 见下各类型注释）：
//   原厂算法头：IVmRotateCalib.h:24/68/84/112
//   原厂算法实现头：CalibTransCpp.h:16/70/210/301
//   原厂工具卡：E:/逆向证据库/工具卡库/tools/rotatecalibmodu/algorithm-semantics.md（=unknown，无数值体）
//   MVS 采图层：MvCameraControl.h:169/408/538/649（枚举→开设备→取流→取帧）；
//               Samples/Halcon/C#/Raw2Himage_CSharp/Form1.cs:368/416/468（采图→HImage）；
//               本仓 legacy/src/DeviceDriver.Camera/.../IndustrialCameraAdapter.cs:16/131（已接 MvCamCtrl.NET）。

/// 工厂 ABI 逐字照搬：
//   CreateCalibTransToolInstance(...)  [CalibTransCpp.h:301] → MVDCalibTransCpp.dll
//   DestroyCalibTransToolInstance(...)  [CalibTransCpp.h:304] → MVDCalibTransCpp.dll
/// IVm 平台工厂：GetRotateCalibToolInstance (IVmRotateCalib.h:141)
///
/// 照 IVmRotateCalib.h:24 RotateCalibParams、:84 GetRemainCount、CalibTransCpp.h:16 ICalibRobotPose 照搬；旋转中心/误差须真机验。
///
/// 无枚举（IVmRotateCalib.h 全文无 typedef enum）。参数 FilePath / RevOutputFlag 逐字照搬 IVmRotateCalib.h:24-66。
/// 采图层：本工具从声明端口 InputImage/... 读 ImageData；图像由 MvCamCtrl.NET 采集
/// （IndustrialCameraAdapter.cs:75/78/131）并经 Form1.cs:416/468 的 HImage 链路喂入，不自研采集算法。
/// </summary>
internal static class RotateCalibAlgorithm
{
	/// <summary>CalibTransCpp.h:301；DLL=MVDCalibTransCpp.dll。</summary>
	[DllImport("MVDCalibTransCpp.dll", EntryPoint="CreateCalibTransToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int CreateCalibTransToolInstance(out IntPtr ppTool);

	/// <summary>CalibTransCpp.h:304；DLL=MVDCalibTransCpp.dll。</summary>
	[DllImport("MVDCalibTransCpp.dll", EntryPoint="DestroyCalibTransToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int DestroyCalibTransToolInstance(IntPtr pTool);

	/// <summary>
	/// 数值解入口。按铁律不自研：原厂角点/矩阵算法体只在原生 MVDCalibTransCpp.dll 内，
	/// 工具卡 algorithm-semantics.md 为 unknown（无反编译数值体），故返回「待实机验」结果，
	/// 由用户以真机拍标定板产生矩阵并校验；代码层已与头文件声明逐字对齐。
	/// </summary>
	public static RotateCalibOutcome Solve(RotateCalibParam p)
	{
		return new RotateCalibOutcome
		{
			SolveState = RotateCalibSolveState.NeedsRealMachine,
			DeferReason =
				"原厂数值算法体仅在 " + "MVDCalibTransCpp.dll" + " 原生库内；工具卡算法语义 unknown。" +
				"按用户铁律不自研/简化/近似——代码层只照搬 IVm*.h/*Cpp.h 声明与工厂 ABI，" +
				"标定矩阵/角点须真机拍标定板产生与校验（实机验）。"
		};
	}
}
