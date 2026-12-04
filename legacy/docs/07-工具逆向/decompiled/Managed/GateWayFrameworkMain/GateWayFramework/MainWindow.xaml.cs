using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using HikVision.Controls;

namespace GateWayFramework;

public partial class MainWindow : BaseWindow, IComponentConnector
{
	public MainWindowData CurMainWidowData;

	public MainWindow()
	{
		CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
		CurMainWidowData = MainWindowData.GetInstance();
		DataContext = CurMainWidowData;
		InitializeComponent();
		SetWindowSize();
		mainArea.InitSource();
		Loaded += MainWindow_Loaded;
	}

	private void MainWindow_Loaded(object sender, RoutedEventArgs e)
	{
	}

	private void SysParamLoad()
	{
	}

	internal void DoClose()
	{
		throw new NotImplementedException();
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
	}

	private void Window_Closing(object sender, CancelEventArgs e)
	{
		if (DataContext != null && DataContext is MainWindowData mainWindowData)
		{
			mainWindowData.Dispose();
		}
	}

	private void SolutionSaved(bool IsSuccess)
	{
		if (!IsSuccess)
		{
			MessageBox.Show("Save Solution Failed");
		}
		ShutDown();
	}

	internal void ShutDown()
	{
	}

	private void SetWindowSize()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
