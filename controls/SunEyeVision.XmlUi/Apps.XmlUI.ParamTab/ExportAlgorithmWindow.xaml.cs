using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlUi.ParamTabControl.ParamTabUI.SubUI.ExportAlgorithm;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlUi.ParamTab;

public partial class ExportAlgorithmWindow : BaseWindow, IComponentConnector
{
	private static string LastDirectoryPath;

	public static readonly DependencyProperty SevModuleTreeNodeListProperty;

	public static readonly DependencyProperty ProcessTreeNodeListProperty;

	private bool IsSolution { get; set; }

	private uint AnModuleId { get; set; } = 0u;

	public ObservableCollection<EaSevModuleTreeNode> ProcessTreeNodeList
	{
		get
		{
			return (ObservableCollection<EaSevModuleTreeNode>)GetValue(ProcessTreeNodeListProperty);
		}
		set
		{
			SetValue(ProcessTreeNodeListProperty, value);
		}
	}

	public ObservableCollection<EaSevModuleTreeNode> SevModuleTreeNodeList
	{
		get
		{
			return (ObservableCollection<EaSevModuleTreeNode>)GetValue(SevModuleTreeNodeListProperty);
		}
		set
		{
			SetValue(SevModuleTreeNodeListProperty, value);
		}
	}

	public ICommand FilePathCommand { get; set; }

	static ExportAlgorithmWindow()
	{
		SevModuleTreeNodeListProperty = DependencyProperty.Register("VmModuleTreeNodeList", typeof(ObservableCollection<EaSevModuleTreeNode>), typeof(ExportAlgorithmWindow), new PropertyMetadata(null));
		ProcessTreeNodeListProperty = DependencyProperty.Register("ProcessTreeNodeList", typeof(ObservableCollection<EaSevModuleTreeNode>), typeof(ExportAlgorithmWindow), new PropertyMetadata(null));
		string text = "..\\MVDAlgorithmSDK\\MVDTools\\ExportMVDCode";
		if (!Directory.Exists(text))
		{
			// 导出算子依赖 MVDAlgorithmSDK 的 ExportMVDCode 工具。本产品不引用原厂算法 SDK，
			// 因此只在自身安装目录下查找，不再按注册表探测原厂/第三方 SDK 安装路径。
			LogHelper.objLog.Error(AppLocalizationService.GetLang("Lang_Export_operator"));
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_Export_operator"), MessageIcons.Warning);
			return;
		}
		string environmentVariable = Environment.GetEnvironmentVariable("PATH");
		string[] array = environmentVariable?.Split(';');
		if (array != null && !array.Contains(text))
		{
			string value = $"{environmentVariable};{text}";
			Environment.SetEnvironmentVariable("PATH", value);
		}
	}

