namespace Lecture9Iterator;

using System.Collections;


class Value(int value) : Expression
{
	private readonly int value = value;


	public IEnumerable<int> Values
	{
		get
		{
			yield return value;
		}
	}


	public int Evaluate()
	{
		return value;
	}


	public override string? ToString()
	{
		return value.ToString();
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
