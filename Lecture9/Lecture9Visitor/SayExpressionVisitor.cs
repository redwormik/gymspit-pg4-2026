namespace Lecture9Visitor;


class SayExpressionVisitor : ExpressionVisitor
{
	public void Visit(Expression expression)
	{
		expression.Accept(this);
	}


	public void VisitAddition(Addition expression)
	{
		Console.WriteLine("ADD!");
	}


	public void VisitDivision(Division expression)
	{
		Console.WriteLine("DIVIDE!");
	}


	public void VisitMultiplication(Multiplication expression)
	{
		Console.WriteLine("MULTIPLY!");
	}


	public void VisitSubtraction(Subtraction expression)
	{
		Console.WriteLine("SUBTRACT!");
	}


	public void VisitValue(Value expression)
	{
		Console.WriteLine($"REMEMBER: {expression.Evaluate()}");
	}
}
