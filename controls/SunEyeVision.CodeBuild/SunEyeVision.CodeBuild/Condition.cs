using System;
using System.Collections.Generic;
using System.Xml;
using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

public class Condition : ICondition
{
	private string name;

	private Properties properties;

	private ConditionFailedAction action;

	public AddIn AddIn { get; private set; }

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

	public string Name => name;

	public Condition(string name, Properties properties, AddIn addIn)
	{
		AddIn = addIn;
		this.name = name;
		this.properties = properties;
		action = properties.Get("action", ConditionFailedAction.Exclude);
	}

	public bool IsValid(object parameter)
	{
		try
		{
			return true;
		}
		catch (KeyNotFoundException)
		{
			throw new Exception("Condition evaluator " + name + " not found!");
		}
	}

	public static ICondition Read(XmlReader reader, AddIn addIn)
	{
		Properties properties = Properties.ReadFromAttributes(reader);
		return new Condition(properties["name"], properties, addIn);
	}

	public static ICondition ReadComplexCondition(XmlReader reader, AddIn addIn)
	{
		Properties properties = Properties.ReadFromAttributes(reader);
		reader.Read();
		ICondition condition = null;
		while (reader.Read())
		{
			XmlNodeType nodeType = reader.NodeType;
			if (nodeType == XmlNodeType.Element)
			{
				condition = reader.LocalName switch
				{
					"And" => AndCondition.Read(reader, addIn), 
					"Or" => OrCondition.Read(reader, addIn), 
					"Not" => NegatedCondition.Read(reader, addIn), 
					_ => throw new AddInLoadException("Invalid element name '" + reader.LocalName + "', the first entry in a ComplexCondition must be <And>, <Or> or <Not>"), 
				};
				break;
			}
		}
		if (condition != null)
		{
			ConditionFailedAction conditionFailedAction = properties.Get("action", ConditionFailedAction.Exclude);
			condition.Action = conditionFailedAction;
		}
		return condition;
	}

	public static ICondition[] ReadConditionList(XmlReader reader, string endElement, AddIn addIn)
	{
		List<ICondition> list = new List<ICondition>();
		while (reader.Read())
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.EndElement:
				if (reader.LocalName == endElement)
				{
					return list.ToArray();
				}
				break;
			case XmlNodeType.Element:
				switch (reader.LocalName)
				{
				case "And":
					list.Add(AndCondition.Read(reader, addIn));
					break;
				case "Or":
					list.Add(OrCondition.Read(reader, addIn));
					break;
				case "Not":
					list.Add(NegatedCondition.Read(reader, addIn));
					break;
				case "Condition":
					list.Add(Read(reader, addIn));
					break;
				default:
					throw new AddInLoadException("Invalid element name '" + reader.LocalName + "', entries in a <" + endElement + "> must be <And>, <Or>, <Not> or <Condition>");
				}
				break;
			}
		}
		return list.ToArray();
	}

	public static ConditionFailedAction GetFailedAction(IEnumerable<ICondition> conditionList, object parameter)
	{
		ConditionFailedAction result = ConditionFailedAction.Nothing;
		foreach (ICondition condition in conditionList)
		{
			if (!condition.IsValid(parameter))
			{
				if (condition.Action != ConditionFailedAction.Disable)
				{
					return ConditionFailedAction.Exclude;
				}
				result = ConditionFailedAction.Disable;
			}
		}
		return result;
	}
}
