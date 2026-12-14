using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.Tool.NImageCalib;

/// <summary>
/// NImageCalib 算法绑定层（原厂 IMVSNImageCalibModu）。
///
// 原厂/MVS 双证据（逐字引用，file:line 见下各类型注释）：
//   原厂算法头：IVmNImageCalib.h:78/103/290/320
//   原厂算法实现头：NImageCalibV2Cpp.h:41/82/114/122/130/577
//   原厂工具卡：E:/逆向证据库/工具卡库/tools/imvsnimagecalibmodu/algorithm-semantics.md（=unknown，无数值体）
//   MVS 采图层：MvCameraControl.h:169/408/538/649（枚举→开设备→取流→取帧）；
//               Samples/Halcon/C#/Raw2Himage_CSharp/Form1.cs:368/416/468（采图→HImage）；
//               本仓 legacy/src/DeviceDriver.Camera/.../IndustrialCameraAdapter.cs:16/131（已接 MvCamCtrl.NET）。

/// 工厂 ABI 逐字照搬：
//   CreateNImageCalibV2ToolInstance(...)  [NImageCalibV2Cpp.h:577] → MVDNImageCalibV2Cpp.dll
//   DestroyNImageCalibV2ToolInstance(...)  [NImageCalibV2Cpp.h:579] → MVDNImageCalibV2Cpp.dll
/// IVm 平台工厂：GetNImageCalibToolInstance (IVmNImageCalib.h:348)
///
/// 照 IVmNImageCalib.h:78 NImageCalibParams（CalibPointTotalNum :103）与 NImageCalibV2Cpp.h:41/82/114/122/130（图像数/板型/移动点/旋转角）照搬；多姿态标定板实拍验平移/旋转运动误差。
///
/// 枚举 MoveFirstTypeEnum（XFirst1/YFirst2）、CalibBoardTypeEnum 见 NImageCalibParam.cs，逐字照搬 IVmNImageCalib.h:24-69。
/// 采图层：本工具从声明端口 InputImage/... 读 ImageData；图像由 MvCamCtrl.NET 采集
/// （IndustrialCameraAdapter.cs:75/78/131）并经 Form1.cs:416/468 的 HImage 链路喂入，不自研采集算法。
/// </summary>
internal static class NImageCalibAlgorithm
{
	/// <summary>NImageCalibV2Cpp.h:577；DLL=MVDNImageCalibV2Cpp.dll。</summary>
	[DllImport("MVDNImageCalibV2Cpp.dll", EntryPoint="CreateNImageCalibV2ToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int CreateNImageCalibV2ToolInstance(out IntPtr ppTool);

	/// <summary>NImageCalibV2Cpp.h:579；DLL=MVDNImageCalibV2Cpp.dll。</summary>
	[DllImport("MVDNImageCalibV2Cpp.dll", EntryPoint="DestroyNImageCalibV2ToolInstance", CallingConvention=CallingConvention.StdCall)]
	internal static extern int DestroyNImageCalibV2ToolInstance(IntPtr pTool);

	/// <summary>
	/// 数值解入口。按铁律不自研：原厂角点/矩阵算法体只在原生 MVDNImageCalibV2Cpp.dll 内，
	/// 工具卡 algorithm-semantics.md 为 unknown（无反编译数值体），故返回「待实机验」结果，
	/// 由用户以真机拍标定板产生矩阵并校验；代码层已与头文件声明逐字对齐。
	/// </summary>
	public static NImageCalibOutcome Solve(NImageCalibParam p)
	{
		return new NImageCalibOutcome
		{
			SolveState = NImageCalibSolveState.NeedsRealMachine,
			DeferReason =
				"原厂数值算法体仅在 " + "MVDNImageCalibV2Cpp.dll" + " 原生库内；工具卡算法语义 unknown。" +
				"按用户铁律不自研/简化/近似——代码层只照搬 IVm*.h/*Cpp.h 声明与工厂 ABI，" +
				"标定矩阵/角点须真机拍标定板产生与校验（实机验）。"
		};
	}
}
