using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Data;
using VMBaseControls.Base.ImageView.ROI;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView;

public class ROITempConverter : IValueConverter
{
	private static List<Tuple<Type, Type>> _ControlTypeAndInterfaceDic;

	private static List<Tuple<Type, Type>> ControlTypeAndInterfaceDic
	{
		get
		{
			if (_ControlTypeAndInterfaceDic == null)
			{
				_ControlTypeAndInterfaceDic = (from p in typeof(ROIItem).Assembly.GetTypes()
					select new Tuple<Type, Type>(p, p.GetCustomAttribute<ROIDisplayForInterfaceTypeAttribute>()?.InterfaceType) into p
					where p.Item2 != null
					select p).ToList();
			}
			return _ControlTypeAndInterfaceDic;
		}
	}

	public static Type GetControlTypeByInterfaceType(Type dataType)
	{
		Type interfaceType = null;
		IEnumerable<Type> enumerable = from p in dataType.GetInterfaces()
			where typeof(IROI).IsAssignableFrom(p) && p != typeof(IROI)
			select p;
		int num = enumerable.Count();
		if (num == 1)
		{
			interfaceType = enumerable.First();
		}
		else if (num > 1)
		{
			foreach (Type item in enumerable)
			{
				if ((from p in item.GetInterfaces()
					where typeof(IROI).IsAssignableFrom(p)
					select p).Count() == num)
				{
					interfaceType = item;
					break;
				}
			}
		}
		if (interfaceType != null)
		{
			Type type = ControlTypeAndInterfaceDic.FirstOrDefault((Tuple<Type, Type> p) => p.Item2.Equals(interfaceType))?.Item1;
			if (type != null)
			{
				return type;
			}
			throw new ArgumentNullException("Can't Find Display ROI Control Type");
		}
		Type type2 = ControlTypeAndInterfaceDic.FirstOrDefault((Tuple<Type, Type> p) => p.Item2.Equals(dataType))?.Item1;
		if (type2 != null)
		{
			return type2;
		}
		throw new ArgumentNullException("Can't Find Display ROI Control Type");
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && !(value.ToString() == "{DisconnectedItem}"))
		{
			ROIControlBase obj = Activator.CreateInstance(GetControlTypeByInterfaceType(value.GetType())) as ROIControlBase;
			obj.DataContext = value;
			return obj;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
