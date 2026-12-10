using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Media;
using SunEyeVision.Localization;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class ImageSourceEditor : CustomEditorBase
{
	private FileDialog _fileDialog;

	public override bool IsOnlyShowBtn => false;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public ImageSourceEditor()
	{
		BtnClickEvent += ImageSourceEditor_BtnClickEvent;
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

	protected static string CreateFilterEntry(ImageSourceEditor e)
	{
		return e.GetFileDialogDescription() + "(" + CreateExtensionsString(e.GetExtensions(), ",") + ")|" + CreateExtensionsString(e.GetExtensions(), ";");
	}

	protected virtual string GetFileDialogDescription()
	{
		return AppLocalizationService.GetLang("图像文件");
	}

	protected virtual string[] GetExtensions()
	{
		return new string[5] { "bmp", "jpg", "jpeg", "png", "gif" };
	}

	private void ImageSourceEditor_BtnClickEvent(object sender, RoutedEventArgs e)
	{
		try
		{
			if (_fileDialog == null)
			{
				_fileDialog = new OpenFileDialog();
				string filter = CreateFilterEntry(this);
				_fileDialog.Filter = filter;
			}
			if (_fileDialog.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(_fileDialog.FileName) && _fileDialog.FileName.Length <= 260)
			{
				string newValue = "";
				using (FileStream fileStream = new FileStream(_fileDialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					byte[] array = new byte[fileStream.Length];
					fileStream.Read(array, 0, array.Length);
					newValue = array.Bytes2Base64();
				}
				UpdateNewValue(newValue);
			}
		}
		finally
		{
		}
	}

	public override FrameworkElement CreateShowValueControl(PropertyItem propertyItem)
	{
		PicBox picBox = new PicBox
		{
			Height = 24.0,
			Width = 24.0,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center,
			BorderBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 73, 73, 77))
		};
		picBox.SetBinding(PicBox.ImageDataProperty, new System.Windows.Data.Binding(propertyItem.PropertyName)
		{
			Source = propertyItem.DataSourceObj,
			Mode = BindingMode.OneWay
		});
		return picBox;
	}
}
