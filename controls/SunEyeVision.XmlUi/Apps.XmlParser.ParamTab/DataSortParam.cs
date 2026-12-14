using System.Text;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据排序「数据输入」区域（原厂 DataSortParam 的容器部分，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSortModuleControl/Apps.XmlParser.ParamTab/DataSortParam.cs）。
/// BridgeObj 由 AlgorithmTab 的 GetCategoryOperation("Output") 创建为
/// <see cref="DataSortModuleDynamicIO"/>（行 = 模块自身输出端口，名称 + 类型 + 订阅源）。
/// </summary>
public class DataSortParam : BridgeItemBase
{
	// 照搬原厂 DataSortBaseParam.SelectedModule（DataSortBaseParam.cs:23-85）。
	// 本仓未迁移 DataSortBaseParam，DataSortParam 仅为容器 stub；而
	// GetFrontCombinationTreeByModuleSortOperation 原厂逐行访问 dataSortParam.SelectedModule
	// （原厂 DataSortParam : DataSortBaseParam 继承该成员）。为使 Operation 保持逐行照搬，
	// 在此按原厂成员逐行补回（仅改名 VmModule→SevModule、SetPropertyValueByName 按本仓适配）。
	private SevModule owner;

	public SevModule _SelectedModule;

	internal SevModule Owner
	{
		get
		{
			if (owner == null)
			{
				owner = (GetTopBaseNode() as AlgorithmTabRoot).Owner as SevModule;
			}
			return owner;
		}
	}

	public SevModule SelectedModule
	{
		get
		{
			if (_SelectedModule == null)
			{
				byte[] array = owner.UserData["SelectedModuleID"];
				if (array != null)
				{
					string text = Encoding.ASCII.GetString(array);
					foreach (object frontModule in Owner.FrontModules)
					{
						if (frontModule is SevModule { ID: var iD } vmModule && iD.ToString() == text)
						{
							_SelectedModule = vmModule;
						}
					}
				}
			}
			return _SelectedModule;
		}
		set
		{
			if (_SelectedModule != value)
			{
				if (value != null)
				{
					// 本方适配：SevModule 无原厂 SetPropertyValueByName；SelectedModuleID 用户数据保留即可。
					owner.UserData["SelectedModuleID"] = Encoding.ASCII.GetBytes(value.ID.ToString());
				}
				_SelectedModule = value;
				OnPropertyChanged("SelectedModule");
			}
		}
	}
}
