using Lecture12Memory.Forms;
using Lecture12Memory.Model;

namespace Lecture12Memory;


internal static class Program
{
	/// <summary>
	///  The main entry point for the application.
	/// </summary>
	[STAThread]
	static void Main()
	{
		TransactionManager transactionManager = new();

		// To customize application configuration such as set high DPI settings or default font,
		// see https://aka.ms/applicationconfiguration.
		ApplicationConfiguration.Initialize();
		Application.Run(new TransactionList(transactionManager));
	}
}