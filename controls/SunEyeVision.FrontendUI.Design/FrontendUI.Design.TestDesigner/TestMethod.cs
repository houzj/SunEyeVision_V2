using System.Windows;
using SunEyeVision.DesignerModifyDataSource;

namespace SunEyeVision.FrontendUI.Design.TestDesigner;

public class TestMethod : SingletonBase<TestMethod>
{
	[ShowInDesignerAsDataSource("弹出框框")]
	public void ShowMsg(string strMessage)
	{
		MessageBox.Show(strMessage);
	}
}
