namespace Lecture9Iterator;


class Subtraction(Expression left, Expression right) : BinaryOperation(left, right)
{
	protected override int Compute(int leftValue, int rightValue)
	{
		return leftValue - rightValue;
	}


	public override string? ToString()
	{
		return "-";
	}
}
