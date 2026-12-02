using System;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.ParamTab;

public class SetModuleParamBindOperation : IOperation
{
	private const int filterStrLen = 64;

	private bool IsShellModule = false;

	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public SetModuleParamBindOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null || !(Params[0] is ButtonSelecter buttonSelecter))
		{
			return;
		}
		string operationParamsA = buttonSelecter.DropOpenSetterA.OperationParamsA;
		string text = Params[1] as string;
		if (!(((buttonSelecter.GetTopBaseNode() is IOwner owner) ? owner.Owner : null) is SevModule sevModule) || ExtraParams.Length == 0)
		{
			return;
		}
		string paramName = ExtraParams[0];
		bool flag = true;
		bool flag2 = true;
		if (string.IsNullOrEmpty(text))
		{
			flag2 = false;
			flag = sevModule.ParamSubManager.DelModuleParamBinding(paramName, operationParamsA);
			sevModule.SetLinkWithVarNull(buttonSelecter.OldCurValue, (int)sevModule.ID, paramName, operationParamsA);
		}
		else
		{
			if (text.Length > 64)
			{
				string[] strArrMsg = new string[3]
				{
					AppLocalizationService.GetLang("Lang_ContentTooLarge"),
					AppLocalizationService.GetLang("长度上限"),
					64.ToString()
				};
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_Err"), strArrMsg, MessageIcons.Error);
				return;
			}
			if ((MathHelper.IsNumber(text) || MathHelper.IsConst(text)) && text != "TRIGGER_STRING" && text != "TRIGGER_STRING[]")
			{
				flag = sevModule.ParamSubManager.SetModuleParamBinding(paramName, operationParamsA, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_CONSTANT, text);
			}
			else if (text.Equals(SevSolution.ExternIO.Name + "[]") || text == SevSolution.ExternIO.Name)
			{
				flag = sevModule.ParamSubManager.SetModuleParamBinding(paramName, operationParamsA, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_GLOBAL, "", 0u, SevSolution.ExternIO.Name);
			}
			else
			{
				string text2 = "";
				int num = text.IndexOf('[', 0);
				if (num > 0)
				{
					text2 = text.Substring(num);
					text2 = text2.Replace("[", "").Replace("]", "");
					text = text.Remove(text.IndexOf('[', 0));
				}
				SevIO sevIO = sevModule.GetIoByPathFromAround(text);
				if (sevIO == null)
				{
					sevIO = SevSolution.Instance[text] as SevIO;
				}
				if (sevIO == null)
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_Err"), AppLocalizationService.GetLang("Lang_Subscribe_Nodata"), MessageIcons.Error, isTranslate: true);
					return;
				}
				if (text2.Contains('.'))
				{
					SevIO ioByPathFromAround = sevModule.GetIoByPathFromAround(text2);
					if (ioByPathFromAround == null)
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("Lang_Err"), AppLocalizationService.GetLang("Lang_Subscribe_Nodata"), MessageIcons.Error, isTranslate: true);
						return;
					}
					flag = sevModule.ParamSubManager.SetModuleParamBinding(paramName, operationParamsA, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE, "", sevIO.Root.ID, sevIO.Name, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_VARIABLE, "", ioByPathFromAround.Root.ID, ioByPathFromAround.Name);
				}
				else if (MathHelper.IsNumber(text2))
				{
					flag = sevModule.ParamSubManager.SetModuleParamBinding(paramName, operationParamsA, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE, "", sevIO.Root.ID, sevIO.Name, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_CONSTANT, text2);
				}
				else
				{
					sevModule.SetLinkWithVarNull(buttonSelecter.OldCurValue, (int)sevModule.ID, paramName, operationParamsA);
					flag = sevModule.ParamSubManager.SetModuleParamBinding(paramName, operationParamsA, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE, "", sevIO.Root.ID, sevIO.Name, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_ALL, "All");
					sevModule.SetLinkWithVar(paramName, operationParamsA, sevIO);
				}
			}
		}
		if (!flag & flag2)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("订阅失败"), MessageIcons.Warning);
			buttonSelecter.SetPropertyValueByNameNotrigger("CurValueA", null);
		}
	}

	private bool CheckValue(string val, string paramType)
	{
		try
		{
			if (string.IsNullOrEmpty(paramType))
			{
				return true;
			}
			string[] array = paramType.Split(';');
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				switch (array2[i])
				{
				case "string":
					return true;
				case "int":
				{
					int result2 = 0;
					if (int.TryParse(val, out result2))
					{
						return true;
					}
					break;
				}
				case "float":
				{
					float result3 = 0f;
					if (float.TryParse(val, out result3))
					{
						return true;
					}
					break;
				}
				case "double":
				{
					double result = 0.0;
					if (double.TryParse(val, out result))
					{
						return true;
					}
					break;
				}
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
