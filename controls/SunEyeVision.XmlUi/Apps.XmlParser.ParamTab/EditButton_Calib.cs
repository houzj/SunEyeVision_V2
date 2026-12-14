namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 原厂 Apps.XmlParser.ParamTab.EditButton_Calib 的逐字迁移（仅命名空间中立化）。
/// 参数页 XML 用该节点名实例化「带编辑按钮的整数行」；类未登记时 BaseNode.LoadNodeListE
/// 会静默跳过整行，因此该类型必须与 DataTemplate x:Key="EditButton_Calib" 同时存在。
/// </summary>
public class EditButton_Calib : Integer
{
	public OpenDialog EditDialog;

	public OpenDialog EditDialogA
	{
		get
		{
			return EditDialog;
		}
		set
		{
			EditDialog = value;
			OnPropertyChanged("EditDialogA");
		}
	}
}
