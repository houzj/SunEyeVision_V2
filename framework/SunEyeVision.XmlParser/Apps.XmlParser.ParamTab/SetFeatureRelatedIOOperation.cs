// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/SetFeatureRelatedIOOperation.cs（173 行）
//   原厂 ShapePropertyConfig.xml:185,214 声明本 Operation（Trigger 值变化）。
//   本仓 XML 已照搬声明但实现类漏迁；本文件为原厂实现逐行照搬，仅机械改名：
//   Apps.*→SunEyeVision.*、Hik.Xml→SunEyeVision.Xml、VM.Core→SunEyeVision.Core、
//   VM.PlatformSDKCS→SunEyeVision.PlatformSDKCS、VMControls.*→SunEyeVision.Controls.*、
//   VmModule→SevModule、VmIO→SevIO、DynamicVmIO→DynamicSevIO、VmConstantIO→SevConstantIO、
//   VmSolution→SevSolution、VmException→SevCoreException、IVMGroup→ISevGroup、
//   IVmProcedure→ISevProcedure、HikMessageBox→SevMessageBox、
//   ShowMessage.ShowVmExceptionMessage→ShowSevExceptionMessage、vmIOs→sevIOs、InitVmIOs→InitSevIOs。
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.ErrorCode;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Xml;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class SetFeatureRelatedIOOperation : IOperation
{
	private const int filterStrLen = 64;

	public string TargetName = "";

	public Setter Executor { get; set; }

	public bool Working { get; }

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}

	public SetFeatureRelatedIOOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null || Params == null || Params.Length < 2 || !(Params[0] is NameValueItem nameValueItem))
		{
			return;
		}
		int num = 0;
		ButtonSelecter buttonSelecter = nameValueItem as ButtonSelecter;
		if (buttonSelecter != null)
		{
			num = buttonSelecter.Type;
		}
		string filterString = Params[1] as string;
		BaseNode baseNode = nameValueItem.GetTopBaseNode() as BaseNode;
		if (!((baseNode as IOwner)?.Owner is SevModule vmModule) || ExtraParams.Length <= 1)
		{
			return;
		}
		string text = ExtraParams[0];
		SevIO vmIO = null;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		Object parentNode = nameValueItem.GetParentNode<Object>();
		Feature feature = parentNode?.GetFeatureByName(text);
		if (feature == null)
		{
			return;
		}
		vmIO = feature.sevIOs.OfType<SevIO>()?.FirstOrDefault((SevIO p) => ExtraParams.Contains(p.TypeName));
		if (vmIO == null)
		{
			vmIO = new DynamicSevIO
			{
				Name = GetUniqueName(vmModule, text + "MappingIO"),
				Root = vmModule,
				Parent = vmModule,
				TypeName = ExtraParams[1],
				Visible = false,
				VisibleInResultTree = false,
				CustomVisibleA = false
			};
			vmModule.Outputs.Add(vmIO);
			feature.SetMapping(vmIO.Name);
			parentNode?.InitSevIOs();
			if (vmModule.StrModuleName.Equals("ShellModule"))
			{
				try
				{
					((IUserStringData)vmModule.Params)["AddPositionIO"] = vmIO.Name;
				}
				catch (SevCoreException ex)
				{
					string text2 = "AddPositionIO error, " + AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + Environment.NewLine;
					text2 = text2 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
					LogHelper.moduleLog.Error(text2);
				}
			}
		}
		SevIO outputFilter = null;
		string BindingIndex = null;
		bool isBindGlobalVar = false;
		if (!SetFilterSourceOperation.GetOutputInfo(vmModule, filterString, ref outputFilter, ref BindingIndex, ref isBindGlobalVar))
		{
			buttonSelecter?.SetPropertyValueByNameNotrigger("CurValueA", buttonSelecter.OldCurValue);
			return;
		}
		if (outputFilter != null)
		{
			if (outputFilter != SevSolution.ExternIO && outputFilter.Root == null)
			{
				outputFilter.Root = vmModule;
			}
			if (string.IsNullOrEmpty(outputFilter.TypeName))
			{
				outputFilter.TypeName = vmIO.TypeName;
			}
			if (outputFilter is SevConstantIO vmConstantIO && !SetFilterSourceOperation.CheckValue(vmConstantIO.Name, vmIO.TypeName))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("订阅失败"), MessageIcons.Warning);
				return;
			}
			if (vmIO.TypeName != outputFilter.TypeName)
			{
				vmIO.TypeName = outputFilter.TypeName;
			}
		}
		SetIoParams(vmModule);
		IEnumerable enumerable = null;
		enumerable = ((!(outputFilter is SevConstantIO vmConstantIO2)) ? vmIO.Value : vmConstantIO2.Value);
		vmIO.RelateIO = outputFilter;
		vmIO.RelateIndex = SetFilterSourceOperation.GetBindIndex(vmModule, BindingIndex);
		vmIO.Value = enumerable;
		parentNode?.ClearValueStore();
		parentNode?.UpdateValue(new PropertyEventArgs
		{
			PropertyName = nameValueItem.NameA
		});
	}

	private void SetIoParams(SevModule module)
	{
		try
		{
			(module as ISevGroup)?.SetIoParams();
			(module as ISevProcedure)?.SetIoParams();
		}
		catch (SevCoreException vmException)
		{
			ShowMessage.ShowSevExceptionMessage(vmException);
		}
	}

	private string GetUniqueName(SevModule module, string startName)
	{
		IEnumerable<string> source = from p in module.Inputs.GetAllIO().Concat(module.Outputs.GetAllIO())
			select p.Name;
		string text = startName;
		int num = 0;
		while (true)
		{
			text = startName + num;
			if (!source.Contains("%" + text + "%"))
			{
				break;
			}
			num++;
		}
		return text;
	}
}