	private void ExecuteFilePathCommand()
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			string lastDirectoryPath = (FileTextBox.Text = folderBrowserDialog.SelectedPath);
			LastDirectoryPath = lastDirectoryPath;
		}
		folderBrowserDialog.Dispose();
	}

	private void LoadData()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		FilePathCommand = (ICommand)new DelegateCommand((Action)ExecuteFilePathCommand);
		DataContext = this;
		LangComboBox.Items.Add("C++");
		LangComboBox.Items.Add("C#");
		LangComboBox.SelectedIndex = 0;
		PlatComboBox.Items.Add("VS2013");
		PlatComboBox.SelectedIndex = 0;
		NameTextBox.Text = "AlgorithmCode";
		if (string.IsNullOrEmpty(LastDirectoryPath))
		{
			FileTextBox.Text = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		}
		else
		{
			FileTextBox.Text = LastDirectoryPath;
		}
	}

	public ExportAlgorithmWindow()
	{
		InitializeComponent();
		Loaded += ExportAlgorithmWindow_Loaded;
	}

	private void ExportAlgorithmWindow_Loaded(object sender, RoutedEventArgs e)
	{
		LoadData();
		SevModuleTreeNodeList = new ObservableCollection<EaSevModuleTreeNode>();
		List<EaSevModuleTreeNode> list = ExportAlgorithmUtil.LoadSevProcessTreeNode(IsSolution, AnModuleId);
		if (!IsSolution)
		{
			processListBox.Visibility = Visibility.Collapsed;
		}
		ProcessTreeNodeList = new ObservableCollection<EaSevModuleTreeNode>(list);
		foreach (EaSevModuleTreeNode processTreeNode in ProcessTreeNodeList)
		{
			processTreeNode.PropertyChanged -= Process_PropertyChanged;
			processTreeNode.PropertyChanged += Process_PropertyChanged;
			processTreeNode.IsSelected = true;
		}
	}

	private void Process_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		EaSevModuleTreeNode sevProcedure;
		if ((sevProcedure = sender as EaSevModuleTreeNode) == null)
		{
			return;
		}
		List<uint> list = (from p in ProcessTreeNodeList
			where p.IsSelected == true
			select p.ModuleID).ToList();
		btnExport.IsEnabled = list.Count != 0;
		if (sevProcedure.IsSelected == true)
		{
			List<EaSevModuleTreeNode> list2 = ExportAlgorithmUtil.LoadSevModuleTreeNode(sevProcedure.ModuleID);
			foreach (EaSevModuleTreeNode item2 in list2)
			{
				SevModuleTreeNodeList.Add(item2);
			}
			SevModuleTreeNodeList = new ObservableCollection<EaSevModuleTreeNode>(SevModuleTreeNodeList.OrderBy((EaSevModuleTreeNode d) => d.ModuleID));
		}
		else
		{
			EaSevModuleTreeNode item = SevModuleTreeNodeList.FirstOrDefault((EaSevModuleTreeNode d) => d.ModuleID == sevProcedure.ModuleID);
			SevModuleTreeNodeList.Remove(item);
		}
	}

	public static void ShowDialog(uint anModuleId, bool isSolution = false)
	{
		ExportAlgorithmWindow exportAlgorithmWindow = new ExportAlgorithmWindow
		{
			IsSolution = isSolution,
			AnModuleId = anModuleId
		};
		exportAlgorithmWindow.ShowDialog();
	}

	private async void Button_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			int nIDEVersion = PlatComboBox.SelectedIndex + 1;
			int nProgLan = LangComboBox.SelectedIndex + 1;
			string pszPrjName = NameTextBox.Text.Trim();
			string pszPrjDir = FileTextBox.Text.Trim();
			string errorInfo = null;
			string fileName = Path.Combine(pszPrjDir, pszPrjName);
			DirectoryInfo directory = new DirectoryInfo(fileName);
			char[] invalidChars = Path.GetInvalidFileNameChars();
			if (pszPrjName.Any((char c) => invalidChars.Contains(c)))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("FileNameInvalidCharacters"), MessageIcons.Warning);
				return;
			}
			if (string.IsNullOrEmpty(pszPrjName))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_NameEmpty"), MessageIcons.Warning);
				return;
			}
			new FileInfo(fileName);
			if (Directory.Exists(directory.FullName))
			{
				if (SevMessageBox.Show(AppLocalizationService.GetLang("Lang_InfoTips"), AppLocalizationService.GetLang("Lang_PathExists"), MessageButtons.YesOrNo, MessageIcons.Question) != SunEyeVision.Controls.DialogResult.Yes)
				{
					return;
				}
				Directory.Delete(directory.FullName, recursive: true);
			}
			progressBar.Visibility = Visibility.Visible;
			List<EaSevModuleTreeNode> allSevModuleTreeNode = SevModuleTreeNodeList.GetAllSevModuleTreeNode();
			if (await Task.Run(() => ExportAlgorithmUtil.ExportCodeFromData(nIDEVersion, nProgLan, pszPrjName, pszPrjDir, allSevModuleTreeNode, out errorInfo)))
			{
				progressBar.Visibility = Visibility.Hidden;
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ExportSuccess"), MessageIcons.Ok);
				if (Directory.Exists(directory.FullName))
				{
					Process.Start("explorer", "/select,\"" + directory.FullName + "\"");
					Close();
				}
				else
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ExportFailed"), MessageIcons.Warning);
				}
			}
			else
			{
				progressBar.Visibility = Visibility.Hidden;
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ExportFailed"), errorInfo, MessageIcons.Warning);
			}
		}
		catch (SevCoreException ex)
		{
			SevCoreException sevException = ex;
			progressBar.Visibility = Visibility.Hidden;
			LogHelper.objLog.Info(sevException);
			ShowMessage.ShowSevExceptionMessage(sevException);
		}
		catch (Exception ex2)
		{
			Exception ex3 = ex2;
			progressBar.Visibility = Visibility.Hidden;
			LogHelper.objLog.Info(ex3);
			SevMessageBox.Show(ex3.Message, MessageIcons.Error);
		}
	}

	private void Button_Click_Expanded(object sender, RoutedEventArgs e)
	{
		try
		{
			SevModuleTreeNodeList.GetAllSevModuleTreeNode()?.ToList()?.ForEach((EaSevModuleTreeNode item) =>
			{
				item.IsExpanded = false;
			});
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Info(ex);
			SevMessageBox.Show(ex.Message, MessageIcons.Error);
		}
	}

	private void ChkOpenAllModules_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void ChkOpenAllModules_Unchecked(object sender, RoutedEventArgs e)
	{
	}
}
