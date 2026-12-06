namespace ICSharpCode.WpfDesign;

public class GridPos
{
	private int _nCol;

	private int _nRow;

	private int _nRowSpan = 1;

	private int _nColSpan = 1;

	private DesignItem _gridItem;

	public int Col
	{
		get
		{
			return _nCol;
		}
		set
		{
			_nCol = value;
		}
	}

	public int Row
	{
		get
		{
			return _nRow;
		}
		set
		{
			_nRow = value;
		}
	}

	public int RowSpan
	{
		get
		{
			return _nRowSpan;
		}
		set
		{
			_nRowSpan = value;
		}
	}

	public int ColSpan
	{
		get
		{
			return _nColSpan;
		}
		set
		{
			_nColSpan = value;
		}
	}

	public DesignItem GridItem
	{
		get
		{
			return _gridItem;
		}
		set
		{
			_gridItem = value;
		}
	}

	public GridPos(DesignItem gridItem, int nCol, int nRow)
	{
		Col = nCol;
		Row = nRow;
		GridItem = gridItem;
	}

	public GridPos(DesignItem gridItem, int nCol, int nRow, int nColSpan, int nRowSpan)
	{
		Col = nCol;
		Row = nRow;
		RowSpan = nRowSpan;
		ColSpan = nColSpan;
		GridItem = gridItem;
	}

	public static bool IsPosChanged(GridPos pos1, GridPos pos2)
	{
		if (pos1 == null && pos2 == null)
		{
			return false;
		}
		if ((pos1 == null && pos2 != null) || (pos1 != null && pos2 == null))
		{
			return true;
		}
		return pos1.Row != pos2.Row || pos1.Col != pos2.Col;
	}

	public static bool operator ==(GridPos pos1, GridPos pos2)
	{
		if ((object)pos1 == null && (object)pos2 == null)
		{
			return true;
		}
		if (((object)pos1 == null && (object)pos2 != null) || ((object)pos1 != null && (object)pos2 == null))
		{
			return false;
		}
		return pos1.Row == pos2.Row && pos1.Col == pos2.Col && pos1.RowSpan == pos2.RowSpan && pos1.ColSpan == pos2.ColSpan;
	}

	public static bool operator !=(GridPos pos1, GridPos pos2)
	{
		return !(pos1 == pos2);
	}
}
