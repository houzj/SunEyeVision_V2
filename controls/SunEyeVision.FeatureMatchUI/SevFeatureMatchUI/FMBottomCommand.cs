using System.Windows;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 快速特征匹配参数页底部「确认」按钮（原厂 <c>FMBottomCommand</c>，参数页声明见
/// modules/Location/IMVSFastFeatureMatchModu/IMVSFastFeatureMatchModuAlgorithmTab.xml:1046-1054）。
/// 与 HP 的 <see cref="HPBottomCommand"/> 同一形态：确认即关闭训练窗，模型数据已随
/// <c>AddSpareModel</c> / <c>ChangeSpareModel</c> 写入模块，不需要额外落盘动作。
/// </summary>
public class FMBottomCommand : Command
{
	protected virtual string ItemName => "FastMatchPat";

	public void SaveUIData()
	{
		try
		{
			if (GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
			{
				_ = algorithmTabRoot.FindBaseNodeByName(ItemName) as FeaturepatMatchConfigPanalData;
			}
		}
		catch
		{
			// 原厂同样吞掉查找异常：确认按钮的职责只是关闭窗口。
		}
		finally
		{
			SystemCommands.CloseWindowCommand.Execute(null, null);
		}
	}
}
