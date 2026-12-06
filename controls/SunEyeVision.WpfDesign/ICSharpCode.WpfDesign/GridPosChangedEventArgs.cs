using System;

namespace ICSharpCode.WpfDesign;

public class GridPosChangedEventArgs : EventArgs
{
	private readonly DesignItem _item;

	private GridPos _oldPos;

	private GridPos _newPos;

	/// <summary>
	/// The components affected by the event.
	/// </summary>
	public DesignItem Item => _item;

	public GridPos OldPos
	{
		get
		{
			return _oldPos;
		}
		set
		{
			_oldPos = value;
		}
	}

	public GridPos NewPos
	{
		get
		{
			return _newPos;
		}
		set
		{
			_newPos = value;
		}
	}

	/// <summary>
	/// Creates a new ComponentCollectionEventArgs instance.
	/// </summary>
	public GridPosChangedEventArgs(DesignItem item, GridPos newGridPos, GridPos oldGridPos)
	{
		_item = item;
		NewPos = newGridPos;
		OldPos = oldGridPos;
	}
}
