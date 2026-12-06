// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/CommonParamDecorate.cs:1-51
//   参数页选中项的基础装饰：持有参数节点，并按参数名反查它当前关联到的模块。
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class CommonParamDecorate : IDecorate
{
	private NameValueItem _DecorateSource;

	private ISevModule _ModuleSource;

	object IDecorate.DecorateSource
	{
		get
		{
			return DecorateSource;
		}
		set
		{
			DecorateSource = value as NameValueItem;
		}
	}

	public NameValueItem DecorateSource
	{
		get
		{
			return _DecorateSource;
		}
		set
		{
			if (value != _DecorateSource)
			{
				_DecorateSource = value;
			}
		}
	}

	public virtual ISevModule ModuleSource
	{
		get
		{
			if (_ModuleSource == null)
			{
				SevModuleSet obj = (DecorateSource.GetTopBaseNode() as AlgorithmTabRoot)?.Owner as SevModuleSet;
				_ModuleSource = ((obj != null) ? obj.GetFirstParamRelationModule(DecorateSource.Name) : null);
			}
			return _ModuleSource;
		}
	}
}
