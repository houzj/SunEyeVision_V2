using System.Windows;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.SourceCommon.DirectoryBrowser;

public partial class NameEditWindow : BaseWindow, IComponentConnector
{
	public string FileName { get; set; }

	public NameEditWindow(string oldName)
	{
		InitializeComponent();
		if (string.IsNullOrWhiteSpace(oldName))
		{
			tbFileName.Text = "新建文件夹";
		}
		else
		{
			tbFileName.Text = oldName;
		}
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		FileName = tbFileName.Text;
		Close();
	}
}
