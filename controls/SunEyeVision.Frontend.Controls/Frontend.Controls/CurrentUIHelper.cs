using System.Windows;

namespace SunEyeVision.Frontend.Controls;

public class CurrentUIHelper : DependencyObject
{
	private static readonly CurrentUIHelper instance;

	public static CurrentUIHelper Instance => instance;

	static CurrentUIHelper()
	{
		instance = new CurrentUIHelper();
	}

	private CurrentUIHelper()
	{
	}
}
