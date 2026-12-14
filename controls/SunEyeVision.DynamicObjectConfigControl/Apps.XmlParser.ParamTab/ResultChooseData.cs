using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class ResultChooseData
{
	private string[] allType = new string[4] { "int", "float", "string", "byte" };

	private IList _EnumEntrysA;

	public ISevModule ModuleSource { get; set; }

	public IList EnumEntrysA
	{
		get
		{
			if (_EnumEntrysA == null)
			{
				List<Holder> list = new List<Holder>();
				if (ModuleSource is ISevSolution vmSolution)
				{
					IEnumerable<ISevModule> enumerable = from p in vmSolution.Children.OfType<ISevModule>()
						where p is ISevProcedure
						select p;
					foreach (ISevModule item in enumerable)
					{
						(item as SevModule).AddOutputSevIOTreeNode(list, allType);
					}
				}
				else
				{
					ISevModule moduleSource = ModuleSource;
					if (moduleSource != null)
					{
						Holder outputVmIOTreeNode = (moduleSource as SevModule).GetOutputSevIOTreeNode(allType);
						if (outputVmIOTreeNode != null)
						{
							list = outputVmIOTreeNode.EnumEntrysA.OfType<Holder>().ToList();
						}
					}
				}
				_EnumEntrysA = list;
			}
			return _EnumEntrysA;
		}
	}
}
