using System.Text.RegularExpressions;

namespace SunEyeVision.SourceCommon.UtilSpace.ExpEvalTS2;

public class ExpParser : IParser
{
	private Regex reOps;

	private Regex reLit;

	private Regex reSym;

	private Token current;

	private string symbol;

	private string Curr_op;

	private double literal;

	private int Curr_idx;

	private string _exp;

	private TreeStack OpStack;

	private TreeStack NodeStack;

	public ExpParser()
	{
		reOps = new Regex("^\\s*(&&|\\|\\||<=|>=|==|!=|[=+\\-*/^~@()!<>])", RegexOptions.Compiled);
		reSym = new Regex("^\\s*(\\-?\\b*[$_a-zA-Z]+[_a-zA-Z0-9]*)", RegexOptions.Compiled);
		reLit = new Regex("^\\s*([0-9]+(\\.[0-9]+)?)", RegexOptions.Compiled);
		TreeStack opStack = new TreeStack(100);
		TreeStack nodeStack = new TreeStack(100);
		OpStack = opStack;
		NodeStack = nodeStack;
	}

	public string ReMakeExpression(ExpTreeNode Tree)
	{
		return "";
	}

	private void PopConnectPush()
	{
		ExpTreeNode expTreeNode = OpStack.Pop();
		expTreeNode._right = NodeStack.Pop();
		if (expTreeNode._value.ToString() == "=")
		{
			ExpTreeNode expTreeNode2 = NodeStack.Pop();
			if (expTreeNode2._ndType != ExpTreeNode.NodeType.Symbol)
			{
				ErrorException ex = new ErrorException("Operator = at the wrong Place Left Operand must be lvalue ");
				throw ex;
			}
			if (expTreeNode2._left != null && expTreeNode2._right != null)
			{
				ErrorException ex2 = new ErrorException("Operator = at the Wrong Place Left Operand must be lvalue");
				throw ex2;
			}
			expTreeNode2._value = -1;
			expTreeNode._left = expTreeNode2;
			NodeStack.Push(expTreeNode);
		}
		else
		{
			expTreeNode._left = NodeStack.Pop();
			NodeStack.Push(expTreeNode);
		}
	}

	public bool RegisterToken(string Token, Token tk_type)
	{
		return true;
	}

	public int Priority(string Operator)
	{
		switch (Operator)
		{
		case "+":
		case "-":
			return 1;
		case "*":
		case "/":
			return 2;
		case "^":
			return 3;
		default:
			return 0;
		}
	}

	public ExpTreeNode ParseExpression(string exp)
	{
		if (!Isvalid_Exp(exp))
		{
			ErrorException ex = new ErrorException("Operators ( or ) are not at the right places");
			throw ex;
		}
		_exp = exp;
		NextToken();
		do
		{
			switch (current)
			{
			case Token.Literal:
			{
				ExpTreeNode expTreeNode3 = new ExpTreeNode();
				expTreeNode3._value = literal;
				expTreeNode3._ndType = ExpTreeNode.NodeType.Literal;
				NodeStack.Push(expTreeNode3);
				break;
			}
			case Token.Operator:
			{
				ExpTreeNode expTreeNode2 = new ExpTreeNode();
				expTreeNode2._value = Curr_op;
				expTreeNode2._ndType = ExpTreeNode.NodeType.Operator;
				if (Curr_op == "(")
				{
					OpStack.Push(expTreeNode2);
				}
				else if (Curr_op == ")")
				{
					while ("(" != (string)OpStack.Top._value)
					{
						PopConnectPush();
					}
					OpStack.Pop();
				}
				else if (OpStack.IsEmpty())
				{
					OpStack.Push(expTreeNode2);
				}
				else if ((string)OpStack.Top._value == "(")
				{
					OpStack.Push(expTreeNode2);
				}
				else if (Priority(OpStack.Top._value.ToString()) < Priority(expTreeNode2._value.ToString()))
				{
					OpStack.Push(expTreeNode2);
				}
				else
				{
					do
					{
						PopConnectPush();
					}
					while (!OpStack.IsEmpty() && !((string)OpStack.Top._value == "(") && Priority(OpStack.Top._value.ToString()) >= Priority(expTreeNode2._value.ToString()));
					OpStack.Push(expTreeNode2);
				}
				break;
			}
			case Token.Symbol:
			{
				ExpTreeNode expTreeNode = new ExpTreeNode();
				expTreeNode._symbol = symbol;
				expTreeNode._ndType = ExpTreeNode.NodeType.Symbol;
				NodeStack.Push(expTreeNode);
				break;
			}
			}
		}
		while (NextToken() != Token.Eof);
		while (!OpStack.IsEmpty())
		{
			PopConnectPush();
		}
		return NodeStack.Top;
	}

	public void Clear()
	{
		current = Token.InValid;
		symbol = null;
		Curr_op = null;
		literal = 0.0;
		Curr_idx = 0;
		_exp = null;
		while (!OpStack.IsEmpty())
		{
			OpStack.Pop();
		}
		while (!NodeStack.IsEmpty())
		{
			NodeStack.Pop();
		}
	}

	private bool Isvalid_Exp(string s)
	{
		string[] array = s.Split('(');
		string[] array2 = s.Split(')');
		if (array.Length == array2.Length)
		{
			return true;
		}
		return false;
	}

	protected Token NextToken()
	{
		Match match = reOps.Match(_exp);
		if (match.Length != 0)
		{
			Curr_op = match.Groups[1].Value;
			Curr_idx += match.Length;
			_exp = _exp.Substring(match.Length);
			current = Token.Operator;
		}
		else
		{
			match = reSym.Match(_exp);
			if (match.Length != 0)
			{
				symbol = match.Groups[1].Value;
				Curr_idx += match.Length;
				_exp = _exp.Substring(match.Length);
				current = Token.Symbol;
			}
			else
			{
				match = reLit.Match(_exp);
				if (match.Length != 0)
				{
					literal = (float)double.Parse(match.Groups[1].Value);
					Curr_idx += match.Length;
					_exp = _exp.Substring(match.Length);
					current = Token.Literal;
				}
				else
				{
					current = Token.Eof;
				}
			}
		}
		return current;
	}
}
