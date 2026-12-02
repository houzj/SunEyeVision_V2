using System.Collections.ObjectModel;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlUi.ParamTab;

public class VarItemEnumEntry : EnumEntry, IParent
{
	protected ObservableCollection<VarItem> VarItems = new ObservableCollection<VarItem>();

	public virtual ObservableCollection<VarItem> VarItemsA
	{
		get
		{
			return VarItems;
		}
		set
		{
			if (VarItems != value)
			{
				VarItems = value;
			}
		}
	}

	public object Parent { get; set; }

	public new string FullName
	{
		get
		{
			if (Parent == null)
			{
				return DisplayNameA;
			}
			return (Parent as VarItemEnumEntry).FullName + "." + DisplayNameA;
		}
	}
}
