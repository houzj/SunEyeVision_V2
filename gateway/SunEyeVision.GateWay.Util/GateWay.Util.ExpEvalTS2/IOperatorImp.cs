using System;

namespace SunEyeVision.GateWay.Util.ExpEvalTS2;

public abstract class IOperatorImp
{
	public virtual double ApplyOp(string Op, double operand1, double operand2)
	{
		return Op switch
		{
			"+" => operand1 + operand2, 
			"-" => operand1 - operand2, 
			"*" => operand1 * operand2, 
			"/" => operand1 / operand2, 
			"^" => Math.Pow(operand1, operand2), 
			"&&" => Convert.ToDouble(Convert.ToBoolean(operand1) && Convert.ToBoolean(operand2)), 
			"||" => Convert.ToDouble(Convert.ToBoolean(operand1) || Convert.ToBoolean(operand2)), 
			"=" => operand2, 
			"@" => Math.Log(operand1, operand2), 
			"~" => Math.Abs(operand1), 
			_ => throw new ErrorException("Unknown Operator " + Op), 
		};
	}
}
