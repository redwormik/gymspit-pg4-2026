namespace Lecture9Visitor;


class Subtraction(Expression left, Expression right) : BinaryOperation(left, right)
{
	public override void Accept(ExpressionVisitor visitor)
	{
		visitor.VisitSubtraction(this);
	}


	protected override int Compute(int leftValue, int rightValue)
	{
		return leftValue - rightValue;
	}
}
