using System.Collections.ObjectModel;
using SunEyeVision.SourceParameter.ParamTab;
using SunEyeVision.SourceParameter.Variable;
using SunEyeVision.SourceContracts;
using SunEyeVision.SourceCommon.Interface;

namespace SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTab;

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
