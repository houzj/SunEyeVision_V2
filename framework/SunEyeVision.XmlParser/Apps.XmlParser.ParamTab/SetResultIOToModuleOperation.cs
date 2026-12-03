using System;
using System.Collections;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Xml;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class SetResultIOToModuleOperation : IOperation
{
	private const int filterStrLen = 256;

	public string TargetName = "";

	public Setter Executor { get; set; }

	public bool Working { get; }

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}

	public SetResultIOToModuleOperation(string TName)
	{
		TargetName = TName;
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
					if (float.TryParse(val, out result3) && !float.IsNaN(result3))
					{
						return true;
					}
					break;
				}
				case "double":
				{
					double result = 0.0;
					if (double.TryParse(val, out result) && !double.IsNaN(result))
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

	public static SevIO GetBindIndex(SevModule node, string bindingIndex)
	{
		SevIO sevIO = null;
		if (!string.IsNullOrEmpty(bindingIndex))
		{
			if (bindingIndex.Contains('.'))
			{
				sevIO = node.GetIoByPathFromAround(bindingIndex);
			}
			else if (MathHelper.IsNumber(bindingIndex))
			{
				sevIO = new SevConstantIO
				{
					Name = bindingIndex
				};
			}
			if (sevIO == null)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("订阅失败"), MessageIcons.Warning);
			}
		}
		return sevIO;
	}

	public static bool GetOutputInfo(SevModule node, string filterString, ref SevIO outputFilter, ref string BindingIndex, ref bool isBindGlobalVar, bool isShellModule = false)
	{
		if (!string.IsNullOrEmpty(filterString))
		{
			if (filterString.Length > 256)
			{
				string[] strArrMsg = new string[3]
				{
					AppLocalizationService.GetLang("Lang_ContentTooLarge"),
					AppLocalizationService.GetLang("长度上限"),
					256.ToString()
				};
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_Err"), strArrMsg, MessageIcons.Error);
				return false;
			}
			if ((MathHelper.IsNumber(filterString) || MathHelper.IsConst(filterString)) && filterString != "TRIGGER_STRING" && filterString != "TRIGGER_STRING[]")
			{
				outputFilter = new SevConstantIO
				{
					Name = filterString
				};
			}
			else if (filterString.Equals(SevSolution.ExternIO.Name + "[]") || filterString == SevSolution.ExternIO.Name)
			{
				outputFilter = SevSolution.ExternIO;
			}
			else
			{
				int num = filterString.IndexOf('[', 0);
				if (num > 0)
				{
					BindingIndex = filterString.Substring(num);
					BindingIndex = BindingIndex.Replace("[", "").Replace("]", "");
					filterString = filterString.Remove(filterString.IndexOf('[', 0));
				}
				outputFilter = node.GetIoByPathFromAround(filterString);
				if (outputFilter == null)
				{
					outputFilter = SevSolution.Instance[filterString] as SevIO;
				}
				if (outputFilter == null)
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_Err"), AppLocalizationService.GetLang("Lang_Subscribe_Nodata"), MessageIcons.Error, isTranslate: true);
					return false;
				}
			}
		}
		return true;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null || Params == null || Params.Length < 2)
		{
			return;
		}
		NameValueItem parentItem = Params[0] as NameValueItem;
		if (parentItem == null)
		{
			return;
		}
		int num = 0;
		ButtonSelecter buttonSelecter = parentItem as ButtonSelecter;
		if (buttonSelecter != null)
		{
			num = buttonSelecter.Type;
		}
		string text = Params[1] as string;
		if (parentItem == null)
		{
			return;
		}
		BaseNode baseNode = parentItem.GetTopBaseNode() as BaseNode;
		if (!((baseNode as IOwner)?.Owner is SevModule sevModule) || ExtraParams.Length <= 1)
		{
			return;
		}
		string text2 = ExtraParams[0];
		string typeName = ExtraParams[1];
		if (!string.IsNullOrEmpty(text2))
		{
			SevIO sevIO = sevModule.GetIO(text2);
			if (sevIO != null)
			{
				sevModule.Outputs.Remove(sevIO);
				sevIO.IsResultShow = true;
			}
			else
			{
				sevIO = new DynamicSevIO
				{
					Name = text2,
					Root = sevModule,
					Parent = sevModule,
					TypeName = typeName,
					IsResultShow = true,
					Visible = false,
					VisibleInResultTree = false,
					CustomVisibleA = false
				};
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				sevModule.Outputs.Add(sevIO);
			}
		}
		if (!string.IsNullOrEmpty(text2))
		{
			SevIO iO = sevModule.GetIO(text2);
			if (iO == null && baseNode is SubAlgorithmTabRoot subAlgorithmTabRoot)
			{
				iO = sevModule.GetIO(AppLocalizationService.UnDoTranslate(text2 + "_" + subAlgorithmTabRoot.HashCode));
			}
			SevIO outputFilter = null;
			string BindingIndex = null;
			bool isBindGlobalVar = false;
			bool isShellModule = false;
			if (!GetOutputInfo(sevModule, text, ref outputFilter, ref BindingIndex, ref isBindGlobalVar, isShellModule))
			{
				if (buttonSelecter != null)
				{
					buttonSelecter.CurValueA = buttonSelecter.OldCurValue;
				}
				return;
			}
			if (outputFilter != null)
			{
				if (outputFilter != SevSolution.ExternIO && outputFilter.Root == null)
				{
					outputFilter.Root = sevModule;
				}
				if (string.IsNullOrEmpty(outputFilter.TypeName))
				{
					outputFilter.TypeName = iO.TypeName;
				}
				if (outputFilter is SevConstantIO sevConstantIO && !CheckValue(sevConstantIO.Name, iO.TypeName))
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("订阅失败"), MessageIcons.Warning);
					return;
				}
			}
			if (iO != null)
			{
				IEnumerable enumerable = null;
				enumerable = ((!(outputFilter is SevConstantIO sevConstantIO2)) ? iO.Value : sevConstantIO2.Value);
				iO.RelateIO = outputFilter;
				iO.RelateIndex = GetBindIndex(sevModule, BindingIndex);
				iO.Value = enumerable;
			}
		}
		Object obj = ((SevSolution.Instance[((ISevFullPath)sevModule).FullPath + ".[Display]"] is ParamRoot paramRoot) ? (from a in paramRoot.GetDisplayList().OfType<Object>()
			where a.Name == "Show Text"
			select a).FirstOrDefault() : null);
		if (obj?.Features.Where((FeatureBase a) => a.Name == parentItem.Name).FirstOrDefault() is Feature feature)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				feature.SetMapping(text2);
			}
			else
			{
				feature.SetMapping("NULL");
			}
		}
		obj?.InitSevIOs();
	}
}
