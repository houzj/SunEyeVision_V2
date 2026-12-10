using System.Collections;
using System.Linq;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Data;

namespace SunEyeVision.FrontendUI.Design.Editors.FrameEditor;

public class ButtonMethodSourceTreeNode : SubTreeNode
{
	private IList EnumEntrys;

	public override IList EnumEntrysA
	{
		get
		{
			if (EnumEntrys == null)
			{
				EnumEntrys = GetEnumEntrysA();
			}
			return EnumEntrys;
		}
		set
		{
			if (EnumEntrys != value)
			{
				EnumEntrys = value;
				OnPropertyChanged("EnumEntrys");
			}
		}
	}

	private IList GetEnumEntrysA()
	{
		if (HolderTarget is ClassReflection classReflection)
		{
			return classReflection.FuncsLstA.Select((FuncInfo p) => new ButtonMethodSourceTreeNode
			{
				DisplayNameA = p.DisplayNameA,
				HolderTarget = new MothodButtonFuncInfo(p),
				ParentNode = this
			}).ToList();
		}
		return null;
	}
}
