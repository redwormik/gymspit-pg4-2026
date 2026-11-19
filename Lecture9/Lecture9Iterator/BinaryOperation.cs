namespace Lecture9Iterator;

using System.Collections;


abstract class BinaryOperation(Expression left, Expression right) : Expression
{
	private readonly Expression left = left;
	private readonly Expression right = right;


	public IEnumerable<int> Values
	{
		get
		{
			foreach (int val in left.Values) {
				yield return val;
			}

			foreach (int val in right.Values) {
				yield return val;
			}
		}
	}


	public int Evaluate()
	{
		return Compute(left.Evaluate(), right.Evaluate());
	}


	public IEnumerator<Expression> GetEnumerator()
	{
		foreach (Expression expr in left) {
			yield return expr;
		}

		foreach (Expression expr in right) {
			yield return expr;
		}

		yield return this;
	}


	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}


	abstract protected int Compute(int leftValue, int rightValue);
}
