namespace SunEyeVision.Controls.Interface;

public interface IGroupRunParam
{
	string DisplayForGroupType { get; }

	IDecorate SupportDisplayForGroupData();
}
