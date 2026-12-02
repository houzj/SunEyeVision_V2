namespace SunEyeVision.Controls.Interface;

public interface IVmExternPath
{
	object GetExternNode(string key);

	void InitNode(object datas = null);

	void PasteNode(object datas = null);
}
