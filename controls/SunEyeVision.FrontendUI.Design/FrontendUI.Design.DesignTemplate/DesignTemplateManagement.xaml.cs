using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.DesignTemplate;

public partial class DesignTemplateManagement : BaseWindow, IComponentConnector
{
	private DesignTemplateData _curSelectedItem;

	private int _curSelectedIndex = -1;

	private DependencyObject _templateTitleBar;

	private object _templateDockControl;

	public static readonly DependencyProperty TempCurSelectedItemProperty = DependencyProperty.Register("TempCurSelectedItem", typeof(DesignTemplateData), typeof(DesignTemplateManagement), new PropertyMetadata(null));

	public static readonly DependencyProperty TemplateListProperty = DependencyProperty.Register("TemplateList", typeof(ObservableCollection<DesignTemplateData>), typeof(DesignTemplateManagement), new PropertyMetadata(null));

	public DesignTemplateData CurSelectedItem
	{
		get
		{
			return _curSelectedItem;
		}
		set
		{
			if (_curSelectedItem == value)
			{
				return;
			}
			Dispatcher.Invoke(() =>
			{
				if (_curSelectedItem != null)
				{
					_curSelectedItem.IsChecked = false;
				}
				if (value != null)
				{
					value.IsChecked = true;
				}
				if (string.IsNullOrEmpty(value?.Description))
				{
					txtDescription.Visibility = Visibility.Collapsed;
				}
				else
				{
					txtDescription.Visibility = Visibility.Visible;
				}
				if (string.IsNullOrEmpty(value?.UsageScenarios))
				{
					stkUsageScenarios.Visibility = Visibility.Hidden;
				}
				else
				{
					stkUsageScenarios.Visibility = Visibility.Visible;
				}
			});
			_curSelectedItem = value;
			OnPropertyChanged("CurSelectedItem");
			OnPropertyChanged("IsNullCurSelectedItem");
		}
	}

	public bool IsNullCurSelectedItem => CurSelectedItem == null;

	public int CurSelectedIndex
	{
		get
		{
			return _curSelectedIndex;
		}
		set
		{
			if (_curSelectedIndex == value)
			{
				return;
			}
			_curSelectedIndex = value;
			OnPropertyChanged("CurSelectedIndex");
			Task.Run(() =>
			{
				try
				{
					Dispatcher.BeginInvoke((Action)(() =>
					{
						if (_curSelectedIndex <= -1)
						{
							TemplateTitleBar = null;
							TemplateDockControl = null;
						}
						else if (CurSelectedIndex < TemplateList.Count)
						{
							DesignTemplateData designTemplateData = TemplateList[_curSelectedIndex];
							if (designTemplateData != null)
							{
								if (TempCurSelectedItem != null)
								{
									((IDisposable)TempCurSelectedItem)?.Dispose();
									TempCurSelectedItem = null;
									GC.Collect();
								}
								TempCurSelectedItem = (DesignTemplateData)designTemplateData.Clone();
								TemplateTitleBar = TempCurSelectedItem.TemplateTitleBar;
								TemplateDockControl = TempCurSelectedItem.TemplateDockControl;
							}
						}
					}));
				}
				catch (Exception message)
				{
					LogHelper.frontedLog.Error(message);
				}
			});
		}
	}

	public DependencyObject TemplateTitleBar
	{
		get
		{
			return _templateTitleBar;
		}
		set
		{
			_templateTitleBar = value;
			OnPropertyChanged("TemplateTitleBar");
		}
	}

	public object TemplateDockControl
	{
		get
		{
			return _templateDockControl;
		}
		set
		{
			_templateDockControl = value;
			OnPropertyChanged("TemplateDockControl");
		}
	}

	public FrontendEdit ParentObj { get; set; }

	public DesignTemplateData TempCurSelectedItem
	{
		get
		{
			return (DesignTemplateData)GetValue(TempCurSelectedItemProperty);
		}
		set
		{
			SetValue(TempCurSelectedItemProperty, value);
		}
	}

