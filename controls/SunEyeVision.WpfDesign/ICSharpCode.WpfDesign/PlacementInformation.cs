using System.Windows;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Stores information about the placement of an individual item during a <see cref="T:ICSharpCode.WpfDesign.PlacementOperation" />.
/// </summary>
public sealed class PlacementInformation
{
	/// <summary>
	/// The designer rounds bounds to this number of digits to avoid floating point errors.
	/// Value: 0
	/// </summary>
	public const int BoundsPrecision = 0;

	private Rect originalBounds;

	private Rect bounds;

	private readonly DesignItem item;

	private readonly PlacementOperation operation;

	private Point _curCursorPos;

	/// <summary>
	/// The item being placed.
	/// </summary>
	public DesignItem Item => item;

	/// <summary>
	/// The <see cref="T:ICSharpCode.WpfDesign.PlacementOperation" /> to which this PlacementInformation belongs.
	/// </summary>
	public PlacementOperation Operation => operation;

	/// <summary>
	/// Gets/sets the original bounds.
	/// </summary>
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

	/// <summary>
	/// Gets/sets the current bounds of the item.
	/// </summary>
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

	public Point CurCursorPos
	{
		get
		{
			return _curCursorPos;
		}
		set
		{
			_curCursorPos = value;
		}
	}

	/// <summary>
	/// Gets/sets the alignment of the resize thumb used to start the operation.
	/// </summary>
	public PlacementAlignment? ResizeThumbAlignment { get; set; }

	internal PlacementInformation(DesignItem item, PlacementOperation operation)
	{
		this.item = item;
		this.operation = operation;
	}

	/// <inheritdoc />
	public override string ToString()
	{
		return string.Concat("[PlacementInformation OriginalBounds=", originalBounds, " Bounds=", bounds, " Item=", item, "]");
	}
}
