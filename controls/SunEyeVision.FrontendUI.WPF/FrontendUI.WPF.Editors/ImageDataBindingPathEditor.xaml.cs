using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.FrontendUI.WPF.Helper;
using ICSharpCode.WpfDesign.PropertyGrid;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.WPF.Editors;

[TypeEditor(typeof(ImageDataEditorType))]
public partial class ImageDataBindingPathEditor : System.Windows.Controls.UserControl, IComponentConnector
{
	private FileDialog _fileDialog;

	public ImageDataBindingPathEditor()
	{
		InitializeComponent();
	}

	protected static string CreateExtensionsString(string[] extensions, string sep)
	{
		if (extensions == null || extensions.Length == 0)
		{
			return null;
		}
		string text = null;
		for (int i = 0; i < extensions.Length - 1; i++)
		{
			text = text + "*." + extensions[i] + sep;
		}
		return text + "*." + extensions[extensions.Length - 1];
	}

	protected static string CreateFilterEntry()
	{
		return GetFileDialogDescription() + "(" + CreateExtensionsString(GetExtensions(), ",") + ")|" + CreateExtensionsString(GetExtensions(), ";");
	}

	protected static string GetFileDialogDescription()
	{
		return ResourceBinding.FindResoure("图像文件");
	}

	protected static string[] GetExtensions()
	{
		return new string[4] { "bmp", "jpg", "jpeg", "png" };
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		if (_fileDialog == null)
		{
			_fileDialog = new OpenFileDialog();
			string filter = CreateFilterEntry();
			_fileDialog.Filter = filter;
		}
		try
		{
			if (_fileDialog.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(_fileDialog.FileName) && _fileDialog.FileName.Length <= 260)
			{
				ImageDataEditorType imageDataEditorType = new ImageDataEditorType();
				using (FileStream fileStream = new FileStream(_fileDialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					byte[] array = new byte[fileStream.Length];
					fileStream.Read(array, 0, array.Length);
					imageDataEditorType.Name = array.Bytes2Base64();
				}
				object dataContext = DataContext;
				PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
				val.FirstProperty.SetValue((object)imageDataEditorType.Name);
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
		finally
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}
}
