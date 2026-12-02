namespace SunEyeVision.Controls.Interface;

public interface IDisposeTempFile
{
	string TempPath { get; set; }

	void DeleteFile(object data);
}
