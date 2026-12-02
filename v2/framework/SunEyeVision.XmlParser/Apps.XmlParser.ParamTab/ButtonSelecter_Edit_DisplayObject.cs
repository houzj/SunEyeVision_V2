using SunEyeVision.AppInterface;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class ButtonSelecter_Edit_DisplayObject : ButtonSelecter, IDelete
{
	protected override void ClickCommandExecute(ObjectEventArgs e)
	{
		if (e.Param == null)
		{
			return;
		}
		if (e.Param is BaseParamNode)
		{
			string curValueA = (e.Param as BaseParamNode).GetPropertyValueByName("DisplayFullNameA").ToString();
			CurValueA = curValueA;
		}
		else if (e.Param is Holder && (e.Param as Holder).HolderTarget != null)
		{
			if ((e.Param as Holder).HolderTarget.ToString() == "null")
			{
				CurValueA = null;
			}
			else if ((e.Param as Holder).HolderTarget is SevModule)
			{
				string fullName = ((e.Param as Holder).HolderTarget as SevModule).FullName;
				CurValueA = fullName;
			}
		}
		IsDropDownOpen = false;
	}

	public void Delete()
	{
		CurValueA = null;
	}
}
