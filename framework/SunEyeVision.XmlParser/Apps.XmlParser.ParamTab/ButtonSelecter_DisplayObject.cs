using SunEyeVision.AppInterface;
using SunEyeVision.Core;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 显示对象订阅的模块选择按钮（原厂 SaveImageControl.dll 的 ButtonSelecter_DisplayObject）。
///
/// 与已有的 ButtonSelecter_Edit_DisplayObject 的差别：本按钮的取值用模块的 "ID 名称"（GetIdName），
/// 因为下游 GetModuleDisplayList_FrontDisplayOperation 用 GetModuleByPath 解析并写 Params["ModuleId"]；
/// 原厂两处口径一致（SaveImageControl 反编译 ButtonSelecter_DisplayObject.cs:34、AddList_SaveImage.cs:121）。
/// DisplayType 固定 "ButtonSelecter_sub"（非下拉主按钮，而是列表内的子按钮）。
/// </summary>
public class ButtonSelecter_DisplayObject : ButtonSelecter, IDelete
{
	public override bool ReadOnlyA => true;

	public override string DisplayType => "ButtonSelecter_sub";

	/// <summary>订阅来源模块 ID；仅由 AddList_SaveImage 内部在重建列表时写入。</summary>
	public int ModuleId { get; set; } = -1;

	protected override void ClickCommandExecute(ObjectEventArgs e)
	{
		if (e.Param == null)
		{
			return;
		}

		if (e.Param is BaseParamNode node)
		{
			CurValueA = node.GetPropertyValueByName("DisplayFullNameA")?.ToString();
		}
		else if (e.Param is Holder holder && holder.HolderTarget != null)
		{
			if (holder.HolderTarget.ToString() == "null")
			{
				CurValueA = null;
			}
			else if (holder.HolderTarget is SevModule module)
			{
				CurValueA = module.GetIdName();
			}
		}
		IsDropDownOpen = false;
	}

	public void Delete()
	{
		CurValueA = null;
	}
}
