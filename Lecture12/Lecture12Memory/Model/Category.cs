namespace Lecture12Memory.Model;


public class Category(Guid id, string name)
{
	public Guid Id { get; } = id;

	public string Name { get; } = name;
}
