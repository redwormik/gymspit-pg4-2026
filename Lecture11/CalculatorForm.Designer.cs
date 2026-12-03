namespace Lecture11
{
	partial class CalculatorForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			resultPanel = new Panel();
			result = new TextBox();
			numberButton1 = new Button();
			numberButton2 = new Button();
			numberButton3 = new Button();
			numberButton4 = new Button();
			numberButton5 = new Button();
			numberButton6 = new Button();
			numberButton7 = new Button();
			numberButton8 = new Button();
			numberButton9 = new Button();
			numberButton0 = new Button();
			resultButton = new Button();
			addButton = new Button();
			subtractButton = new Button();
			multiplyButton = new Button();
			divideButton = new Button();
			clearButton = new Button();
			resultPanel.SuspendLayout();
			SuspendLayout();
			// 
			// resultPanel
			// 
			resultPanel.Controls.Add(result);
			resultPanel.Dock = DockStyle.Top;
			resultPanel.Location = new Point(0, 0);
			resultPanel.Name = "resultPanel";
			resultPanel.Padding = new Padding(3);
			resultPanel.Size = new Size(338, 56);
			resultPanel.TabIndex = 1;
			// 
			// result
			// 
			result.Dock = DockStyle.Top;
			result.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 238);
			result.Location = new Point(3, 3);
			result.Name = "result";
			result.ReadOnly = true;
			result.Size = new Size(332, 50);
			result.TabIndex = 0;
			result.TextAlign = HorizontalAlignment.Right;
			// 
			// numberButton1
			// 
			numberButton1.Location = new Point(93, 120);
			numberButton1.Name = "numberButton1";
			numberButton1.Size = new Size(75, 23);
			numberButton1.TabIndex = 2;
			numberButton1.Text = "1";
			numberButton1.UseVisualStyleBackColor = true;
			numberButton1.Click += numberButton_Click;
			// 
			// numberButton2
			// 
			numberButton2.Location = new Point(174, 120);
			numberButton2.Name = "numberButton2";
			numberButton2.Size = new Size(75, 23);
			numberButton2.TabIndex = 3;
			numberButton2.Text = "2";
			numberButton2.UseVisualStyleBackColor = true;
			numberButton2.Click += numberButton_Click;
			// 
			// numberButton3
			// 
			numberButton3.Location = new Point(255, 120);
			numberButton3.Name = "numberButton3";
			numberButton3.Size = new Size(75, 23);
			numberButton3.TabIndex = 4;
			numberButton3.Text = "3";
			numberButton3.UseVisualStyleBackColor = true;
			numberButton3.Click += numberButton_Click;
			// 
			// numberButton4
			// 
			numberButton4.Location = new Point(93, 91);
			numberButton4.Name = "numberButton4";
			numberButton4.Size = new Size(75, 23);
			numberButton4.TabIndex = 5;
			numberButton4.Text = "4";
			numberButton4.UseVisualStyleBackColor = true;
			numberButton4.Click += numberButton_Click;
			// 
			// numberButton5
			// 
			numberButton5.Location = new Point(174, 91);
			numberButton5.Name = "numberButton5";
			numberButton5.Size = new Size(75, 23);
			numberButton5.TabIndex = 6;
			numberButton5.Text = "5";
			numberButton5.UseVisualStyleBackColor = true;
			numberButton5.Click += numberButton_Click;
			// 
			// numberButton6
			// 
			numberButton6.Location = new Point(255, 91);
			numberButton6.Name = "numberButton6";
			numberButton6.Size = new Size(75, 23);
			numberButton6.TabIndex = 7;
			numberButton6.Text = "6";
			numberButton6.UseVisualStyleBackColor = true;
			numberButton6.Click += numberButton_Click;
			// 
			// numberButton7
			// 
			numberButton7.Location = new Point(93, 62);
			numberButton7.Name = "numberButton7";
			numberButton7.Size = new Size(75, 23);
			numberButton7.TabIndex = 8;
			numberButton7.Text = "7";
			numberButton7.UseVisualStyleBackColor = true;
			numberButton7.Click += numberButton_Click;
			// 
			// numberButton8
			// 
			numberButton8.Location = new Point(174, 62);
			numberButton8.Name = "numberButton8";
			numberButton8.Size = new Size(75, 23);
			numberButton8.TabIndex = 9;
			numberButton8.Text = "8";
			numberButton8.UseVisualStyleBackColor = true;
			numberButton8.Click += numberButton_Click;
			// 
			// numberButton9
			// 
			numberButton9.Location = new Point(255, 62);
			numberButton9.Name = "numberButton9";
			numberButton9.Size = new Size(75, 23);
			numberButton9.TabIndex = 10;
			numberButton9.Text = "9";
			numberButton9.UseVisualStyleBackColor = true;
			numberButton9.Click += numberButton_Click;
			// 
			// numberButton0
			// 
			numberButton0.Location = new Point(174, 149);
			numberButton0.Name = "numberButton0";
			numberButton0.Size = new Size(75, 23);
			numberButton0.TabIndex = 11;
			numberButton0.Text = "0";
			numberButton0.UseVisualStyleBackColor = true;
			numberButton0.Click += numberButton0_Click;
			// 
			// resultButton
			// 
			resultButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			resultButton.Location = new Point(255, 149);
			resultButton.Name = "resultButton";
			resultButton.Size = new Size(75, 23);
			resultButton.TabIndex = 12;
			resultButton.Text = "=";
			resultButton.UseVisualStyleBackColor = true;
			resultButton.Click += resultButton_Click;
			// 
			// addButton
			// 
			addButton.Location = new Point(12, 62);
			addButton.Name = "addButton";
			addButton.Size = new Size(75, 23);
			addButton.TabIndex = 13;
			addButton.Text = "+";
			addButton.UseVisualStyleBackColor = true;
			addButton.Click += operationButton_Click;
			// 
			// subtractButton
			// 
			subtractButton.Location = new Point(12, 91);
			subtractButton.Name = "subtractButton";
			subtractButton.Size = new Size(75, 23);
			subtractButton.TabIndex = 14;
			subtractButton.Text = "-";
			subtractButton.UseVisualStyleBackColor = true;
			subtractButton.Click += operationButton_Click;
			// 
			// multiplyButton
			// 
			multiplyButton.Location = new Point(12, 120);
			multiplyButton.Name = "multiplyButton";
			multiplyButton.Size = new Size(75, 23);
			multiplyButton.TabIndex = 15;
			multiplyButton.Text = "*";
			multiplyButton.UseVisualStyleBackColor = true;
			multiplyButton.Click += operationButton_Click;
			// 
			// divideButton
			// 
			divideButton.Location = new Point(12, 149);
			divideButton.Name = "divideButton";
			divideButton.Size = new Size(75, 23);
			divideButton.TabIndex = 16;
			divideButton.Text = "/";
			divideButton.UseVisualStyleBackColor = true;
			divideButton.Click += operationButton_Click;
			// 
			// clearButton
			// 
			clearButton.Location = new Point(93, 149);
			clearButton.Name = "clearButton";
			clearButton.Size = new Size(75, 23);
			clearButton.TabIndex = 17;
			clearButton.Text = "C";
			clearButton.UseVisualStyleBackColor = true;
			clearButton.Click += clearButton_Click;
			// 
			// CalculatorForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(338, 188);
			Controls.Add(clearButton);
			Controls.Add(divideButton);
			Controls.Add(multiplyButton);
			Controls.Add(subtractButton);
			Controls.Add(addButton);
			Controls.Add(resultButton);
			Controls.Add(numberButton0);
			Controls.Add(numberButton9);
			Controls.Add(numberButton8);
			Controls.Add(numberButton7);
			Controls.Add(numberButton6);
			Controls.Add(numberButton5);
			Controls.Add(numberButton4);
			Controls.Add(numberButton3);
			Controls.Add(numberButton2);
			Controls.Add(numberButton1);
			Controls.Add(resultPanel);
			Name = "CalculatorForm";
			Text = "CalculatorForm";
			resultPanel.ResumeLayout(false);
			resultPanel.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private Button numberButton0;
		private Button numberButton1;
		private Button numberButton2;
		private Button numberButton3;
		private Button numberButton4;
		private Button numberButton5;
		private Button numberButton6;
		private Button numberButton7;
		private Button numberButton8;
		private Button numberButton9;
		private Button addButton;
		private Button subtractButton;
		private Button multiplyButton;
		private Button divideButton;
		private Button resultButton;
		private Panel resultPanel;
		private TextBox result;
		private Button clearButton;
	}
}