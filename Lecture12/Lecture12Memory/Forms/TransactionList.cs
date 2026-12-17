namespace Lecture12Memory.Forms;

using Lecture12Memory.Model;
using System.Windows.Forms;


public partial class TransactionList : Form
{
	private readonly TransactionManager transactionManager;


	public TransactionList(TransactionManager transactionManager)
	{
		this.transactionManager = transactionManager;

		InitializeComponent();
	}
}
