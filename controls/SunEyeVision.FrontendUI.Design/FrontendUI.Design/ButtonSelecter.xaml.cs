using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Editors;
using Mvvm.Commands;

namespace SunEyeVision.FrontendUI.Design;

public partial class ButtonSelecter : Control, IComponentConnector
{
	public static readonly DependencyProperty ParentControlProperty = DependencyProperty.Register("ParentControl", typeof(object), typeof(ButtonSelecter), new PropertyMetadata(null));

	public static readonly DependencyProperty BindingPathProperty = DependencyProperty.Register("BindingPath", typeof(string), typeof(ButtonSelecter), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ValueTypeProperty = DependencyProperty.Register("ValueType", typeof(string), typeof(ButtonSelecter), new PropertyMetadata((object)null));

	private DelegateCommand _editorWindowCommand = null;

	public object ParentControl
	{
		get
		{
			return GetValue(ParentControlProperty);
		}
		set
		{
			SetValue(ParentControlProperty, value);
		}
	}

	public string BindingPath
	{
		get
		{
			return (string)GetValue(BindingPathProperty);
		}
		set
		{
			SetValue(BindingPathProperty, value);
		}
	}

	public string ValueType
	{
		get
		{
			return (string)GetValue(ValueTypeProperty);
		}
		set
		{
			SetValue(ValueTypeProperty, value);
		}
	}

	public ICommand EditorWindowCommand
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (_editorWindowCommand == null)
			{
				_editorWindowCommand = new DelegateCommand((Action)EditorWindowCommandCmdExecute);
			}
			return (ICommand)_editorWindowCommand;
		}
	}

	public ButtonSelecter()
	{
		InitializeComponent();
	}

	private void EditorWindowCommandCmdExecute()
	{
		if (ParentControl == null)
		{
			return;
		}
		object parentControl = ParentControl;
		if (parentControl == null)
		{
			return;
		}
		string strFilterType = string.Empty;
		bool isDisplayParamsAreRequired = true;
		bool isInputAndOutputParametersAreRequired = true;
		bool isTabParamsDataAreRequired = true;
		bool showGlobalVar = true;
		bool showLocalVar = true;
		bool showSolutionPath = false;
		if (parentControl is ProductionStatistics)
		{
			strFilterType = ValueType;
			isDisplayParamsAreRequired = false;
			isInputAndOutputParametersAreRequired = true;
			isTabParamsDataAreRequired = false;
		}
		else if (parentControl is LineDiagramArray)
		{
			strFilterType = ValueType;
			isDisplayParamsAreRequired = false;
			isInputAndOutputParametersAreRequired = true;
			isTabParamsDataAreRequired = false;
		}
		else if (parentControl is MultilineDiagram)
		{
			strFilterType = ValueType;
			isDisplayParamsAreRequired = false;
			isInputAndOutputParametersAreRequired = true;
			isTabParamsDataAreRequired = false;
		}
		else if (parentControl is LabelArray)
		{
			strFilterType = ValueType;
			isTabParamsDataAreRequired = false;
			isDisplayParamsAreRequired = false;
			isInputAndOutputParametersAreRequired = true;
			showSolutionPath = true;
		}
		else if (parentControl is ParamSettingsArray)
		{
			strFilterType = ValueType;
			isInputAndOutputParametersAreRequired = false;
			isDisplayParamsAreRequired = false;
		}
		else if (parentControl is PieControl)
		{
			strFilterType = ValueType;
			isTabParamsDataAreRequired = false;
			isDisplayParamsAreRequired = false;
			isInputAndOutputParametersAreRequired = true;
		}
		BindingPathCollectionTreeView bindingPathCollectionTreeView = new BindingPathCollectionTreeView(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, showGlobalVar, showSolutionPath, showLocalVar);
		if (bindingPathCollectionTreeView.ShowDialog() ?? true)
		{
			string bindingPathString = bindingPathCollectionTreeView.SelectedItem.BindingPathString;
			if (!bindingPathString.EndsWith("."))
			{
				BindingPath = bindingPathString;
			}
		}
	}
}
