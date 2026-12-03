using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public sealed class PlacementInformation
{
	public const int BoundsPrecision = 0;

	private Rect originalBounds;

	private Rect bounds;

	private readonly IExtensionItem item;

	private readonly PlacementOperation operation;

	public IExtensionItem Item => item;

	public PlacementOperation Operation => operation;

	public Rect OriginalBounds
	{
		get
		{
			return originalBounds;
		}
		set
		{
			originalBounds = value;
		}
	}

	public Rect Bounds
	{
		get
		{
			return bounds;
		}
		set
		{
			bounds = value;
		}
	}

	public PlacementAlignment? ResizeThumbAlignment { get; set; }

	internal PlacementInformation(IExtensionItem item, PlacementOperation operation)
	{
		this.item = item;
		this.operation = operation;
	}

	public override string ToString()
	{
		return string.Concat("[PlacementInformation OriginalBounds=", originalBounds, " Bounds=", bounds, " Item=", item, "]");
	}
}
