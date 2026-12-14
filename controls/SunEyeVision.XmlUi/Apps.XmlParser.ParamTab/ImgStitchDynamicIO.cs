using System.Collections.ObjectModel;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 图像来源列表的每一行：承载一个动态图像端口，并提供该行的「输入源」下拉框。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.ImgStitchDynamicIO</c>
/// （artifacts/decomp/stitch/control/Apps.XmlParser.ParamTab/ImgStitchDynamicIO.cs:5-60）。
/// CombinationSelecter 是运行期构造的枚举控件：显示名 InImage+序号，
/// 值变化时执行 SetCombinationSourceOperation 把该端口绑定到前级图像输出；
/// 初始化时用 GetFrontParamItemsOperation 取前级图像参数项、GetSelectedCombinationOperation 回显已选来源。
/// </summary>
public class ImgStitchDynamicIO : DynamicIO
{
	private EnumerationGEx _CombinationSelecter;

	public EnumerationGEx CombinationSelecter
	{
		get
		{
			if (_CombinationSelecter == null)
			{
				_CombinationSelecter = new EnumerationGEx();
				int num = GetParentNode<IMVSImgStitchCalibModuDynamicIO>().ItemsA.IndexOf(this);
				_CombinationSelecter.IndexA = num.ToString();
				_CombinationSelecter.DisplayNameA = "InImage";
				_CombinationSelecter.Triggers = new ObservableCollection<object>();
				Trigger trigger = new Trigger
				{
					Property = "CurValue"
				};
				Setter setter = new Setter
				{
					OperationName = "SetCombinationSourceOperation",
					OperationParams = NameA
				};
				setter.CreatOperateInstance();
				trigger.Setters = new ObservableCollection<object>();
				trigger.Setters.Add(setter);
				setter.SetParentNode(trigger);
				_CombinationSelecter.Triggers.Add(trigger);
				trigger.SetParentNode(_CombinationSelecter);
				_CombinationSelecter.Initers = new ObservableCollection<object>();
				Setter setter2 = new Setter
				{
					TargetName = "EnumEntrys",
					OperationName = "GetFrontParamItemsOperation",
					OperationParams = "IMAGE"
				};
				setter2.CreatOperateInstance();
				_CombinationSelecter.Initers.Add(setter2);
				setter2.SetParentNode(_CombinationSelecter);
				Setter setter3 = new Setter
				{
					TargetName = "CurValue",
					OperationName = "GetSelectedCombinationOperation",
					OperationParams = NameA
				};
				setter3.CreatOperateInstance();
				_CombinationSelecter.Initers.Add(setter3);
				setter3.SetParentNode(_CombinationSelecter);
				_CombinationSelecter.SetParentNode(this);
			}
			_CombinationSelecter.InniterBusiness();
			return _CombinationSelecter;
		}
	}
}
