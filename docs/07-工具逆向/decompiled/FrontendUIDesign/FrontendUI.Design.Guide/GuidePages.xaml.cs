using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using VM.Utility;

namespace FrontendUI.Design.Guide;

public partial class GuidePages : Window, INotifyPropertyChanged, IComponentConnector
{
	public bool _SolTempalteEnable = true;

	public bool _LayoutSetEnable = false;

	public bool _LayoutSegEnable = false;

	public bool _ControlDragEnable = false;

	public bool _OtherFuncEnable = false;

	public static readonly DependencyProperty CurGuideStepProperty = DependencyProperty.Register("CurGuideStep", typeof(FrontendUIGuideStep), typeof(GuidePages), new PropertyMetadata(FrontendUIGuideStep.solTemplate));

	public bool _IsEnglish = false;

	public bool SolTempalteEnable
	{
		get
		{
			return _SolTempalteEnable;
		}
		set
		{
			if (_SolTempalteEnable != value)
			{
				_SolTempalteEnable = value;
				OnPropertyChanged("SolTempalteEnable");
			}
		}
	}

	public bool LayoutSetEnable
	{
		get
		{
			return _LayoutSetEnable;
		}
		set
		{
			if (_LayoutSetEnable != value)
			{
				_LayoutSetEnable = value;
				OnPropertyChanged("LayoutSetEnable");
			}
		}
	}

	public bool LayoutSegEnable
	{
		get
		{
			return _LayoutSegEnable;
		}
		set
		{
			if (_LayoutSegEnable != value)
			{
				_LayoutSegEnable = value;
				OnPropertyChanged("LayoutSegEnable");
			}
		}
	}

	public bool ControlDragEnable
	{
		get
		{
			return _ControlDragEnable;
		}
		set
		{
			if (_ControlDragEnable != value)
			{
				_ControlDragEnable = value;
				OnPropertyChanged("ControlDragEnable");
			}
		}
	}

	public bool OtherFuncEnable
	{
		get
		{
			return _OtherFuncEnable;
		}
		set
		{
			if (_OtherFuncEnable != value)
			{
				_OtherFuncEnable = value;
				OnPropertyChanged("OtherFuncEnable");
			}
		}
	}

	public FrontendUIGuideStep CurGuideStep
	{
		get
		{
			return (FrontendUIGuideStep)GetValue(CurGuideStepProperty);
		}
		set
		{
			FrontendUIGuideStep frontendUIGuideStep = (FrontendUIGuideStep)GetValue(CurGuideStepProperty);
			SetValue(CurGuideStepProperty, value);
			OnPropertyChanged("CurGuideStep");
		}
	}

