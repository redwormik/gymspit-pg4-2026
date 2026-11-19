namespace Lecture9Visitor;


class Division(Expression left, Expression right) : BinaryOperation(left, right)
{
	public override void Accept(ExpressionVisitor visitor)
	{
		visitor.VisitDivision(this);
	}


	protected override int Compute(int leftValue, int rightValue)
	{
		return leftValue / rightValue;
	}
}
