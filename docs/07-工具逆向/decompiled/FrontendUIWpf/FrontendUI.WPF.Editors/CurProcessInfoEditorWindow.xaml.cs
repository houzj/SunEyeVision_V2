using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using System.Windows.Markup;
using VM.Controls;
using VM.Core;

namespace FrontendUI.WPF.Editors;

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
		List<string> list = (from s in VmSolution.Instance.Modules.OfType<VmProcedure>()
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
