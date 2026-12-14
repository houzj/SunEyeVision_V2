// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GetInsideAndSelfInputFilterTreeOperation.cs（115 行）
//   原厂 ShapePropertyConfig.xml:177,206 声明本 Operation（PositionX/Y 下拉，DropOpenSetter）。
//   本文件为原厂实现逐行照搬，仅机械改名：Apps.*→SunEyeVision.*、Hik.Xml→SunEyeVision.Xml、
//   VM.Core→SunEyeVision.Core、VmModule→SevModule、VmIO→SevIO、VmIOCollection→SevIOCollection、VmModule.fTimeStamp→SevModule.fTimeStamp。
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Xml;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetInsideAndSelfInputFilterTreeOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetInsideAndSelfInputFilterTreeOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null || ExtraParams.Length < 1)
		{
			return;
		}
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		if (parentNode == null || !(parentNode.GetTopBaseNode() is BaseNode baseNode) || (baseNode as IOwner).Owner == null)
		{
			return;
		}
		SevModule node = (baseNode as IOwner).Owner as SevModule;
		List<Holder> list = node.GetFrontFilterTree((SevModule p) => true, "Output", ExtraParams, IsIncludeSelf: true, IsIncludeInside: true, IsNeedNull: false, IsGlobalVar: false) as List<Holder>;
		Holder holder = list?.Find((Holder p) => p.HolderTarget == node);
		int num = -1;
		if (holder != null)
		{
			num = list.IndexOf(holder);
			list.Remove(holder);
		}
		holder = GetInputTreeNode(node, ExtraParams);
		if (holder != null)
		{
			if (num >= 0)
			{
				list.Insert(num, holder);
			}
			else
			{
				list.Add(holder);
			}
		}
		try
		{
			parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", list);
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message);
		}
	}

	private Holder GetInputTreeNode(SevModule vmModule, string[] ValueType, string SearchFilter = "")
	{
		if (vmModule.Inputs.Count > 0)
		{
			SevIOCollection inputs = vmModule.Inputs;
			List<SevIO> list = (from p in inputs.GetAllLeafIO()
				where ValueType.Contains(p.TypeName) && p.CanSubscribeA && p.Visible && !SevModule.fTimeStamp.Contains(p.Name)
				select p).ToList();
			List<Holder> forShownList = new List<Holder>();
			if (list != null && list.Count > 0)
			{
				Holder holder = new Holder
				{
					DisplayNameA = AppLocalizationService.UnDoTranslate(vmModule.ID + " " + vmModule.Name),
					HolderTarget = vmModule
				};
				Stack stack = new Stack();
				foreach (SevIO item in list)
				{
					Holder holder2 = holder;
					item.BuildFilterTreePath(forShownList, stack);
					while (stack.Count > 0)
					{
						Holder holder3 = stack.Pop() as Holder;
						if (!holder2.EnumEntrysA.Contains(holder3))
						{
							holder3.ParentTree = holder2;
							holder2.EnumEntrysA.Add(holder3);
						}
						holder2 = holder3;
					}
					holder2.EnumEntrysA.Add(item);
				}
				return holder;
			}
		}
		return null;
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
