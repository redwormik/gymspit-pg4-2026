namespace Lecture12Memory.Model;


public class Transaction(
	Guid id,
	Category? category,
	decimal amount,
	DateTime date,
	string description
)
{
	public Guid Id { get; } = id;

	public Category? Category { get; } = category;

	public decimal Amount { get; } = amount;

	public DateTime Date { get; } = date;

	public string Description { get; } = description;
}
