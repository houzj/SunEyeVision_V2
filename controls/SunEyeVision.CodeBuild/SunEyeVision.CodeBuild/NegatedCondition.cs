using System.Xml;

namespace SunEyeVision.CodeBuild;

public class NegatedCondition : ICondition
{
	private ICondition condition;

	private ConditionFailedAction action = ConditionFailedAction.Exclude;

	public string Name => "Not " + condition.Name;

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

	public NegatedCondition(ICondition condition)
	{
		this.condition = condition;
	}

	public bool IsValid(object parameter)
	{
		return !condition.IsValid(parameter);
	}

	public static ICondition Read(XmlReader reader, AddIn addIn)
	{
		return new NegatedCondition(Condition.ReadConditionList(reader, "Not", addIn)[0]);
	}
}
