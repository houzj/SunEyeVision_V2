using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.WPF.Controls;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace SunEyeVision.FrontendUI.WPF.Editors;

[TypeEditor(typeof(DataSourceEditorType))]
public partial class BindingPathCollectionEditor : UserControl, IComponentConnector
{
	public BindingPathCollectionEditor()
	{
		InitializeComponent();
	}

	public void SpecialInitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
		}
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		if (val == null || val.FirstProperty == null || val.FirstProperty.DesignItem == null)
		{
			return;
		}
		string strFilterType = string.Empty;
		bool isDisplayParamsAreRequired = true;
		bool isInputAndOutputParametersAreRequired = true;
		bool isTabParamsDataAreRequired = true;
		bool showGlobalVar = false;
		bool showSolutionPath = false;
		if (val.FirstProperty.DesignItem.Component is ImageControl)
		{
			strFilterType = "image";
			isInputAndOutputParametersAreRequired = false;
			isTabParamsDataAreRequired = false;
			showGlobalVar = false;
		}
		else if (val.FirstProperty.DesignItem.Component is CommandButton commandButton)
		{
			strFilterType = commandButton.ValueType;
		}
		else if (val.FirstProperty.DesignItem.Component is SunEyeVision.FrontendUI.WPF.Controls.Label label)
		{
			strFilterType = label.ValueType;
			isTabParamsDataAreRequired = false;
			showGlobalVar = true;
			showSolutionPath = true;
		}
		else if (val.FirstProperty.DesignItem.Component is NumbericParamControl numbericParamControl)
		{
			strFilterType = numbericParamControl.ValueType;
			isInputAndOutputParametersAreRequired = false;
			showGlobalVar = true;
		}
		else if (val.FirstProperty.DesignItem.Component is StringParamControl)
		{
			strFilterType = StringParamControl.CValueType;
			isInputAndOutputParametersAreRequired = false;
			showGlobalVar = true;
		}
		else if (val.FirstProperty.DesignItem.Component is BooleanParamControl)
		{
			strFilterType = "bool";
			isInputAndOutputParametersAreRequired = false;
		}
		else if (val.FirstProperty.DesignItem.Component is OKNGControl)
		{
			strFilterType = "int";
			isTabParamsDataAreRequired = false;
		}
		else if (val.FirstProperty.DesignItem.Component is CalculatorParamControl)
		{
			strFilterType = "calculator";
			isInputAndOutputParametersAreRequired = false;
			isTabParamsDataAreRequired = false;
		}
		else if (val.FirstProperty.DesignItem.Component is SignalStatusLightControl)
		{
			strFilterType = SignalStatusLightControl.CValueType;
			isInputAndOutputParametersAreRequired = false;
			isTabParamsDataAreRequired = false;
		}
		else if (val.FirstProperty.DesignItem.Component is ConditionalLightControl conditionalLightControl)
		{
			strFilterType = conditionalLightControl.ValueType;
			isInputAndOutputParametersAreRequired = true;
			showGlobalVar = true;
		}
		BindingPathCollectionTreeView bindingPathCollectionTreeView = new BindingPathCollectionTreeView(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, showGlobalVar, showSolutionPath);
		if (bindingPathCollectionTreeView.ShowDialog() ?? true)
		{
			string bindingPathString = bindingPathCollectionTreeView.SelectedItem.BindingPathString;
			if (!bindingPathString.EndsWith("."))
			{
				val.FirstProperty.SetValue((object)bindingPathString);
			}
		}
	}

	private void Button_Click_1(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		if (val != null && (val.FirstProperty.Value != null || val.FirstProperty.ValueOnInstanceOrView != null))
		{
			val.FirstProperty.SetValue((object)null);
		}
	}
}
