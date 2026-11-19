namespace Lecture9Visitor;


class Addition(Expression left, Expression right) : BinaryOperation(left, right)
{
	public override void Accept(ExpressionVisitor visitor)
	{
		visitor.VisitAddition(this);
	}


	protected override int Compute(int leftValue, int rightValue)
	{
		return leftValue + rightValue;
	}
}
