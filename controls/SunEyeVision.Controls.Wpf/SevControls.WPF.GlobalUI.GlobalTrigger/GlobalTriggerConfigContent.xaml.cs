using System;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.User;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf.GlobalUI.GlobalTrigger;

/// <summary>
/// GlobalTriggerConfigContent.xaml 的交互逻辑
/// </summary>
/// <summary>
/// GlobalTriggerConfigContent
/// </summary>
public partial class GlobalTriggerConfigContent : UserControl, IComponentConnector, IStyleConnector
{
	public static readonly DependencyProperty IsAllowOperatProperty = DependencyProperty.Register("IsAllowOperat", typeof(bool), typeof(GloablTriggleConfigUI), new PropertyMetadata(true));

	/// <summary>
	/// 允许操作
	/// </summary>
	public bool IsAllowOperat
	{
		get
		{
			return (bool)GetValue(IsAllowOperatProperty);
		}
		set
		{
			SetValue(IsAllowOperatProperty, value);
		}
	}

	public object SolutionData => SevSolution.Instance;

	/// <summary>
	/// 初始化
	/// </summary>
	public GlobalTriggerConfigContent()
	{
		InitializeComponent();
		GetAuthority();
	}

	private bool CheckConfigAvailable(SevModule module)
	{
		AccessUser loginUser = CodeManager.Instance.GetLoginUser();
		if (CodeManager.Instance.GetLoginUser() == AccessUser.Operator)
		{
			return true;
		}
		return loginUser == AccessUser.Tech && (module == null || !module.ConfigAvailable);
	}

	/// <summary>
	/// 加载全局触发数据
	/// </summary>
	public void LoadGlobalTriggerData()
	{
		try
		{
			GlobalTriggerConfig.CacheTabRoot.Clear();
			SevModule sevModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
			if (CheckConfigAvailable(sevModule))
			{
				return;
			}
			if (sevModule == null)
			{
				string path = CurrentPathHelper.Instance.GetCurrentPath() + "module(sp)\\x64\\Global\\GlobalTriggerModule\\GlobalTriggerModuleCs.dll";
				// 全局触发模块（模块号 14200）尚未迁移：缺程序集时直接说明，不再把
				// 装载器异常原文弹给用户（原文是 "Could not load file or assembly ..."）。
				if (!System.IO.File.Exists(path))
				{
					LogHelper.Error($"[全局触发] 模块程序集缺失，功能未迁移：{path}");
					SevMessageBox.Show("全局触发模块尚未实现（缺少 GlobalTriggerModuleCs.dll），该页暂不可用。",
						MessageIcons.Warning, MessageButtons.Normal, 0);
					return;
				}
				Assembly assembly = Assembly.LoadFile(path);
				Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
				Activator.CreateInstance(type, SevSolution.Instance);
				sevModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
			}
			if (sevModule != null)
			{
				GlobalTriggerConfig globalTriggerConfig = new GlobalTriggerConfig();
				globalTriggerConfig.DecorateSource = sevModule;
				DataContext = globalTriggerConfig;
			}
		}
		catch (Exception ex)
		{
			SevCoreException ex2 = null;
			if (ex is SevCoreException || ex.InnerException is SevCoreException)
			{
				ex2 = ex as SevCoreException;
				if (ex2 == null)
				{
					ex2 = ex.InnerException as SevCoreException;
				}
				ShowMessage.ShowSevExceptionMessage(ex2);
				LogHelper.Error(ex2.errorMessage);
			}
			else
			{
				SevMessageBox.Show(ex.Message, MessageIcons.Error);
				LogHelper.Error(ex.Message);
			}
		}
	}

	public void ResetPagaDisplay()
	{
		SevModule sevModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		if (sevModule != null)
		{
			GlobalTriggerConfig globalTriggerConfig = new GlobalTriggerConfig();
			globalTriggerConfig.DecorateSource = sevModule;
			DataContext = globalTriggerConfig;
		}
	}

	private void GetAuthority()
	{
		AccessUser loginUser = CodeManager.GetInstance().GetLoginUser();
		if (loginUser == AccessUser.Tech)
		{
			IsAllowOperat = false;
		}
		else
		{
			IsAllowOperat = true;
		}
	}

	private void TxtTrigger_TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBox textBox = sender as TextBox;
		TextChange[] array = new TextChange[e.Changes.Count];
		e.Changes.CopyTo(array, 0);
		int offset = array[0].Offset;
		if (array[0].AddedLength > 0)
		{
			double num = 0.0;
			string text = textBox.Text;
			if (Encoding.Default.GetByteCount(text) != text.Length)
			{
				textBox.Text = textBox.Text.Remove(offset, array[0].AddedLength);
				textBox.Select(offset, 0);
			}
		}
	}

	private void text_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
		}
	}

	private void tb_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		Regex regex = new Regex("^[0-9a-zA-Z]*$");
		e.Handled = !regex.IsMatch(e.Text);
	}

	private void TabControl_MouseDown(object sender, MouseButtonEventArgs e)
	{
		(sender as TabControl).Focus();
	}
}
