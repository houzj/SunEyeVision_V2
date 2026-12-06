namespace SunEyeVision.PropertyGrid.CustomEditor;

public class CustomCreateElementToolFactory
{
	public static ICreateElement CreateTool(CustomEditorType editorTpe, CustomEditorBase customEditor)
	{
		ICreateElement result = null;
		switch (editorTpe)
		{
		case CustomEditorType.DropDown:
			result = new CustomCreateDropDownModeElement(customEditor);
			break;
		case CustomEditorType.Insert:
			result = new CustomCreateInsertModeElemnt(customEditor);
			break;
		case CustomEditorType.Popup:
			result = new CustomCreatePopUpModeElemnt(customEditor);
			break;
		}
		return result;
	}
}
