using System.Windows;
using System.Windows.Threading;

namespace SunEyeVision.SourceCommon.GateWay.CommonLib;

public class CurrentUIHelper : DependencyObject
{
	private static readonly CurrentUIHelper instance;

	public static CurrentUIHelper Instance => instance;

	public Dispatcher GetDispatcher
	{
		get
		{
			if (Application.Current == null)
			{
				return instance.Dispatcher;
			}
			return Application.Current.Dispatcher;
		}
	}

	static CurrentUIHelper()
	{
		instance = new CurrentUIHelper();
	}

	private CurrentUIHelper()
	{
	}
}
