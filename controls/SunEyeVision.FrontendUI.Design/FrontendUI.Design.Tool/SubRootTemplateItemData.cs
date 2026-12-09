using System;
using System.Windows;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class SubRootTemplateItemData
{
	public int index;

	public Func<int, string> GetNameFunc;

	public string Name => GetNameFunc?.Invoke(index);

	public DataTemplate Template { get; set; }

	public string TemplateKeyName { get; set; }
}
