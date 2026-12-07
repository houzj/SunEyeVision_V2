using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using SunEyeVision.FrontendUI.WPF.Helper;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.WPF.Editors;

[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
public class ImageSourceEditor : UITypeEditor
{
	private FileDialog _fileDialog;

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

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		if (provider != null && (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService)) != null)
		{
			if (_fileDialog == null)
			{
				_fileDialog = new OpenFileDialog();
				string filter = CreateFilterEntry(this);
				_fileDialog.Filter = filter;
			}
			try
			{
				if (_fileDialog.ShowDialog() == DialogResult.OK)
				{
					if (string.IsNullOrEmpty(_fileDialog.FileName) || _fileDialog.FileName.Length > 260)
					{
						return value;
					}
					using FileStream fileStream = new FileStream(_fileDialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read);
					byte[] array = new byte[fileStream.Length];
					fileStream.Read(array, 0, array.Length);
					value = array.Bytes2Base64();
				}
			}
			finally
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}
		}
		return value;
	}

	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.Modal;
	}

	protected virtual string GetFileDialogDescription()
	{
		return ResourceBinding.FindResoure("图像文件");
	}

	protected virtual string[] GetExtensions()
	{
		return new string[5] { "bmp", "jpg", "jpeg", "png", "gif" };
	}
}
