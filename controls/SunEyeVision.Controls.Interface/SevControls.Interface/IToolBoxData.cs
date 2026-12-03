namespace SunEyeVision.Controls.Interface;

public interface IToolBoxData
{
	string DirPath { get; }

	string Info { get; set; }

	object Tag { get; set; }

	object AddNewItem(object param);
}
