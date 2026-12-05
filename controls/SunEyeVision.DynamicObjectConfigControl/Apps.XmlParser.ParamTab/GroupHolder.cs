// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupHolder.cs:1-24
//   运行参数树上的「模块」节点（可折叠），带分组 ID。
namespace SunEyeVision.XmlParser.ParamTab;

public class GroupHolder : Holder
{
	private bool _IsExpanded;

	public int ID { get; set; }

	public bool IsExpanded
	{
		get
		{
			return _IsExpanded;
		}
		set
		{
			if (_IsExpanded != value)
			{
				_IsExpanded = value;
				OnPropertyChanged("IsExpanded");
			}
		}
	}
}
