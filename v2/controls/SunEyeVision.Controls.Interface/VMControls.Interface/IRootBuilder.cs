namespace SunEyeVision.Controls.Interface;

public interface IRootBuilder
{
	object InputsLock { get; set; }

	object OutputsLock { get; set; }

	void BuildIO();
}
