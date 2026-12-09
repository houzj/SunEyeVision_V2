using System;
using System.Reflection;
using SunEyeVision.Log;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 相机IO通信的「关联相机」选择器（原厂 CameraIOModuleControl.dll 内
/// <c>Apps.XmlParser.ParamTab.Enumeration_CameraSelector : Enumeration_ModuleSelector</c>）。
/// 证据：ilspycmd -p 反编译
/// C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\Communication\CameraIOModule\
/// CameraIOModuleControl.dll（仅此一个类 + datatemplate/paramusercontroldatatemplate.xaml，
/// 后者只是转引 Apps.XmlUI 的共享模板，不含额外控件 XAML）；同名反编译副本见
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/CameraIOModuleControl/
/// Apps.XmlParser.ParamTab/Enumeration_CameraSelector.cs:5-14。
///
/// 原厂行为：先走基类的 <see cref="Enumeration_ModuleSelector.OpenGlobalCamera"/>（执行
/// <c>FunctionManager.Execute("GlobalCameraSet")</c>）；该键未注册/执行失败时，回退到
/// <c>ToolControl.CameraSet()</c> 直接刷新相机模块列表。本仓 XmlParser 不能编译期引用
/// SunEyeVision.Controls.Wpf（宿主控件层引用 XmlParser，直接引用会成环），因此回退用反射调用；
/// 类型不存在时只记录日志，不改变「选择器已识别、参数页不再丢弃 CameraID 节点」这一主路径。
/// </summary>
public class Enumeration_CameraSelector : Enumeration_ModuleSelector
{
	private const string ToolControlTypeName = "SunEyeVision.Controls.Wpf.ToolControl, SunEyeVision.Controls.Wpf";

	public override bool OpenGlobalCamera()
	{
		if (!base.OpenGlobalCamera())
		{
			OpenCameraManagerFallback();
		}
		return true;
	}

	private static void OpenCameraManagerFallback()
	{
		try
		{
			Type toolControlType = Type.GetType(ToolControlTypeName, throwOnError: false);
			MethodInfo cameraSet = toolControlType?.GetMethod(
				"CameraSet",
				BindingFlags.Public | BindingFlags.Static,
				null,
				Type.EmptyTypes,
				null);
			if (cameraSet == null)
			{
				LogHelper.Info("Enumeration_CameraSelector: 未找到 SunEyeVision.Controls.Wpf.ToolControl.CameraSet，跳过相机管理回退");
				return;
			}
			cameraSet.Invoke(null, null);
		}
		catch (Exception ex)
		{
			LogHelper.Error("Enumeration_CameraSelector: 相机管理回退失败:" + ex);
		}
	}
}
