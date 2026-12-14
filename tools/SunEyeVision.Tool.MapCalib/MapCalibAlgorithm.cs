using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.Tool.MapCalib;

/// <summary>
/// MapCalib 算法绑定层（原厂 IMVSMapCalibModu）。
///
// 原厂/MVS 双证据（逐字引用，file:line 见下各类型注释）：
//   原厂算法头：IVmMapCalib.h:27/128/194/371/412
//   原厂算法实现头：MapCalibCpp.h:26/137/194/389/489
//   原厂工具卡：E:/逆向证据库/工具卡库/tools/imvsmapcalibmodu/algorithm-semantics.md（=unknown，无数值体）
//   MVS 采图层：MvCameraControl.h:169/408/538/649（枚举→开设备→取流→取帧）；
//               Samples/Halcon/C#/Raw2Himage_CSharp/Form1.cs:368/416/468（采图→HImage）；
//               本仓 legacy/src/DeviceDriver.Camera/.../IndustrialCameraAdapter.cs:16/131（已接 MvCamCtrl.NET）。

/// 工厂 ABI 逐字照搬：
//   CreateMapCalibToolInstance(...)  [MapCalibCpp.h:489] → MVDMapCalibCpp.dll
//   DestroyMapCalibToolInstance(...)  [MapCalibCpp.h:491] → MVDMapCalibCpp.dll
/// IVm 平台工厂：GetMapCalibToolInstance (IVmMapCalib.h:440)
///
/// 照 IVmMapCalib.h:27 InputTypeEnum（InputImage1/InputFile2）与 MapCalibCpp.h:26/137/194 三模式（两图/两文件/单标定板）照搬；XRatio/YRatio/映射误差须真机验。
///
/// 枚举 InputTypeEnum / CalibBoardTypeEnum / HomoFreedomEnum / WeightFunEnum 见 MapCalibParam.cs，逐字照搬 IVmMapCalib.h:24-119。
/// 采图层：本工具从声明端口 InputImage/... 读 ImageData；图像由 MvCamCtrl.NET 采集
/// （IndustrialCameraAdapter.cs:75/78/131）并经 Form1.cs:416/468 的 HImage 链路喂入，不自研采集算法。
/// </summary>
internal static class MapCalibAlgorithm
{
	/// <summary>MapCalibCpp.h:489；DLL=MVDMapCalibCpp.dll。</summary>
	[DllImport("MVDMapCalibCpp.dll", EntryPoint="CreateMapCalibToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int CreateMapCalibToolInstance(out IntPtr ppTool);

	/// <summary>MapCalibCpp.h:491；DLL=MVDMapCalibCpp.dll。</summary>
	[DllImport("MVDMapCalibCpp.dll", EntryPoint="DestroyMapCalibToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int DestroyMapCalibToolInstance(IntPtr pTool);

	/// <summary>
	/// 数值解入口。按铁律不自研：原厂角点/矩阵算法体只在原生 MVDMapCalibCpp.dll 内，
	/// 工具卡 algorithm-semantics.md 为 unknown（无反编译数值体），故返回「待实机验」结果，
	/// 由用户以真机拍标定板产生矩阵并校验；代码层已与头文件声明逐字对齐。
	/// </summary>
	public static MapCalibOutcome Solve(MapCalibParam p)
	{
		return new MapCalibOutcome
		{
			SolveState = MapCalibSolveState.NeedsRealMachine,
			DeferReason =
				"原厂数值算法体仅在 " + "MVDMapCalibCpp.dll" + " 原生库内；工具卡算法语义 unknown。" +
				"按用户铁律不自研/简化/近似——代码层只照搬 IVm*.h/*Cpp.h 声明与工厂 ABI，" +
				"标定矩阵/角点须真机拍标定板产生与校验（实机验）。"
		};
	}
}
