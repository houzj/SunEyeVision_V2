using System;

namespace ICSharpCode.WpfDesign;

public class GridPosEventArgs : EventArgs
{
	private readonly DesignItem _item;

	private GridPos _pos;

	/// <summary>
	/// The components affected by the event.
	/// </summary>
	public DesignItem Item => _item;

	public GridPos Pos
	{
		get
		{
			return _pos;
		}
		set
		{
			_pos = value;
		}
	}

	/// <summary>
	/// Creates a new ComponentCollectionEventArgs instance.
	/// </summary>
	public GridPosEventArgs(DesignItem item, GridPos gridPos)
	{
		_item = item;
		Pos = gridPos;
	}
}
