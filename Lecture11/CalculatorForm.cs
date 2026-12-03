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
		try {
			result.Text = Evaluate(result.Text).ToString();
		} catch (DivideByZeroException) {
			MessageBox.Show("Cannot divide by zero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			result.Text = "0";
		} catch (FormatException) {
			MessageBox.Show("Invalid expression.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			result.Text = "0";
		}
	}

	private void clearButton_Click(object sender, EventArgs e)
	{
		result.Text = "0";
	}


	private string GetLastNumber(string expression)
	{
		return expression.Split(['+', '-', '*', '/']).Last();
	}


	private int Evaluate(string expression)
	{
		string[] tokens = Regex.Split(expression.TrimEnd(['+', '-', '*', '/']), "(?<=\\d)([-+*/])");

		int result = 0;
		int term = 1;
		bool subtract = false;
		bool divide = false;

		foreach (string token in tokens) {
			switch (token) {
				case "+":
				case "-":
					if (subtract) {
						result -= term;
					} else {
						result += term;
					}

					term = 1;
					subtract = token == "-";
					divide = false;
					break;

				case "*":
				case "/":
					divide = token == "/";
					break;

				default:
					if (divide) {
						term /= int.Parse(token);
					} else {
						term *= int.Parse(token);
					}

					divide = false;
					break;
			}
		}

		result += (subtract ? -1 : 1) * term;
		return result;
	}
}
