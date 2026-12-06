// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/SetInternalObjectToParentObjectOperation.cs:1-308
//   把「源显示对象」按「目标显示对象」的特征重建成新显示对象：为每个映射特征在模块输出里造对应 IO
//   （隐藏、关联原 IO），复制颜色/线型/填充，再刷新组或流程的 IO 参数。
//   该操作既被模块 XML 的 Setter 引用，也被组显示参数页（多选添加显示对象）直接调用。
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Xml;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.XmlParser;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.DataForUI;

namespace SunEyeVision.XmlParser.ParamTab;

public class SetInternalObjectToParentObjectOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	private const string DefaultStartName = "out";

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public SetInternalObjectToParentObjectOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null || !(Params[0] is NameValueItem nameValueItem))
		{
			return;
		}
		string text = Params[1] as string;
		if (nameValueItem == null)
		{
			return;
		}
		BaseNode baseNode = nameValueItem.GetTopBaseNode() as BaseNode;
		if (!((baseNode as IOwner)?.Owner is SevModule { Parent: SevModule } sevModule) || ExtraParams.Length == 0)
		{
			return;
		}
		string text2 = ExtraParams[0];
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		Object obj = sevModule.GetObject(text2);
		if (text == null)
		{
			SevModuleBaseDecorator.ClearModuleInfoFromObject(obj);
			return;
		}
		int num = Enumerable.Count(sevModule.Outputs.GetAllLeafIO());
		int count = obj.FeaturesB.Count;
		if (num + count > 1024)
		{
			if (nameValueItem is ButtonSelecter buttonSelecter)
			{
				buttonSelecter.CurValueA = null;
			}
			SevMessageBox.Show(AppLocalizationService.GetLang("Io数量超出最大限制！"));
			LogHelper.Error(AppLocalizationService.GetLang("Io数量超出最大限制！") + " Existed output io count: " + num + ", add new io count: " + count);
			return;
		}
		string[] subString = text.Split('.');
		if (subString.Count() != 2)
		{
			return;
		}
		string sub = subString[0] + ".[Display]";
		ParamRoot paramRoot = sevModule[sub] as ParamRoot;
		IEnumerable<Object> enumerable = paramRoot.GetDisplayList().OfType<Object>();
		if (enumerable != null && enumerable.Count() > 0)
		{
			Object targetObj = enumerable.Single((Object p) => AppLocalizationService.GetLang(p.NameA) == subString[1]);
			SetRalationObject(obj, targetObj);
			obj?.UpdateValue(new PropertyEventArgs
			{
				PropertyName = nameValueItem.NameA
			});
		}
	}

	public static void SetRalationObject(Object sourceObject, Object targetObj)
	{
		SevModule node = sourceObject.Owner as SevModule;
		List<SevIO> list = new List<SevIO>();
		if (sourceObject.TypeA == "image" || sourceObject.TypeA == "pixelinfoimage")
		{
			List<SevIO> allTopMappingIO = targetObj.GetAllTopMappingIO();
			foreach (SevIO item in allTopMappingIO.Where((SevIO p) => p.TypeName == "IMAGE" || p.TypeName == "PIXELIMAGE"))
			{
				list.Add(CreatOutputIOByOldIO(node, item));
			}
		}
		else if (sourceObject.TypeA == "PointCloud3DImage")
		{
			List<SevIO> allTopMappingIO2 = targetObj.GetAllTopMappingIO();
			list.Add(CreatOutputIOByOldIO(node, allTopMappingIO2[0]));
		}
		switch (sourceObject.TypeA)
		{
		case "image":
		case "PointCloud3DImage":
			SetImageObjectMapByIO(sourceObject, list.Single((SevIO p) => p.TypeName == "IMAGE"));
			break;
		case "pixelinfoimage":
			SetImageObjectMapByIO(sourceObject, list.Single((SevIO p) => p.TypeName == "PIXELIMAGE"));
			break;
		default:
		{
			Object obj = DisplayRoot.GetInstance().Items.OfType<Object>().Single((Object p) => p.Type == sourceObject.TypeA);
			obj.FeaturesB.ToList().ForEach((FeatureBase p) =>
			{
				SetNewFeatureToObject(p.Name, node, sourceObject, targetObj);
			});
			sourceObject.okcolorA = targetObj.okcolorA;
			sourceObject.ngcolorA = targetObj.ngcolorA;
			sourceObject.opacityA = targetObj.opacityA;
			sourceObject.IsFillA = targetObj.IsFillA;
			sourceObject.StrokeThicknessA = targetObj.StrokeThicknessA;
			break;
		}
		}
		sourceObject.InitSevIOs();
		if (sourceObject.Owner is ISevGroup ioParams)
		{
			SevModuleBaseDecorator.SetIoParams(ioParams);
		}
		if (sourceObject.Owner is ISevProcedure ioParams2)
		{
			SevModuleBaseDecorator.SetIoParams(ioParams2);
		}
		(sourceObject as DynamicObject).SaveExternInfo("OriSelectedObj", AppLocalizationService.GetLangSet(targetObj.FullName, '.'));
	}

	private static void SetNewFeatureToObject(string featrueName, SevModule node, Object sourceObject, Object targetObj)
	{
		if ((featrueName == "IsThroughLine" && !targetObj.FeaturesB.Any((FeatureBase a) => a.Name == "IsThroughLine")) || !(targetObj.FeaturesB.Single((FeatureBase p) => p.Name == featrueName) is Feature feature))
		{
			return;
		}
		FeatureBase featureBase = sourceObject.FeaturesB.Single((FeatureBase p) => p.Name == featrueName);
		string value = (featureBase as Feature).Value;
		string mapping = (featureBase as Feature).Mapping;
		(featureBase as Feature).ValueA = feature.Value;
		if (feature.MappingArray.Count() > 0)
		{
			List<SevIO> list = new List<SevIO>();
			string[] mappingArray = feature.MappingArray;
			foreach (string mapValue in mappingArray)
			{
				SevIO mapIO = feature.GetMapIO(mapValue);
				if (mapIO != null)
				{
					IEnumerable<SevModule> subscribleModules = node.GetSubscribleModules(isOutput: true);
					if (!subscribleModules.Contains(mapIO.Root))
					{
						(featureBase as Feature).ValueA = value;
						featureBase.MappingA = mapping;
						return;
					}
					list.Add(CreatOutputIOByOldIO(node, mapIO));
				}
				else
				{
					list.Add(null);
				}
			}
			featureBase.MappingA = string.Join(",", list.Select((SevIO p) => p?.Name ?? ""));
		}
		else
		{
			featureBase.MappingA = feature.MappingA;
		}
	}

	public static SevIO CreatOutputIOByOldIO(SevModule node, SevIO oldIO)
	{
		SevIO sevIO = null;
		sevIO = ((!oldIO.IsLeafNode) ? AddCombinationIO(node, oldIO.TypeName, node, node.Outputs, null, IsNeedIncludeModuleName: false, visible: false, isReturnRelateValue: false) : AddLeafIO(node, oldIO.TypeName, node, node.Outputs, null, IsNeedIncludeModuleName: false, oldIO.Name, visible: false, isReturnRelateValue: false));
		int num = Enumerable.Count(node.Outputs.GetAllLeafIO());
		if (num > 1024)
		{
			LogHelper.Error(AppLocalizationService.GetLang("Io数量超出最大限制！") + " Io name: " + sevIO.FullName);
			sevIO.RemoveSelf();
			return null;
		}
		sevIO.GetAllIO().ForEach((SevIO p) =>
		{
			p.Visible = false;
		});
		sevIO.RelateIO = oldIO;
		sevIO.IsReturnRelateValue = false;
		return sevIO;
	}

	public static void SetImageObjectMapByIO(Object displayObj, SevIO io)
	{
		List<SevIO> allLeafIO = io.GetAllLeafIO();
		displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Image").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("Image") && p.TypeName == "image").Name;
		displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Width").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("ImageWidth")).Name;
		displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Height").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("ImageHeight")).Name;
		displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "PixelFormat").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("ImagePixelFormat")).Name;
		if (io.TypeName == "PIXELIMAGE")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "PixelInfo").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("ClassName")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "PixelInfoValue").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("GrayValue")).Name;
		}
	}

	public static SevIO AddCombinationIO(SevModule Owner, string typeName, object parent, IList parentList, SevIO relateIO = null, bool IsNeedIncludeModuleName = false, bool visible = true, bool isReturnRelateValue = true)
	{
		CombinRoot instance = CombinRoot.GetInstance();
		Combination obj = instance.Items.OfType<Combination>().FirstOrDefault((Combination p) => p.Style == typeName);
		return AddIOFromCombination(Owner, obj, parent, parentList, relateIO, IsNeedIncludeModuleName, visible, isReturnRelateValue);
	}

	private static SevIO AddIOFromCombination(SevModule Owner, object obj, object parent, IList parentList, SevIO relateIO = null, bool IsNeedIncludeModuleName = false, bool visible = true, bool isReturnRelateValue = true)
	{
		if (obj is Combination combination)
		{
			string name = ((relateIO == null) ? combination.Name : ((IsNeedIncludeModuleName ? (relateIO.Root.Name + "_") : "") + AppLocalizationService.GetLang(combination.Name)));
			FixName(ref name);
			DynamicSevIO dynamicSevIO = new DynamicSevIO
			{
				Name = GetUniqueName(Owner, name),
				Root = Owner,
				Parent = parent,
				TypeName = combination.Style,
				Visible = visible,
				IsReturnRelateValue = isReturnRelateValue
			};
			parentList.Add(dynamicSevIO);
			foreach (object filter2 in combination.Filters)
			{
				AddIOFromCombination(Owner, filter2, dynamicSevIO, dynamicSevIO.Childs);
			}
			return dynamicSevIO;
		}
		if (obj is Filter filter)
		{
			AddLeafIO(Owner, filter.ValueTypeA, parent, parentList, relateIO, IsNeedIncludeModuleName, filter.NameA, visible: false, isReturnRelateValue: false);
		}
		return null;
	}

	private static SevIO AddLeafIO(SevModule Owner, string typeName, object parent, IList parentList, SevIO relateIO = null, bool IsNeedIncludeModuleName = false, string suggestName = null, bool visible = true, bool isReturnRelateValue = true)
	{
		string name = ((relateIO == null) ? (suggestName + "out") : ((IsNeedIncludeModuleName ? (relateIO.Root.Name + "_") : "") + AppLocalizationService.GetLang(relateIO.Name)));
		FixName(ref name);
		DynamicSevIO dynamicSevIO = new DynamicSevIO
		{
			Name = GetUniqueName(Owner, name),
			Root = Owner,
			Parent = parent,
			TypeName = typeName,
			Visible = visible,
			IsReturnRelateValue = isReturnRelateValue
		};
		parentList.Add(dynamicSevIO);
		return dynamicSevIO;
	}

	private static string GetUniqueName(SevModule Owner, string startName)
	{
		IEnumerable<string> source = from p in Owner.Inputs.GetAllIO().Concat(Owner.Outputs.GetAllIO())
			select p.Name;
		string text = startName;
		if (!source.Contains("%" + text + "%"))
		{
			return text;
		}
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

	private static void FixName(ref string name)
	{
		if (name.Length > 32)
		{
			name = name.Substring(0, 32);
		}
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
