using System;

namespace SunEyeVision.SourceCommon.UtilSpace.ExpEvalTS2;

public abstract class IOperatorImp
{
	public virtual double ApplyOp(string Op, double operand1, double operand2)
	{
		switch (Op)
		{
		case "+":
			return operand1 + operand2;
		case "-":
			return operand1 - operand2;
		case "*":
			return operand1 * operand2;
		case "/":
			return operand1 / operand2;
		case "^":
			return Math.Pow(operand1, operand2);
		case "&&":
			return Convert.ToDouble(Convert.ToBoolean(operand1) && Convert.ToBoolean(operand2));
		case "||":
			return Convert.ToDouble(Convert.ToBoolean(operand1) || Convert.ToBoolean(operand2));
		case "=":
			return operand2;
		case "@":
			return Math.Log(operand1, operand2);
		case "~":
			return Math.Abs(operand1);
		default:
		{
			ErrorException ex = new ErrorException("Unknown Operator " + Op);
			throw ex;
		}
		}
	}
}
