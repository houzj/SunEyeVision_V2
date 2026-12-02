namespace SunEyeVision.Controls.Interface;

public interface IVariable
{
	object Owner { get; set; }

	string Name { get; set; }

	string DisplayName { get; }
}
