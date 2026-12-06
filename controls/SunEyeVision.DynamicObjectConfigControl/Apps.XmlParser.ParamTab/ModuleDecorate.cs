// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/ModuleDecorate.cs:1-20
//   模块级装饰：参数页选中「模块」节点时，ModuleSource 直接取参数页宿主模块。
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class ModuleDecorate : CommonParamDecorate
{
	private ISevModule _ModuleSource;

	public override ISevModule ModuleSource
	{
		get
		{
			if (_ModuleSource == null)
			{
				_ModuleSource = (DecorateSource?.GetTopBaseNode() as AlgorithmTabRoot)?.Owner as ISevModule;
			}
			return _ModuleSource;
		}
	}
}
