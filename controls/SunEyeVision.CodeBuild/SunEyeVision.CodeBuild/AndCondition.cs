using System.Text;
using System.Xml;

namespace SunEyeVision.CodeBuild;

public class AndCondition : ICondition
{
	private ICondition[] conditions;

	private ConditionFailedAction action = ConditionFailedAction.Exclude;

	public string Name
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < conditions.Length; i++)
			{
				stringBuilder.Append(conditions[i].Name);
				if (i + 1 < conditions.Length)
				{
					stringBuilder.Append(" And ");
				}
			}
			return stringBuilder.ToString();
		}
	}

	public ConditionFailedAction Action
	{
		get
		{
			return action;
		}
		set
		{
			action = value;
		}
	}

	public AndCondition(ICondition[] conditions)
	{
		this.conditions = conditions;
	}

	public bool IsValid(object parameter)
	{
		ICondition[] array = conditions;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].IsValid(parameter))
			{
				return false;
			}
		}
		return true;
	}

	public static ICondition Read(XmlReader reader, AddIn addIn)
	{
		return new AndCondition(Condition.ReadConditionList(reader, "And", addIn));
	}
}
