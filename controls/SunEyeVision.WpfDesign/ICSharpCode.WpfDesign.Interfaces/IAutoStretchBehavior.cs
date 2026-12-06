namespace ICSharpCode.WpfDesign.Interfaces;

/// <summary>
/// 自动拉伸
/// </summary>
public interface IAutoStretchBehavior
{
	bool AutoStrechA { get; set; }

	void AutoStrech(int nColSpan, int nRowSpan);

	void CancelAutoStrech();
}
