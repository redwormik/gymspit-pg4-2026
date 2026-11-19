namespace Lecture9Visitor;


class Multiplication(Expression left, Expression right) : BinaryOperation(left, right)
{
	public override void Accept(ExpressionVisitor visitor)
	{
		visitor.VisitMultiplication(this);
	}


	protected override int Compute(int leftValue, int rightValue)
	{
		return leftValue * rightValue;
	}
}
