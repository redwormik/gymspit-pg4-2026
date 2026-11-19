namespace Lecture8Composite;


class Subtraction(Expression left, Expression right) : BinaryOperation(left, right)
{
	protected override int Compute(int leftValue, int rightValue)
	{
		return leftValue - rightValue;
	}
}
