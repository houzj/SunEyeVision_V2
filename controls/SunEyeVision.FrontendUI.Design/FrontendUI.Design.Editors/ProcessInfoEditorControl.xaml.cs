using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.Core;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class ProcessInfoEditorControl : Control, IComponentConnector, IStyleConnector
{
	private ListView listView;

	public string SelectedItem { get; set; }

	public event EventHandler ListViewMouseDoubleClickEvent;

	public ProcessInfoEditorControl()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		listView = Template.FindName("listView", this) as ListView;
		listView.ItemsSource = GetAllProcessInfo();
	}

	private List<string> GetAllProcessInfo()
	{
		List<string> list = (from s in SevSolution.Instance.Modules.OfType<SevProcedure>()
			select s.Name).ToList();
		list.Add(AppLocalizationService.GetLang("Lang_AllProcess"));
		return list;
	}

	private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		string text = listView.SelectedItem.ToString();
		if (text == AppLocalizationService.GetLang("Lang_AllProcess"))
		{
			SelectedItem = "AllProcess";
		}
		else
		{
			SelectedItem = text;
		}
		ListViewMouseDoubleClickEvent?.Invoke(null, new EventArgs());
	}
}
