using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetFrontSingleCombineVmIOTreeOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetFrontSingleCombineVmIOTreeOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		if (parentNode == null || string.IsNullOrEmpty(TargetName))
		{
			return;
		}
		NameValueItem nameValueItem = parentNode.GetParentNode() as NameValueItem;
		SevModule vmModule = nameValueItem.GetSevModule();
		if (vmModule == null)
		{
			return;
		}
		List<SevIO> list = (from p in vmModule.Outputs.GetAllLeafIO()
			where ExtraParams.Contains(p.TypeName) && p.CanSubscribeA && p.Visible && !SevModule.fTimeStamp.Contains(p.Name)
			select p).ToList();
		SevModule vmModule2 = vmModule;
		Holder holder = new Holder
		{
			DisplayNameA = AppLocalizationService.UnDoTranslate(vmModule2.ID + " " + vmModule2.Name),
			HolderTarget = vmModule2
		};
		if (list != null && list.Count > 0)
		{
			List<Holder> forShownList = new List<Holder>();
			Stack stack = new Stack();
			SevIO vmIO = list.FirstOrDefault((SevIO c) => c.Name == "ModuStatus");
			if (vmIO != null)
			{
				list.Remove(vmIO);
			}
			SevIO vmIO2 = list.FirstOrDefault((SevIO c) => c.Name == "ModuRunTime");
			if (vmIO2 != null)
			{
				list.Remove(vmIO2);
			}
			SevIO vmIO3 = list.FirstOrDefault((SevIO c) => c.Name == "DataNum");
			if (vmIO3 != null)
			{
				list.Remove(vmIO3);
			}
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
		}
		List<Holder> list2 = new List<Holder>();
		list2.Add(holder);
		try
		{
			parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", list2);
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.ToString());
		}
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
