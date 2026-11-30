using System;
using System.Collections;

namespace SunEyeVision.SourceCommon.UtilSpace.ExpEvalTS2;

public class ExpEvaluator : IOperatorImp
{
	private IOperatorImp _OpInst;

	private IParser _exp_parser;

	private ExpTreeNode _exp_tree;

	private static Hashtable expressionTable = new Hashtable();

	public double this[string sym]
	{
		set
		{
			if (_exp_tree != null)
			{
				_exp_tree[sym] = value;
				return;
			}
			ErrorException ex = new ErrorException("Expression is Invalid");
			throw ex;
		}
	}

	public ExpEvaluator(IOperatorImp _ops)
	{
		_OpInst = _ops;
	}

	public ExpEvaluator(IParser _parser)
	{
		_exp_parser = _parser;
	}

	public ExpEvaluator(IParser _parser, IOperatorImp _ops)
	{
		_OpInst = _ops;
		_exp_parser = _parser;
	}

	public bool SetExpression(string _exp)
	{
		_exp_parser.Clear();
		_exp_tree = _exp_parser.ParseExpression(_exp);
		return true;
	}

	public double Evaluate()
	{
		return _evaluate_exp(_exp_tree);
	}

	private static ExpTreeNode[] GetParamTreeNode(string _params)
	{
		string[] array = _params.Split(';');
		if (array == null)
		{
			return new ExpTreeNode[0];
		}
		ExpTreeNode[] array2 = new ExpTreeNode[array.Length];
		int num = 0;
		string[] array3 = array;
		foreach (string text in array3)
		{
			if (text.IndexOf("=") > 0)
			{
				string[] array4 = text.Split('=');
				if (array4[0].Trim().Length < 1)
				{
					throw new ErrorException("Invalid Symbol " + array4[0]);
				}
				if (array4[0].Trim().Length < 1)
				{
					throw new ErrorException("Invalid Symbol Value " + array4[0]);
				}
				ExpTreeNode expTreeNode = new ExpTreeNode();
				expTreeNode._symbol = array4[0].Trim();
				expTreeNode._value = Convert.ToSingle(array4[1].Trim());
				array2[num++] = expTreeNode;
			}
		}
		return array2;
	}

	private static ExpTreeNode[] BuildParamTreeNode(string[] symbols, float[] values)
	{
		if (symbols != null && values != null && symbols.Length == values.Length)
		{
			ExpTreeNode[] array = new ExpTreeNode[symbols.Length];
			for (int i = 0; i < symbols.Length; i++)
			{
				ExpTreeNode expTreeNode = new ExpTreeNode();
				expTreeNode._symbol = symbols[i];
				expTreeNode._value = values[i];
				array[i] = expTreeNode;
			}
			return array;
		}
		return new ExpTreeNode[0];
	}

	public static double GetExpValue(string _expression, string[] symbols, float[] values)
	{
		foreach (float f in values)
		{
			if (float.IsNaN(f))
			{
				return double.NaN;
			}
		}
		ExpEvaluator expEvaluator = null;
		lock (expressionTable)
		{
			expEvaluator = (ExpEvaluator)expressionTable[_expression];
			if (expEvaluator == null)
			{
				IParser parser = new ExpParser();
				expEvaluator = new ExpEvaluator(parser);
				expEvaluator.SetExpression(_expression);
				expressionTable[_expression] = expEvaluator;
			}
		}
		if (symbols != null)
		{
			for (int j = 0; j < symbols.Length; j++)
			{
				expEvaluator[symbols[j]] = values[j];
			}
		}
		return expEvaluator.Evaluate();
	}

	private static double GetExpValue(string _expression, ExpTreeNode[] sk)
	{
		IParser parser = new ExpParser();
		ExpEvaluator expEvaluator = new ExpEvaluator(parser);
		expEvaluator.SetExpression(_expression);
		for (int i = 0; i < sk.Length; i++)
		{
			if (sk[i] != null)
			{
				expEvaluator[sk[i]._symbol] = (float)sk[i]._value;
			}
		}
		return expEvaluator.Evaluate();
	}

	public static double GetFormula(string formula, string value)
	{
		ExpTreeNode[] paramTreeNode = GetParamTreeNode("self=" + value + ";");
		return GetExpValue(formula, paramTreeNode);
	}

	public static bool JudgeCondition(string _expression, string _params)
	{
		ExpTreeNode[] paramTreeNode = GetParamTreeNode(_params);
		string[] array = new string[6] { ">=", "<=", "==", "!=", ">", "<" };
		for (int i = 0; i < array.Length; i++)
		{
			int num = _expression.IndexOf(array[i]);
			if (num > 0)
			{
				double expValue = GetExpValue(_expression.Substring(0, num).Trim(), paramTreeNode);
				double expValue2 = GetExpValue(_expression.Substring(num + array[i].Length).Trim(), paramTreeNode);
				return i switch
				{
					0 => expValue >= expValue2, 
					1 => expValue <= expValue2, 
					2 => expValue == expValue2, 
					3 => expValue != expValue2, 
					4 => expValue > expValue2, 
					5 => expValue < expValue2, 
					_ => throw new ErrorException("will not happend"), 
				};
			}
		}
		throw new ErrorException("Invalid expression: " + _expression);
	}

	private double _evaluate_exp(ExpTreeNode n)
	{
		if (n == null)
		{
			ErrorException ex = new ErrorException("No Expression Tree to Evaluate ");
			throw ex;
		}
		if (n._ndType == ExpTreeNode.NodeType.Operator)
		{
			double operand = _evaluate_exp(n._left);
			double operand2 = _evaluate_exp(n._right);
			if (_OpInst != null)
			{
				return _OpInst.ApplyOp(n._value.ToString(), operand, operand2);
			}
			return ApplyOp(n._value.ToString(), operand, operand2);
		}
		return Convert.ToDouble(n._value);
	}
}
