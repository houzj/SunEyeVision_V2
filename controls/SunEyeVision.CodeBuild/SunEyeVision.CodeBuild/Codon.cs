using System;
using System.Collections.Generic;
using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

public class Codon
{
	private AddIn addIn;

	private string name;

	private Properties properties;

	private IReadOnlyList<ICondition> conditions;

	public string Name => name;

	public string Id => properties["id"];

	public string InsertAfter => properties["insertafter"];

	public string InsertBefore => properties["insertbefore"];

	public Properties Properties => properties;

	public IReadOnlyList<ICondition> Conditions => conditions;

	public Codon(AddIn addIn, string name, Properties properties, IReadOnlyList<ICondition> conditions)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		this.addIn = addIn;
		this.name = name;
		this.properties = properties;
		this.conditions = conditions;
	}

	internal object BuildItem(BuildItemArgs args)
	{
		IDoozer value = null;
		if (!addIn.AddInTree.Doozers.TryGetValue(Name, out value))
		{
			throw new CoreException("Doozer " + Name + " not found! " + ToString());
		}
		if (!value.HandleConditions && Condition.GetFailedAction(args.Conditions, args.Parameter) != ConditionFailedAction.Nothing)
		{
			return null;
		}
		return value.BuildItem(args);
	}

	public override string ToString()
	{
		return $"[Codon: name = {name}, id = {Id}, addIn={addIn.FileName}]";
	}
}
