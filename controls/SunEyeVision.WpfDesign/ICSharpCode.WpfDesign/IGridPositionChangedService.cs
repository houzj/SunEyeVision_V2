using System;

namespace ICSharpCode.WpfDesign;

public interface IGridPositionChangedService
{
	event EventHandler<GridPosEventArgs> DesignItemsMoveBeigin;

	event EventHandler<GridPosChangedEventArgs> DesignItemsPositionChanged;

	void GridPosChanged(DesignItem di, GridPos newPos);

	void GridPosMoveBeigin(DesignItem di, GridPos pos);
}
