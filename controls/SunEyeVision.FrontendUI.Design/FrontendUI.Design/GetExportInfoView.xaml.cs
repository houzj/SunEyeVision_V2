using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using SunEyeVision.FrontendUI.Design.Helper;
using Microsoft.Win32;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design;

public partial class GetExportInfoView : BaseWindow, IComponentConnector
{
	private enum ExportExeType
	{
		Exe = 1,
		SevCodeProject,
		ExeAndSevCodeProject
	}

	private enum ExportProjectType
	{
		Wpf = 1,
		Winform
	}

	private class ExeType
	{
		public int TypeID { get; set; }

		public string TypeName { get; set; }
	}

	internal string solutionName = string.Empty;

	internal string iconPath = string.Empty;

	internal string solutionType = string.Empty;

	internal string solutionPath = string.Empty;

	internal string projectType = string.Empty;

	public static readonly int MaxPathLength = 260;

	private const string fileNameRegEx = "^([a-zA-Z]:)?[^:]+$";

	private Regex re = new Regex("^[0-9a-zA-Z]*$");

	public GetExportInfoView()
	{
		InitializeComponent();
	}

	public GetExportInfoView(string input)
	{
		InitializeComponent();
	}

	private void BtnChooseSoluPath_Click(object sender, RoutedEventArgs e)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			tbSolutionPath.Text = folderBrowserDialog.SelectedPath;
		}
		folderBrowserDialog.Dispose();
	}

	private void BtnChooseIconPath_Click(object sender, RoutedEventArgs e)
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Filter = ResourceBinding.FindResoure("Icon").ToString() + "|*.ico*"
		};
		if (true != openFileDialog.ShowDialog())
		{
			return;
		}
		iconPath = openFileDialog.FileName;
		Image image = null;
		try
		{
			image = Image.FromFile(iconPath);
			if (image.RawFormat.Equals(ImageFormat.Icon))
			{
				if (image != null)
				{
					image.Dispose();
					image = null;
				}
				using BinaryReader binaryReader = new BinaryReader(File.Open(iconPath, FileMode.Open));
				FileInfo fileInfo = new FileInfo(iconPath);
				int num = (int)fileInfo.Length;
				byte[] array = new byte[num];
				array = binaryReader.ReadBytes((int)fileInfo.Length);
				binaryReader.Dispose();
				binaryReader.Close();
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.StreamSource = new MemoryStream(array);
				bitmapImage.EndInit();
				imgIconPath.Source = bitmapImage;
				GC.Collect();
				return;
			}
			SevMessageBox.Show("文件格式错误", MessageIcons.Error, isTranslate: true);
		}
		catch
		{
			SevMessageBox.Show("文件格式错误", MessageIcons.Error, isTranslate: true);
		}
		finally
		{
			if (image != null)
			{
				image.Dispose();
				image = null;
			}
		}
	}

	private void BtnOk_Click(object sender, RoutedEventArgs e)
	{
		solutionName = tbProjectName.Text.Trim();
		if (cmbType != null && cmbType.SelectedValue != null)
		{
			solutionType = cmbType.SelectedValue.ToString();
		}
		solutionPath = tbSolutionPath.Text.Trim();
		if (progectType != null && progectType.SelectedValue != null)
		{
			projectType = progectType.SelectedValue.ToString();
		}
		if (CheckProjectName(solutionName, iconPath, solutionPath, solutionType))
		{
			DialogResult = true;
		}
	}

	private void GetExportInfoView_Loaded(object sender, RoutedEventArgs e)
	{
		iconPath = System.Windows.Forms.Application.StartupPath + "\\Resources\\Server.ico";
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.UriSource = new Uri(System.Windows.Forms.Application.StartupPath + "\\Resources\\Server.ico", UriKind.RelativeOrAbsolute);
		bitmapImage.EndInit();
		imgIconPath.Source = bitmapImage;
		cmbType.Items.Add(new ExeType
		{
			TypeID = 1,
			TypeName = "exe"
		});
		cmbType.Items.Add(new ExeType
		{
			TypeID = 2,
			TypeName = "vmCodeProject"
		});
		cmbType.Items.Add(new ExeType
		{
			TypeID = 3,
			TypeName = "exe+vmCodeProject"
		});
		cmbType.DisplayMemberPath = "TypeName";
		cmbType.SelectedValuePath = "TypeID";
		cmbType.SelectedIndex = 0;
		progectType.Items.Add(new ExeType
		{
			TypeID = 1,
			TypeName = "wpf"
		});
		progectType.Items.Add(new ExeType
		{
			TypeID = 2,
			TypeName = "winform"
		});
		progectType.DisplayMemberPath = "TypeName";
		progectType.SelectedValuePath = "TypeID";
		progectType.SelectedIndex = 0;
	}

	/// <summary>
	/// 工程名会同时作为生成工程的根命名空间与 XAML x:Class 前缀，必须是合法 C# 标识符。
	/// 原厂只校验 ^[0-9a-zA-Z]*$，全数字名（如 11111）能过校验，随后 dotnet build 报
	/// MC6029「名称在默认命名空间中无效」——这里前置拦截。
	/// </summary>
	private static bool IsValidNamespaceName(string name)
	{
		if (string.IsNullOrEmpty(name)) return false;
		if (!char.IsLetter(name[0]) && name[0] != '_') return false;
		foreach (char c in name)
		{
			if (!char.IsLetterOrDigit(c) && c != '_') return false;
		}
		return true;
	}

	private bool CheckProjectName(string name, string iconPath, string location, string type)
	{
		if (name.Length == 0)
		{
			tbErrorTips.Text = ResourceBinding.FindResoure("Lang_Err") + ":" + ResourceBinding.FindResoure("Lang_Name") + " " + ResourceBinding.FindResoure("Lang_PmNameEmpty");
			tbErrorTips.Visibility = Visibility.Visible;
			return false;
		}
		if (name.EndsWith(".", StringComparison.Ordinal))
		{
			tbErrorTips.Text = ResourceBinding.FindResoure("Lang_Err") + ":" + ResourceBinding.FindResoure("Lang_Name") + " " + ResourceBinding.FindResoure("格式错误");
			tbErrorTips.Visibility = Visibility.Visible;
			return false;
		}
		if (!IsValidNamespaceName(name))
		{
			tbErrorTips.Text = ResourceBinding.FindResoure("Lang_Err") + ":" + ResourceBinding.FindResoure("Lang_Name") + " 必须是合法命名空间名（字母或下划线开头，仅含字母、数字、下划线）";
			tbErrorTips.Visibility = Visibility.Visible;
			return false;
		}
		if (!IsValidDirectoryEntryName(name))
		{
			tbErrorTips.Text = ResourceBinding.FindResoure("Lang_Err") + ":" + ResourceBinding.FindResoure("Lang_Name") + " " + ResourceBinding.FindResoure("格式错误");
			tbErrorTips.Visibility = Visibility.Visible;
			return false;
		}
		if (string.IsNullOrWhiteSpace(iconPath))
		{
			tbErrorTips.Text = ResourceBinding.FindResoure("Lang_Err") + ":" + ResourceBinding.FindResoure("Icon") + " " + ResourceBinding.FindResoure("不能为空");
			tbErrorTips.Visibility = Visibility.Visible;
			return false;
		}
		if (!IsValidPath(location) || !Path.IsPathRooted(location))
		{
			tbErrorTips.Text = ResourceBinding.FindResoure("Lang_Err") + ":" + ResourceBinding.FindResoure("StoragePath") + " " + ResourceBinding.FindResoure("格式错误");
			tbErrorTips.Visibility = Visibility.Visible;
			return false;
		}
		string path = Path.Combine(location, name, "Public_Release", name + ".exe");
		string path2 = Path.Combine(location, name, name + ".sln");
		if (type.Equals("1"))
		{
			if (File.Exists(path) && SevMessageBox.Show("Lang_Notice", "Lang_PathExists", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true) == SunEyeVision.Controls.DialogResult.No)
			{
				return false;
			}
		}
		else if (type.Equals("2"))
		{
			if (File.Exists(path2) && SevMessageBox.Show("Lang_Notice", "Lang_PathExists", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true) == SunEyeVision.Controls.DialogResult.No)
			{
				return false;
			}
		}
		else if ((File.Exists(path) || File.Exists(path2)) && SevMessageBox.Show("Lang_Notice", "Lang_PathExists", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true) == SunEyeVision.Controls.DialogResult.No)
		{
			return false;
		}
		return true;
	}

	public static bool IsValidPath(string fileName)
	{
		if (fileName == null || fileName.Length == 0 || fileName.Length >= MaxPathLength)
		{
			return false;
		}
		if (fileName.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
		{
			return false;
		}
		if (fileName.IndexOf('?') >= 0 || fileName.IndexOf('*') >= 0)
		{
			return false;
		}
		if (!Regex.IsMatch(fileName, "^([a-zA-Z]:)?[^:]+$"))
		{
			return false;
		}
		if (fileName[fileName.Length - 1] == ' ')
		{
			return false;
		}
		if (fileName[fileName.Length - 1] == '.')
		{
			return false;
		}
		string text = Path.GetFileNameWithoutExtension(fileName);
		if (text != null)
		{
			text = text.ToUpperInvariant();
		}
		switch (text)
		{
		default:
			if (!(text == "NUL"))
			{
				char c = ((text.Length == 4) ? text[3] : '\0');
				return (!text.StartsWith("COM", StringComparison.Ordinal) && !text.StartsWith("LPT", StringComparison.Ordinal)) || !char.IsDigit(c);
			}
			goto case "CON";
		case "CON":
		case "PRN":
		case "AUX":
			return false;
		}
	}

	public static bool IsValidDirectoryEntryName(string name)
	{
		if (!IsValidPath(name))
		{
			return false;
		}
		if (name.IndexOfAny(new char[3]
		{
			Path.AltDirectorySeparatorChar,
			Path.DirectorySeparatorChar,
			Path.VolumeSeparatorChar
		}) >= 0)
		{
			return false;
		}
		if (name.Trim(' ').Length == 0)
		{
			return false;
		}
		return true;
	}

	private bool IsCorrectDir(string dir)
	{
		try
		{
			string pattern = "^[A-Za-z][:][\\\\][^\f\n\r\t\v]*$";
			Regex regex = new Regex(pattern);
			return regex.IsMatch(dir);
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(ex.Message);
			return false;
		}
	}

	private void TbProjectName_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !re.IsMatch(e.Text);
	}

	private void TbProjectName_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
		}
	}
}
