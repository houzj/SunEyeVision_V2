using System;
using System.ComponentModel;
using System.Globalization;
using SunEyeVision.Localization;

namespace SunEyeVision.FrontendUI.Design.Utility;

internal class ExpandableCollectionConverter<T> : ExpandableObjectConverter where T : INotifyPropertyChanged, INotifyPropertyChanging
{
	private static string countstr;

	static ExpandableCollectionConverter()
	{
		countstr = AppLocalizationService.GetLang("Lang_FrontCount");
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
	{
		if (destType != typeof(string) || !(value is ExpandableCollection<T>))
		{
			return base.ConvertTo(context, culture, value, destType);
		}
		ExpandableCollection<T> expandableCollection = (ExpandableCollection<T>)value;
		return $"{countstr}{expandableCollection.Count}";
	}
}
