using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Controls;
using SunEyeVision.Core;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public partial class CurProcessInfoEditorWindow : BaseWindow, IComponentConnector
{
	public string SelectedItem { get; set; }

	public CurProcessInfoEditorWindow()
	{
		InitializeComponent();
		listView.ItemsSource = GetAllProcessInfo();
	}

	private List<string> GetAllProcessInfo()
	{
		List<string> list = (from s in SevSolution.Instance.Modules.OfType<SevProcedure>()
			select s.Name).ToList();
		list.Add("AllProcess");
		return list;
	}

	private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		SelectedItem = listView.SelectedItem.ToString();
		DialogResult = true;
		Close();
	}
}
