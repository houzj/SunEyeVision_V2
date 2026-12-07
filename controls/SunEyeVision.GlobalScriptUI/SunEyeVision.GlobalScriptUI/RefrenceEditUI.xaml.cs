using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using SunEyeVision.Controls;

namespace SunEyeVision.GlobalScriptUI;

public partial class RefrenceEditUI : BaseWindow, IComponentConnector, IStyleConnector
{
	private ObservableCollection<ShellRefrences> refrencesList = new ObservableCollection<ShellRefrences>();

	private ScriptType scriptType;

	private const string VmPlatformDLLName = "SunEyeVision.PlatformSDKCS.dll";

	private string[] productRefrenceList = new string[4] { "SunEyeVision.Core.dll", "SunEyeVision.Controls.BaseInterface.dll", "SunEyeVision.Controls.Interface.dll", "SunEyeVision.Controls.RenderInterface.dll" };

	public ObservableCollection<ShellRefrences> RefrencesList
	{
		get
		{
			return refrencesList;
		}
		set
		{
			refrencesList = value;
			OnPropertyChanged("RefrencesList");
		}
	}

	public RefrenceEditUI()
	{
		InitializeComponent();
	}

	public RefrenceEditUI(List<ShellRefrences> shellRefrences, ScriptType type)
	{
		InitializeComponent();
		RefrencesList = new ObservableCollection<ShellRefrences>(shellRefrences);
		scriptType = type;
		WriteVmDllList();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void BtnAdd_Click(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		try
		{
			openFileDialog.InitialDirectory = RefrencesAssemblyManager.SyetemPath;
			openFileDialog.RestoreDirectory = false;
			openFileDialog.Multiselect = true;
			openFileDialog.Filter = "(*.dll)|*.dll";
			if (openFileDialog.ShowDialog() != System.Windows.Forms.DialogResult.OK || openFileDialog.FileNames == null || openFileDialog.FileNames.Length == 0)
			{
				return;
			}
			for (int i = 0; i < openFileDialog.FileNames.Length; i++)
			{
				string fileName = Path.GetFileName(openFileDialog.FileNames[i]);
				if (!CheckRefrence(openFileDialog.FileNames[i]))
				{
					SevMessageBox.Show(LanguageHelper.GetLang("Lang_AssemblyFailed"), MessageButtons.Normal);
				}
			}
		}
		finally
		{
			openFileDialog?.Dispose();
		}
	}

	private void CopyDLLFile(string refrencePath)
	{
		try
		{
			if (string.IsNullOrEmpty(refrencePath))
			{
				return;
			}
			string directoryName = Path.GetDirectoryName(refrencePath);
			string fileName = Path.GetFileName(refrencePath);
			bool flag = scriptType == ScriptType.GlobalScript;
			string text = (flag ? RefrencesAssemblyManager.GlobalScriptCustomPath : RefrencesAssemblyManager.ShellScriptCusotmPath);
			string text2 = (flag ? RefrencesAssemblyManager.GlobalScriptPath : RefrencesAssemblyManager.ShellScriptPath);
			if (directoryName != RefrencesAssemblyManager.SyetemPath && directoryName != text2)
			{
				string text3 = text + "\\" + fileName;
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
				File.Copy(refrencePath, text3);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("copy assembly is error," + ex.ToString());
		}
	}

	private void WriteVmDllList()
	{
		string path = RefrencesAssemblyManager.PlatformInstallPath + "\\Vdll.txt";
		if (!File.Exists(path))
		{
			return;
		}
		List<string> list = new List<string>();
		using (StreamReader streamReader = new StreamReader(path))
		{
			string text = "";
			text = streamReader.ReadLine();
			while (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
				text = streamReader.ReadLine();
			}
		}
		productRefrenceList = list.ToArray();
	}

	private bool CheckRefrence(string refrencePath)
	{
		try
		{
			if (string.IsNullOrEmpty(refrencePath))
			{
				return false;
			}
			if (!IsCsharp(refrencePath))
			{
				return false;
			}
			ShellRefrences shellRefrences = null;
			string directoryName = Path.GetDirectoryName(refrencePath);
			string refrenceName = Path.GetFileName(refrencePath);
			bool flag = scriptType == ScriptType.GlobalScript;
			string text = (flag ? RefrencesAssemblyManager.GlobalScriptCustomPath : RefrencesAssemblyManager.ShellScriptCusotmPath);
			string text2 = (flag ? RefrencesAssemblyManager.GlobalScriptPath : RefrencesAssemblyManager.ShellScriptPath);
			if (directoryName == RefrencesAssemblyManager.SyetemPath)
			{
				shellRefrences = new ShellRefrences
				{
					Name = refrenceName,
					refrencesType = RefrencesType.System
				};
			}
			else if (directoryName == text2)
			{
				shellRefrences = new ShellRefrences
				{
					Name = refrenceName,
					refrencesType = (flag ? RefrencesType.GlobalScript : RefrencesType.ShellScript)
				};
			}
			else if (directoryName == text)
			{
				shellRefrences = new ShellRefrences
				{
					Name = refrenceName,
					refrencesType = (flag ? RefrencesType.GlobalScriptCustom : RefrencesType.ShellScriptCustom)
				};
			}
			else if (productRefrenceList.FirstOrDefault((string x) => x == refrenceName) != null)
			{
				shellRefrences = new ShellRefrences
				{
					Name = refrenceName,
					refrencesType = RefrencesType.Core
				};
			}
			else if (refrenceName == "SunEyeVision.PlatformSDKCS.dll")
			{
				shellRefrences = new ShellRefrences
				{
					Name = refrenceName,
					refrencesType = RefrencesType.Platform
				};
			}
			else
			{
				string text3 = text + "\\" + refrenceName;
				bool flag2 = true;
				if (File.Exists(text3))
				{
					try
					{
						File.SetAttributes(text3, FileAttributes.Normal);
						File.Delete(text3);
					}
					catch (Exception ex)
					{
						LogHelper.objLog.Error("Delete file error: " + ex.ToString());
						LogHelper.objLog.Error("File path: " + text3);
						flag2 = false;
					}
				}
				if (flag2)
				{
					File.Copy(refrencePath, text3);
				}
				shellRefrences = new ShellRefrences
				{
					Name = refrenceName,
					refrencesType = (flag ? RefrencesType.GlobalScriptCustom : RefrencesType.ShellScriptCustom)
				};
			}
			if (shellRefrences != null)
			{
				ShellRefrences shellRefrences2 = RefrencesList.FirstOrDefault((ShellRefrences x) => x.Name == refrenceName);
				if (shellRefrences2 == null)
				{
					RefrencesList.Add(shellRefrences);
				}
				return true;
			}
		}
		catch (Exception ex2)
		{
			LogHelper.objLog.Error("copy assembly is error," + ex2.ToString());
		}
		return false;
	}

	private bool IsCsharp(string fullname)
	{
		try
		{
			AssemblyName assemblyName = AssemblyName.GetAssemblyName(fullname);
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("load assembly is error," + ex.ToString());
			return false;
		}
	}

	private void BtnDelete_Click(object sender, RoutedEventArgs e)
	{
		ShellRefrences refrences = (sender as System.Windows.Controls.Button).DataContext as ShellRefrences;
		if (refrences != null)
		{
			ShellRefrences shellRefrences = RefrencesList.FirstOrDefault((ShellRefrences x) => x.Name == refrences.Name);
			if (shellRefrences != null)
			{
				RefrencesList.Remove(shellRefrences);
			}
		}
	}
}
