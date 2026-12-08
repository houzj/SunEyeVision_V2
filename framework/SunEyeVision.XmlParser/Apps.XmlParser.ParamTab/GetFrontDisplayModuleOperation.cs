using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;
using SunEyeVision.Xml;
using SunEyeVision.XmlParser;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 订阅模块下拉：列出可订阅的上游模块（原厂 GetFrontDisplayModuleOperation.cs:11-87）。
///
/// 过滤规则与原厂一致：排除过程集、图像源、输出图像自身、缓存、采集模块与父节点；
/// 已订阅且动态输入都已接满的模块不再重复列出。
/// 显示的文本为 "%ID 名称%"，HolderTarget 是模块本身，点选后由 ButtonSelecter_DisplayObject 取值。
/// </summary>
public class GetFrontDisplayModuleOperation : IOperation
{
	public string TargetName = string.Empty;

	private bool _working;

	public bool Working => _working;

	public Setter Executor { get; set; }

	public GetFrontDisplayModuleOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		if (parentNode == null || !(parentNode.GetTopBaseNode() is BaseNode baseNode) || ((IOwner)baseNode).Owner == null)
		{
			return;
		}
		SevModule owner = ((IOwner)baseNode).Owner as SevModule;
		if (owner == null)
		{
			return;
		}

		List<uint> subscribed = SaveImageDisplayHelper.GetRelateModuleId(owner);
		List<Holder> holders = new List<Holder>();
		foreach (SevModule module in owner.GetFrontParamItems())
		{
			if (module is SevProcedure
				|| module.StrModuleName == "ImageSourceModule"
				|| module.StrModuleName == "SaveImage"
				|| module.StrModuleName == "ImageBufferModule"
				|| module.StrModuleName == "ImageAcquisitionModule"
				|| Equals(module, owner.Parent))
			{
				continue;
			}

			if (subscribed.Contains(module.ID))
			{
				List<SevIO> inputs = owner.Inputs.GetAllIO()
					.Where(p => p.Name.StartsWith("%" + module.ID + "_"))
					.ToList();
				if (inputs.All(p => p.RelateIO != null))
				{
					continue;
				}
			}

			holders.Add(new Holder
			{
				DisplayNameA = "%" + module.GetIdName() + "%",
				HolderTarget = module
			});
		}

		parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", holders);
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