	public ObservableCollection<DesignTemplateData> TemplateList
	{
		get
		{
			return (ObservableCollection<DesignTemplateData>)GetValue(TemplateListProperty);
		}
		set
		{
			SetValue(TemplateListProperty, value);
		}
	}

	public DesignTemplateManagement()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ObservableCollection<DesignTemplateData> templateList = new ObservableCollection<DesignTemplateData>();
		DesignTemplateHelper.Instance.UpdateTemplateData(ref templateList);
		TemplateList = templateList;
		if (Enumerable.Count(TemplateList) > 0)
		{
			_curSelectedIndex = -1;
			CurSelectedIndex = 0;
		}
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		BindingOperations.ClearAllBindings(this);
		((IDisposable)CurSelectedItem)?.Dispose();
		CurSelectedItem = null;
		if (TemplateList.Count > 0)
		{
			foreach (DesignTemplateData template in TemplateList)
			{
				((IDisposable)template)?.Dispose();
				template.TemplateImagePath = null;
			}
			TemplateList.Clear();
			TemplateList = null;
		}
		if (TempCurSelectedItem != null)
		{
			((IDisposable)TempCurSelectedItem)?.Dispose();
			TempCurSelectedItem.TemplateImagePath = null;
			TempCurSelectedItem = null;
		}
		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();
		base.OnClosing(e);
	}

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		if (CurSelectedItem != null && !string.IsNullOrEmpty(CurSelectedItem.StrRoot) && ParentObj != null)
		{
			ParentObj.ApplyDesignTemplate(CurSelectedItem.StrRoot);
			DialogResult = true;
		}
	}

	private void btnDelet_Click(object sender, RoutedEventArgs e)
	{
		if (CurSelectedItem == null)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ContentEmpty"), MessageIcons.Ok, MessageButtons.NoButton, 1000u);
		}
		else
		{
			if (SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ConfirmDelete"), "", MessageButtons.YesOrNo, MessageIcons.Question) != SunEyeVision.Controls.DialogResult.Yes || Enumerable.Count(TemplateList) == 0)
			{
				return;
			}
			string filePath = CurSelectedItem.FilePath;
			string templateXMLInfoFilePath = CurSelectedItem.TemplateXMLInfoFilePath;
			string templateImagePath = CurSelectedItem.TemplateImagePath;
			if (string.IsNullOrWhiteSpace(filePath) || string.IsNullOrWhiteSpace(templateXMLInfoFilePath) || string.IsNullOrWhiteSpace(templateImagePath))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PathEtyErr"), MessageIcons.Ok, MessageButtons.NoButton, 1000u);
				return;
			}
			try
			{
				int curSelectedIndex = CurSelectedIndex;
				int iD = CurSelectedItem.ID;
				((IDisposable)CurSelectedItem)?.Dispose();
				CurSelectedItem.TemplateImagePath = null;
				CurSelectedItem = null;
				if (TempCurSelectedItem != null)
				{
					((IDisposable)TempCurSelectedItem)?.Dispose();
					TempCurSelectedItem.TemplateImagePath = null;
					TempCurSelectedItem = null;
					GC.Collect();
				}
				TemplateList.RemoveAt(curSelectedIndex);
				if (File.Exists(filePath))
				{
					File.Delete(filePath);
				}
				if (File.Exists(templateXMLInfoFilePath))
				{
					File.Delete(templateXMLInfoFilePath);
				}
				if (File.Exists(templateImagePath))
				{
					File.Delete(templateImagePath);
				}
				if (Enumerable.Count(TemplateList) > 0)
				{
					CurSelectedItem = TemplateList[0];
				}
				else
				{
					CurSelectedItem = null;
				}
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			DesignTemplateHelper.Instance.UpateTemplateWithNoDesignData();
		}
	}
}
