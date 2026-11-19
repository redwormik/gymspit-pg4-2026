namespace Lecture9Iterator;


class Division(Expression left, Expression right) : BinaryOperation(left, right)
{
	protected override int Compute(int leftValue, int rightValue)
	{
		return leftValue / rightValue;
	}


	public override string? ToString()
	{
		return "/";
	}
}
