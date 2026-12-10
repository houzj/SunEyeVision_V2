using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class BindingPathEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public BindingPathEditor()
	{
		BtnClickEvent += BindingPathEditor_BtnClickEvent;
	}

	private void BindingPathEditor_BtnClickEvent(object sender, RoutedEventArgs e)
	{
		object obj = PropertyItemA?.DataSourceObj;
		if (obj == null)
		{
			return;
		}
		string strFilterType = string.Empty;
		bool isDisplayParamsAreRequired = false;
		bool isInputAndOutputParametersAreRequired = true;
		bool isTabParamsDataAreRequired = true;
		bool showGlobalVar = false;
		bool showSolutionPath = false;
		bool showLocalVar = false;
		if (obj is ImageControl)
		{
			strFilterType = "image";
			isDisplayParamsAreRequired = true;
			isInputAndOutputParametersAreRequired = false;
			isTabParamsDataAreRequired = false;
			showGlobalVar = false;
		}
		else if (obj is CommandButton commandButton)
		{
			strFilterType = commandButton.ValueType;
		}
		else if (obj is Label label)
		{
			strFilterType = label.ValueType;
			isTabParamsDataAreRequired = false;
			showGlobalVar = true;
			showSolutionPath = true;
			showLocalVar = true;
		}
		else if (obj is OKNGControl)
		{
			strFilterType = "int";
			isTabParamsDataAreRequired = false;
		}
		else if (obj is BooleanParamControl)
		{
			strFilterType = "bool";
			isInputAndOutputParametersAreRequired = false;
		}
		else if (obj is NumbericParamControl numbericParamControl)
		{
			strFilterType = numbericParamControl.ValueType;
			isInputAndOutputParametersAreRequired = false;
			showGlobalVar = true;
			showLocalVar = true;
		}
		else if (obj is StringParamControl)
		{
			strFilterType = StringParamControl.CValueType;
			isInputAndOutputParametersAreRequired = false;
			showGlobalVar = true;
			showLocalVar = true;
		}
		else if (obj is CalculatorParamControl)
		{
			strFilterType = "calculator";
			isInputAndOutputParametersAreRequired = false;
			isTabParamsDataAreRequired = false;
		}
		else if (obj is SignalStatusLightControl)
		{
			strFilterType = SignalStatusLightControl.CValueType;
			isInputAndOutputParametersAreRequired = false;
			isTabParamsDataAreRequired = false;
		}
		else if (obj is ConditionalLightControl conditionalLightControl)
		{
			strFilterType = conditionalLightControl.ValueType;
			isInputAndOutputParametersAreRequired = true;
			showGlobalVar = true;
			showLocalVar = true;
		}
		BindingPathCollectionTreeView bindingPathCollectionTreeView = new BindingPathCollectionTreeView(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, showGlobalVar, showSolutionPath, showLocalVar);
		if (bindingPathCollectionTreeView.ShowDialog() ?? true)
		{
			string bindingPathString = bindingPathCollectionTreeView.SelectedItem.BindingPathString;
			if (!bindingPathString.EndsWith(".") && (!(obj is ImageControl imageControl) || imageControl.ValidationPropertyValue(PropertyItemA.PropertyName, bindingPathString)))
			{
				UpdateNewValue(bindingPathString);
			}
		}
	}
}
