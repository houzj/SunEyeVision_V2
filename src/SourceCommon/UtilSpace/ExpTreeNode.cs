namespace SunEyeVision.SourceCommon.UtilSpace.ExpEvalTS2;

public class ExpTreeNode
{
	public enum NodeType
	{
		Literal,
		Symbol,
		Operator,
		Function,
		InValid
	}

	public const object INVALID = null;

	public object _value;

	public string _symbol;

	public NodeType _ndType;

	public ExpTreeNode _left;

	public ExpTreeNode _right;

	public double this[string sym]
	{
		set
		{
			SetSymbolValue(sym, value);
		}
	}

	public ExpTreeNode()
	{
		_value = null;
		_symbol = null;
		_ndType = NodeType.InValid;
		_left = null;
		_right = null;
	}

	private void SetSymbolValue(string symb, double val)
	{
		if (_ndType == NodeType.Symbol && symb == _symbol)
		{
			_value = val;
		}
		if (_left != null)
		{
			_left.SetSymbolValue(symb, val);
		}
		if (_right != null)
		{
			_right.SetSymbolValue(symb, val);
		}
	}

	public bool ValidateExpTree()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		switch (_ndType)
		{
		case NodeType.Literal:
			if (_value == null)
			{
				ErrorException ex4 = new ErrorException($"Literal {_value} is at invalid place");
				flag = false;
				throw ex4;
			}
			flag = true;
			break;
		case NodeType.Symbol:
			if (_value == null)
			{
				ErrorException ex3 = new ErrorException("Unknown Symbol " + _symbol);
				flag = false;
				throw ex3;
			}
			flag = true;
			break;
		case NodeType.Operator:
			if (_left == null || _right == null)
			{
				ErrorException ex2 = new ErrorException($"Operator {_value} not at proper Place");
				flag = false;
				throw ex2;
			}
			flag = true;
			break;
		case NodeType.InValid:
		{
			ErrorException ex = new ErrorException($"InValid {_value} not at proper Place");
			flag = false;
			throw ex;
		}
		}
		if (_left != null)
		{
			flag2 = _left.ValidateExpTree();
		}
		if (_right != null)
		{
			flag3 = _right.ValidateExpTree();
		}
		return flag2 & flag3 & flag;
	}
}
