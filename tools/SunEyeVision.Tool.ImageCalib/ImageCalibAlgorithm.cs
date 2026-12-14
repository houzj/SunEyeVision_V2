using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.Tool.ImageCalib;

/// <summary>
/// ImageCalib 算法绑定层（原厂 IMVSImageCalibModu）。
///
// 原厂/MVS 双证据（逐字引用，file:line 见下各类型注释）：
//   原厂算法头：IVmImageCalib.h:38/108/126/329/382
//   原厂算法实现头：ImageCalibCpp.h:22/51/248/390
//   原厂工具卡：E:/逆向证据库/工具卡库/tools/imvsimagecalibmodu/algorithm-semantics.md（=unknown，无数值体）
//   MVS 采图层：MvCameraControl.h:169/408/538/649（枚举→开设备→取流→取帧）；
//               Samples/Halcon/C#/Raw2Himage_CSharp/Form1.cs:368/416/468（采图→HImage）；
//               本仓 legacy/src/DeviceDriver.Camera/.../IndustrialCameraAdapter.cs:16/131（已接 MvCamCtrl.NET）。

/// 工厂 ABI 逐字照搬：
//   CreateImageCalibToolInstance(...)  [ImageCalibCpp.h:390] → MVDImageCalibCpp.dll
//   DestroyImageCalibToolInstance(...)  [ImageCalibCpp.h:392] → MVDImageCalibCpp.dll
/// IVm 平台工厂：GetImageCalibToolInstance (IVmImageCalib.h:410)
///
/// 照 IVmImageCalib.h:38 CalibBoardTypeEnum、:108 权重函数、CorrectModelEnum(:24 Linear1/Radial2/PersRadial3) 与 ImageCalibCpp.h:51 GetPerspectiveCenterPoint 照搬；透视中心点/畸变矩阵须真机拍标定板验。
///
/// 枚举 CorrectModelEnum / CalibBoardTypeEnum / HomoFreedomEnum / CalibBoardWeightFunEnum 见 ImageCalibParam.cs，逐字照搬 IVmImageCalib.h:24-117。
/// 采图层：本工具从声明端口 InputImage/... 读 ImageData；图像由 MvCamCtrl.NET 采集
/// （IndustrialCameraAdapter.cs:75/78/131）并经 Form1.cs:416/468 的 HImage 链路喂入，不自研采集算法。
/// </summary>
internal static class ImageCalibAlgorithm
{
	/// <summary>ImageCalibCpp.h:390；DLL=MVDImageCalibCpp.dll。</summary>
	[DllImport("MVDImageCalibCpp.dll", EntryPoint="CreateImageCalibToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int CreateImageCalibToolInstance(out IntPtr ppTool);

	/// <summary>ImageCalibCpp.h:392；DLL=MVDImageCalibCpp.dll。</summary>
	[DllImport("MVDImageCalibCpp.dll", EntryPoint="DestroyImageCalibToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int DestroyImageCalibToolInstance(IntPtr pTool);

	/// <summary>
	/// 数值解入口。按铁律不自研：原厂角点/矩阵算法体只在原生 MVDImageCalibCpp.dll 内，
	/// 工具卡 algorithm-semantics.md 为 unknown（无反编译数值体），故返回「待实机验」结果，
	/// 由用户以真机拍标定板产生矩阵并校验；代码层已与头文件声明逐字对齐。
	/// </summary>
	public static ImageCalibOutcome Solve(ImageCalibParam p)
	{
		return new ImageCalibOutcome
		{
			SolveState = ImageCalibSolveState.NeedsRealMachine,
			DeferReason =
				"原厂数值算法体仅在 " + "MVDImageCalibCpp.dll" + " 原生库内；工具卡算法语义 unknown。" +
				"按用户铁律不自研/简化/近似——代码层只照搬 IVm*.h/*Cpp.h 声明与工厂 ABI，" +
				"标定矩阵/角点须真机拍标定板产生与校验（实机验）。"
		};
	}
}
