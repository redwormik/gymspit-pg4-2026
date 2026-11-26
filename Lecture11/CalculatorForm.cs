using System.Text.RegularExpressions;

namespace Lecture11;


public partial class CalculatorForm : Form
{
	public CalculatorForm()
	{
		InitializeComponent();
		result.Text = "0";
	}


	private void numberButton0_Click(object sender, EventArgs e)
	{
		if (GetLastNumber(result.Text) == "0") {
			return;
		}

		result.Text += (sender as Button)?.Text;
	}


	private void numberButton_Click(object sender, EventArgs e)
	{
		if (GetLastNumber(result.Text) == "0") {
			result.Text = result.Text.Substring(0, result.Text.Length - 1);
		}

		result.Text += (sender as Button)?.Text;
	}


	private void operationButton_Click(object sender, EventArgs e)
	{
		if (result.Text == "") {
			return;
		}

		if (GetLastNumber(result.Text) == "") {
			result.Text = result.Text.Substring(0, result.Text.Length - 1);
		}

		result.Text += (sender as Button)?.Text;
	}

	private void resultButton_Click(object sender, EventArgs e)
	{
		result.Text = Evaluate(result.Text).ToString();
	}


	private string GetLastNumber(string expression)
	{
		return expression.Split().Last();
	}


	private int Evaluate(string expression)
	{
		string[] tokens = Regex.Split(expression.TrimEnd(['+', '-', '*', '/']), "([-+*/])");

		return tokens.Length;
	}
}
