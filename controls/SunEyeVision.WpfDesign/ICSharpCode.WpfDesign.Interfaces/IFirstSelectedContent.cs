namespace ICSharpCode.WpfDesign.Interfaces;

/// <summary>
/// 选中的第一个控件
/// </summary>
public interface IFirstSelectedContent
{
	/// <summary>
	/// 获取内部第一个选中的控件
	/// </summary>
	/// <returns></returns>
	object GetFirstSelectedContent(DesignItem item);
}
