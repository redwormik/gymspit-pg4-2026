namespace Lecture9Iterator;


interface Expression : IEnumerable<Expression>
{
	IEnumerable<int> Values { get; }

	int Evaluate();
}
