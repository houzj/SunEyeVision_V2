namespace SunEyeVision.SourceModel;

public interface IGroupRunParam
{
	string DisplayForGroupType { get; }

	IDecorate SupportDisplayForGroupData();
}
