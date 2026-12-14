using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.Tool.CoordinateModule;

/// <summary>
/// CoordinateModule 算法绑定层（原厂 CoordinateModule）。
///
// 原厂/MVS 双证据（逐字引用，file:line 见下各类型注释）：
//   原厂算法头：IVmCoordinate.h:24/35/49/78/116
//   原厂算法实现头：IVmCoordinateTransform.h:24/85
//   原厂工具卡：E:/逆向证据库/工具卡库/tools/coordinatemodule/algorithm-semantics.md（=unknown，无数值体）
//   MVS 采图层：MvCameraControl.h:169/408/538/649（枚举→开设备→取流→取帧）；
//               Samples/Halcon/C#/Raw2Himage_CSharp/Form1.cs:368/416/468（采图→HImage）；
//               本仓 legacy/src/DeviceDriver.Camera/.../IndustrialCameraAdapter.cs:16/131（已接 MvCamCtrl.NET）。

/// 工厂 ABI 逐字照搬：
//   （无独立 MVD*Cpp 工厂；平台层工具，见 IVm 工厂说明）
/// IVm 平台工厂：CoordinateModuleTool::Run (IVmCoordinate.h:142)；坐标转换工厂 GetCoordinateTransformToolInstance (IVmCoordinateTransform.h:133)
///
/// 照 IVmCoordinate.h:116 CoordinateModuleTool（GetParamObj/GetResult/Run）与 IVmCoordinate.h:24 CordinateCreateEnum（Draw0/Subscribe1）、:35 InputWayEnum（ByPoint0/ByCoordinate1/ByMatrix2）照搬；GetCorCalibMatrix 坐标系标定结果须真机验。原判「无专用算法头」被推翻：实有 IVmCoordinate.h + IVmCoordinateTransform.h 两个头。
///
/// 枚举 CordinateCreateEnum / InputWayEnum 见 CoordinateModuleParam.cs，逐字照搬 IVmCoordinate.h:20-42；坐标转换参数见 IVmCoordinateTransform.h:24/85。
/// 采图层：本工具从声明端口 InputImage/... 读 ImageData；图像由 MvCamCtrl.NET 采集
/// （IndustrialCameraAdapter.cs:75/78/131）并经 Form1.cs:416/468 的 HImage 链路喂入，不自研采集算法。
/// </summary>
internal static class CoordinateModuleAlgorithm
{
	/// <summary>
	/// 数值解入口。按铁律不自研：原厂角点/矩阵算法体只在原生 iMVS-6000PlatformSDK.dll（平台层工具 CoordinateModuleTool::Run，非独立 MVD*Cpp） 内，
	/// 工具卡 algorithm-semantics.md 为 unknown（无反编译数值体），故返回「待实机验」结果，
	/// 由用户以真机拍标定板产生矩阵并校验；代码层已与头文件声明逐字对齐。
	/// </summary>
	public static CoordinateModuleOutcome Solve(CoordinateModuleParam p)
	{
		return new CoordinateModuleOutcome
		{
			SolveState = CoordinateModuleSolveState.NeedsRealMachine,
			DeferReason =
				"原厂数值算法体仅在 " + "iMVS-6000PlatformSDK.dll（平台层工具 CoordinateModuleTool::Run，非独立 MVD*Cpp）" + " 原生库内；工具卡算法语义 unknown。" +
				"按用户铁律不自研/简化/近似——代码层只照搬 IVm*.h/*Cpp.h 声明与工厂 ABI，" +
				"标定矩阵/角点须真机拍标定板产生与校验（实机验）。"
		};
	}
}
