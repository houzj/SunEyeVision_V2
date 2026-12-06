// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupInputParamWeak.cs:1-30
//   弱类型输入参数页：可选类型收窄为「全部叶子类型 + IMAGE」，与 GroupInputParam 共用模板。
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GroupInputParamWeak : GroupInputParam
{
	public override string DisplayType => "GroupInputParam";

	public override IList InputOutputTypes
	{
		get
		{
			if (_InputOutputTypes == null)
			{
				IEnumerable<Tuple<string, object>> first = from p in Enum.GetValues(typeof(LeafIOTypeEnum)).OfType<LeafIOTypeEnum>()
					select new Tuple<string, object>("%" + p.ToString().ToLower() + "%", p);
				List<Tuple<string, object>> second = new List<Tuple<string, object>>
				{
					new Tuple<string, object>("%" + CombinationIOTypeEnum.IMAGE.ToString() + "%", CombinationIOTypeEnum.IMAGE)
				};
				_InputOutputTypes = first.Concat(second).ToList();
			}
			return _InputOutputTypes;
		}
	}
}
