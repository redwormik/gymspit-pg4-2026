namespace Lecture9Visitor;

using System.Collections;


class Value(int value) : Expression
{
	private readonly int value = value;


	public int Evaluate()
	{
		return value;
	}


	public void Accept(ExpressionVisitor visitor)
	{
		visitor.VisitValue(this);
	}


	public IEnumerator<Expression> GetEnumerator()
	{
		yield return this;
	}


	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
