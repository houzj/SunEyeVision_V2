using SunEyeVision.Controls;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Core;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 订阅模块按钮：取值变化时按"旧值移除、新值新增"刷新订阅（原厂 ButtonSelecter_SaveImageDisplayObject.cs:10-42）。
///
/// 新增失败（目标模块的 [Display] 里没有可保存的显示元素）时清空取值并提示
/// "该模块未配置显示项"，避免留下一个没有订阅内容的模块项。
/// </summary>
public class ButtonSelecter_SaveImageDisplayObject : ButtonSelecter_DisplayObject
{
	public override void OnPropertyChanged(string proName)
	{
		base.OnPropertyChanged(proName);
		if (proName != "CurValueA")
		{
			return;
		}

		SevModule module = GetOwnerModule();
		if (module == null)
		{
			return;
		}

		SevModule previous = module.Root.GetModuleByPath(OldCurValue);
		if (previous != null)
		{
			SaveImageDisplayHelper.Remove(module, previous);
		}

		AddList_SaveImage list = GetParentNode<AddList_SaveImage>();
		if (list != null)
		{
			foreach (int moduleId in list.ModuleIds)
			{
				SaveImageDisplayHelper.Remove(module, (uint)moduleId);
			}
			list.ModuleIds.Clear();
		}

		SevModule next = module.Root.GetModuleByPath(CurValueA);
		if (next != null && !SaveImageDisplayHelper.Add(module, next))
		{
			CurValueA = string.Empty;
			SevMessageBox.Show(AppLocalizationService.GetLang("该模块未配置显示项"), MessageIcons.Warning);
		}
	}

	private SevModule GetOwnerModule()
	{
		return GetTopBaseNode() is AlgorithmTabRoot { Owner: SevModule owner } ? owner : null;
	}
}
