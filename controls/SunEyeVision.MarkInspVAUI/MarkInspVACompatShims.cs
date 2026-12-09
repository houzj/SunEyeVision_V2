using System;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.MarkInspVAUI;

/// <summary>
/// VA 训练页对原厂 <c>FeaturepatMatchDialogData</c> 的调用面（CreateModel / IsSameVersion / CopyModel）。
/// 本仓该类型以 FeatureMatchUI 的 <see cref="HPFeaturepatMatchDialogData"/> 承载；建模入口显式拒绝，
/// 不伪造模型。CopyModel 沿用基类深拷贝。
/// </summary>
public static class MarkInspVACompatExtensions
{
	public static void CreateModel(this HPFeaturepatMatchDialogData data)
	{
		throw new NotSupportedException(
			"VA 字符缺陷检测的原厂 PatCreate 建模未迁移：训练页不能生成定位模型。运行期算法不依赖该原生库。");
	}

	public static bool IsSameVersion(this HPFeaturepatMatchDialogData data) => false;

	public static HPFeaturepatMatchDialogData CopyModel(this HPFeaturepatMatchDialogData data, bool copyImage)
	{
		return (HPFeaturepatMatchDialogData)data.DeepCopyModelData(false, false);
	}
}
