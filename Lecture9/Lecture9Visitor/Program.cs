// https://en.wikipedia.org/wiki/Visitor_pattern
// https://refactoring.guru/design-patterns/visitor

using Lecture9Visitor;


Expression expression = new Subtraction(
	new Addition(
		new Multiplication(new Value(3), new Value(9)),
		new Value(15)
	),
	new Division(new Value(13), new Value(4))
);
Console.WriteLine($"(((3 * 9) + 15) - (13 / 4)) = {expression.Evaluate()}");

PrintExpressionVisitor printVisitor = new();
foreach (Expression expr in expression) {
	printVisitor.Visit(expr);
}
Console.WriteLine();

SayExpressionVisitor sayVisitor = new();
foreach (Expression expr in expression) {
	sayVisitor.Visit(expr);
}
Console.WriteLine();