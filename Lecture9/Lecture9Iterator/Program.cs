// https://en.wikipedia.org/wiki/Iterator_pattern
// https://refactoring.guru/design-patterns/iterator

// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/iteration-statements#the-foreach-statement
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/statements#code-try-48
// https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1?view=net-10.0
// https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerator-1?view=net-10.0

// https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/building-software/iterators
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield

using Lecture9Iterator;


IList<int> list = [1, 2, 3];
foreach (int item in list) {
	Console.WriteLine(item);
}

IEnumerator<int> enumerator = list.GetEnumerator();
while (enumerator.MoveNext()) {
	int item = enumerator.Current;
	Console.WriteLine(item.ToString());
}

Console.WriteLine();


MyList<int> myList = new();
myList.InsertFirst(1);
myList.InsertFirst(2);
myList.InsertFirst(3);

Console.WriteLine("Iterating over myList using foreach:");
foreach (int item in myList) {
	Console.WriteLine($"in foreach: {item}");
}

Console.WriteLine();

Console.WriteLine("Iterating over myList using enumerator:");
IEnumerator<int> myEnumerator = myList.GetEnumerator();
Console.WriteLine("Calling MoveNext:");
bool hasNext = myEnumerator.MoveNext();
while (hasNext) {
	int item = myEnumerator.Current;
	Console.WriteLine($"in while: {item}");

	Console.WriteLine("Calling MoveNext:");
	hasNext = myEnumerator.MoveNext();
}

Console.WriteLine();


Console.WriteLine("Getting myList.Values:");
IEnumerable<int> myValues = myList.Values;

Console.WriteLine("Iterating over myList.Values using foreach:");
foreach (int item in myValues) {
	Console.WriteLine($"in foreach: {item}");
}

Console.WriteLine();

Console.WriteLine("Iterating over myList.Values using enumerator:");
IEnumerator<int> myValuesEnumerator = myList.Values.GetEnumerator();

Console.WriteLine("Calling MoveNext:");
bool valuesHasNext = myValuesEnumerator.MoveNext();
while (valuesHasNext) {
	int item = myValuesEnumerator.Current;
	Console.WriteLine($"in while: {item}");

	Console.WriteLine("Calling MoveNext:");
	valuesHasNext = myValuesEnumerator.MoveNext();
}

Console.WriteLine();


// (((3 * 9) + 15) - (13 / 4))
Expression expression = new Subtraction(
	new Addition(
		new Multiplication(new Value(3), new Value(9)),
		new Value(15)
	),
	new Division(new Value(13), new Value(4))
);

Console.WriteLine($"(((3 * 9) + 15) - (13 / 4)) = {expression.Evaluate()}");
foreach (Expression expr in expression) {
	Console.Write($"{expr} ");
}
Console.WriteLine();

foreach (int val in expression.Values) {
	Console.Write($"{val} ");
}
Console.WriteLine();
