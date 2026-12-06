namespace SunEyeVision.PropertyGrid.CustomEditor;

public class CustomCreateElementBase
{
	protected CustomEditorBase CustomEditorA { get; set; }

	public CustomCreateElementBase(CustomEditorBase customEditorBase)
	{
		CustomEditorA = customEditorBase;
	}

	public virtual void Dispose()
	{
	}
}
