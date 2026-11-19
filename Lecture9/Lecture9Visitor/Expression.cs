namespace Lecture9Visitor;


interface Expression : IEnumerable<Expression>
{
	int Evaluate();

	void Accept(ExpressionVisitor visitor);
}
