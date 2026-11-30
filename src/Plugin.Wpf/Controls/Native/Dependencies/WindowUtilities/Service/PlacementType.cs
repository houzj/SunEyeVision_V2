namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public sealed class PlacementType
{
	public static readonly PlacementType MovePoint = Register("MovePoint");

	public static readonly PlacementType Resize = Register("Resize");

	public static readonly PlacementType Move = Register("Move");

	public static readonly PlacementType MoveAndIgnoreOtherContainers = Register("MoveAndIgnoreOtherContainers");

	public static readonly PlacementType AddItem = Register("AddItem");

	public static readonly PlacementType Delete = Register("Delete");

	public static readonly PlacementType PasteItem = Register("PasteItem");

	private readonly string name;

	private PlacementType(string name)
	{
		this.name = name;
	}

	public static PlacementType Register(string name)
	{
		return new PlacementType(name);
	}

	public override string ToString()
	{
		return name;
	}
}
