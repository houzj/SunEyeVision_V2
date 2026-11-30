namespace SunEyeVision.SourceModel;

public interface IVmFrameBase : IParent
{
	string Name { get; set; }

	string FullName { get; }

	T GetParent<T>() where T : class;
}
