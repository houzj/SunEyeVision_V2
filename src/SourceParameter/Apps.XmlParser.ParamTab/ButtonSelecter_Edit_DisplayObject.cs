using SunEyeVision.SourceContracts;
using SunEyeVision.SourceCommon.Interface;
using SunEyeVision.SourceCommon.UIHelper;
using SunEyeVision.SourceContracts;
using SunEyeVision.SourceCommon.Interface;
using SunEyeVision.SourceModel.Model;

namespace SunEyeVision.SourceParameter.ParamTab;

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
			else if ((e.Param as Holder).HolderTarget is VmModule)
			{
				string fullName = ((e.Param as Holder).HolderTarget as VmModule).FullName;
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