	public bool IsEnglish
	{
		get
		{
			return _IsEnglish;
		}
		set
		{
			if (_IsEnglish != value)
			{
				_IsEnglish = value;
				OnPropertyChanged("IsEnglish");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public GuidePages()
	{
		InitializeComponent();
	}

	private void SkipAll_OnClick(object sender, RoutedEventArgs e)
	{
		ConfigurationHelper.SaveConfig("IsLoadFrontendGuide", "False");
		Close();
	}

	private void LastStep_OnClick(object sender, RoutedEventArgs e)
	{
		switch (CurGuideStep)
		{
		case FrontendUIGuideStep.layoutSet:
			SolutionTemplateButton.IsEnabled = false;
			gbLayoutSet.IsEnabled = false;
			SolutionTemplateButton.IsCurrentStep = true;
			LayoutSetButton.IsCurrentStep = false;
			LayoutSetEnable = false;
			CurGuideStep = FrontendUIGuideStep.solTemplate;
			break;
		case FrontendUIGuideStep.layoutSeg:
			LayoutSetButton.IsEnabled = false;
			gbLayoutSeg.IsEnabled = false;
			LayoutSetButton.IsCurrentStep = true;
			LayoutSegmentButton.IsCurrentStep = false;
			LayoutSegEnable = false;
			CurGuideStep = FrontendUIGuideStep.layoutSet;
			break;
		case FrontendUIGuideStep.controlDrag:
			LayoutSegmentButton.IsEnabled = false;
			gbControlDrag.IsEnabled = false;
			LayoutSegmentButton.IsCurrentStep = true;
			ControlDragButton.IsCurrentStep = false;
			ControlDragEnable = false;
			CurGuideStep = FrontendUIGuideStep.layoutSeg;
			break;
		case FrontendUIGuideStep.otherFunc:
			ControlDragButton.IsEnabled = false;
			gbOtherFunc.IsEnabled = false;
			ControlDragButton.IsCurrentStep = true;
			OtherFuncButton.IsCurrentStep = false;
			OtherFuncEnable = false;
			CurGuideStep = FrontendUIGuideStep.controlDrag;
			break;
		}
	}

	private void NextStep_OnClick(object sender, RoutedEventArgs e)
	{
		switch (CurGuideStep)
		{
		case FrontendUIGuideStep.solTemplate:
			SolutionTemplateButton.IsEnabled = true;
			gbLayoutSet.IsEnabled = true;
			LayoutSetButton.IsCurrentStep = true;
			LayoutSetEnable = true;
			CurGuideStep = FrontendUIGuideStep.layoutSet;
			break;
		case FrontendUIGuideStep.layoutSet:
			LayoutSetButton.IsEnabled = true;
			gbLayoutSeg.IsEnabled = true;
			LayoutSegmentButton.IsCurrentStep = true;
			LayoutSegEnable = true;
			CurGuideStep = FrontendUIGuideStep.layoutSeg;
			break;
		case FrontendUIGuideStep.layoutSeg:
			LayoutSegmentButton.IsEnabled = true;
			gbControlDrag.IsEnabled = true;
			ControlDragButton.IsCurrentStep = true;
			ControlDragEnable = true;
			CurGuideStep = FrontendUIGuideStep.controlDrag;
			break;
		case FrontendUIGuideStep.controlDrag:
			ControlDragButton.IsEnabled = true;
			gbOtherFunc.IsEnabled = true;
			OtherFuncButton.IsCurrentStep = true;
			OtherFuncEnable = true;
			CurGuideStep = FrontendUIGuideStep.otherFunc;
			break;
		default:
			ConfigurationHelper.SaveConfig("IsLoadFrontendGuide", "False");
			Close();
			break;
		}
	}

	private void SolutionTemplateButton_Click(object sender, RoutedEventArgs e)
	{
		CurGuideStep = FrontendUIGuideStep.solTemplate;
		SolutionTemplateButton.IsCurrentStep = true;
		SolutionTemplateButton.IsEnabled = false;
		LayoutSetButton.IsCurrentStep = false;
		LayoutSetButton.IsEnabled = false;
		LayoutSegEnable = false;
		LayoutSegmentButton.IsCurrentStep = false;
		LayoutSegmentButton.IsEnabled = false;
		LayoutSegEnable = false;
		ControlDragButton.IsCurrentStep = false;
		ControlDragButton.IsEnabled = false;
		ControlDragEnable = false;
		OtherFuncButton.IsCurrentStep = false;
		OtherFuncButton.IsEnabled = false;
		OtherFuncEnable = false;
	}

	private void LayoutSetButton_Click(object sender, RoutedEventArgs e)
	{
		SolutionTemplateButton.IsCurrentStep = true;
		SolutionTemplateButton.IsEnabled = true;
		CurGuideStep = FrontendUIGuideStep.layoutSet;
		LayoutSetButton.IsCurrentStep = true;
		LayoutSetButton.IsEnabled = false;
		LayoutSegEnable = true;
		LayoutSegmentButton.IsCurrentStep = false;
		LayoutSegmentButton.IsEnabled = false;
		LayoutSegEnable = false;
		ControlDragButton.IsCurrentStep = false;
		ControlDragButton.IsEnabled = false;
		ControlDragEnable = false;
		OtherFuncButton.IsCurrentStep = false;
		OtherFuncButton.IsEnabled = false;
		OtherFuncEnable = false;
	}

	private void LayoutSegmentButton_Click(object sender, RoutedEventArgs e)
	{
		SolutionTemplateButton.IsCurrentStep = true;
		SolutionTemplateButton.IsEnabled = true;
		LayoutSetButton.IsCurrentStep = true;
		LayoutSetButton.IsEnabled = true;
		LayoutSegEnable = true;
		CurGuideStep = FrontendUIGuideStep.layoutSeg;
		LayoutSegmentButton.IsCurrentStep = true;
		LayoutSegmentButton.IsEnabled = false;
		LayoutSegEnable = true;
		ControlDragButton.IsCurrentStep = false;
		ControlDragButton.IsEnabled = false;
		ControlDragEnable = false;
		OtherFuncButton.IsCurrentStep = false;
		OtherFuncButton.IsEnabled = false;
		OtherFuncEnable = false;
	}

	private void ControlDragButton_Click(object sender, RoutedEventArgs e)
	{
		SolutionTemplateButton.IsCurrentStep = true;
		SolutionTemplateButton.IsEnabled = true;
		LayoutSetButton.IsCurrentStep = true;
		LayoutSetButton.IsEnabled = true;
		LayoutSegEnable = true;
		LayoutSegmentButton.IsCurrentStep = true;
		LayoutSegmentButton.IsEnabled = true;
		LayoutSegEnable = true;
		CurGuideStep = FrontendUIGuideStep.controlDrag;
		ControlDragButton.IsCurrentStep = true;
		ControlDragButton.IsEnabled = false;
		ControlDragEnable = true;
		OtherFuncButton.IsCurrentStep = false;
		OtherFuncButton.IsEnabled = false;
		OtherFuncEnable = false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
