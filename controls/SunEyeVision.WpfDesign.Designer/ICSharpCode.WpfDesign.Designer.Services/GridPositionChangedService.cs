using System;
using System.Collections.Generic;

namespace ICSharpCode.WpfDesign.Designer.Services;

internal sealed class GridPositionChangedService : IGridPositionChangedService
{
	private Dictionary<DesignItem, GridPos> _oldGridPosDic = new Dictionary<DesignItem, GridPos>();

	public event EventHandler<GridPosEventArgs> DesignItemsMoveBeigin;

	public event EventHandler<GridPosChangedEventArgs> DesignItemsPositionChanged;

	public void GridPosChanged(DesignItem di, GridPos newPos)
	{
		GridPos oldGridPos = (_oldGridPosDic.ContainsKey(di) ? _oldGridPosDic[di] : null);
		OnDesignItemsPositionChanged(new GridPosChangedEventArgs(di, newPos, oldGridPos));
	}

	public void GridPosMoveBeigin(DesignItem di, GridPos pos)
	{
		_oldGridPosDic[di] = pos;
		OnGridPosMoveBeigin(new GridPosEventArgs(di, pos));
	}

	private void OnDesignItemsPositionChanged(GridPosChangedEventArgs args)
	{
		if (DesignItemsPositionChanged != null)
		{
			DesignItemsPositionChanged(this, args);
		}
	}

	private void OnGridPosMoveBeigin(GridPosEventArgs args)
	{
		if (DesignItemsMoveBeigin != null)
		{
			DesignItemsMoveBeigin(this, args);
		}
	}
}
