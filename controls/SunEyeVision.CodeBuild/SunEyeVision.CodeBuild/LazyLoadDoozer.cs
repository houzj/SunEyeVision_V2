using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

internal sealed class LazyLoadDoozer : IDoozer
{
	private AddIn addIn;

	private string name;

	private string className;

	public string Name => name;

	public bool HandleConditions
	{
		get
		{
			IDoozer doozer = (IDoozer)addIn.CreateObject(className);
			if (doozer == null)
			{
				return false;
			}
			addIn.AddInTree.Doozers[name] = doozer;
			return doozer.HandleConditions;
		}
	}

	public LazyLoadDoozer(AddIn addIn, Properties properties)
	{
		this.addIn = addIn;
		name = properties["name"];
		className = properties["class"];
	}

	public object BuildItem(BuildItemArgs args)
	{
		IDoozer doozer = (IDoozer)addIn.CreateObject(className);
		if (doozer == null)
		{
			return null;
		}
		addIn.AddInTree.Doozers[name] = doozer;
		return doozer.BuildItem(args);
	}

	public override string ToString()
	{
		return $"[LazyLoadDoozer: className = {className}, name = {name}]";
	}
}
