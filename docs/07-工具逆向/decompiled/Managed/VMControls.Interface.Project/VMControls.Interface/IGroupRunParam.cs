namespace VMControls.Interface;

public interface IGroupRunParam
{
	string DisplayForGroupType { get; }

	IDecorate SupportDisplayForGroupData();
}
