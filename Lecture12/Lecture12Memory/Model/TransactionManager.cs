using System.Collections.ObjectModel;

namespace Lecture12Memory.Model;


public class TransactionManager
{
	private IList<Category> categories = [];

	private IList<Transaction> transactions = [];

	public ReadOnlyCollection<Category> Categories => categories.AsReadOnly();

	public ReadOnlyCollection<Transaction> Transactions => transactions.AsReadOnly();


	public Category CreateCategory(string name)
	{
		Category category = new(Guid.NewGuid(), name);
		categories.Add(category);
		return category;
	}


	public void DeleteCategory(Category category)
	{
		if (transactions.Any(transaction => transaction.Category == category)) {
			throw new InvalidOperationException("Category is in use");
		}

		if (!categories.Remove(category)) {
			throw new InvalidOperationException("Category not found");
		}
	}


	public Transaction CreateTransaction(
		Category? category,
		decimal amount,
		DateTime? date = null,
		string description = ""
	)
	{
		Transaction transaction = new(
			Guid.NewGuid(),
			category,
			amount,
			date ?? DateTime.Today,
			description
		);

		transactions.Add(transaction);

		return transaction;
	}


	public Transaction UpdateTransaction(
		Transaction transaction,
		Category? category,
		decimal amount,
		DateTime? date,
		string description
	)
	{
		int index = transactions.IndexOf(transaction);
		if (index == -1) {
			throw new InvalidOperationException("Transaction not found");
		}

		return transactions[index] = new(
			Guid.NewGuid(),
			category,
			amount,
			date ?? DateTime.Today,
			description
		);
	}


	public void DeleteTransaction(Transaction transaction)
	{
		if (!transactions.Remove(transaction)) {
			throw new InvalidOperationException("Transaction not found");
		}
	}
}
