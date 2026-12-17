namespace Lecture12Memory.Forms;


partial class TransactionList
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
		dataGridView1 = new DataGridView();
		Date = new DataGridViewTextBoxColumn();
		Amount = new DataGridViewTextBoxColumn();
		Category = new DataGridViewComboBoxColumn();
		Description = new DataGridViewTextBoxColumn();
		Total = new DataGridViewTextBoxColumn();
		Delete = new DataGridViewButtonColumn();
		((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
		SuspendLayout();
		// 
		// dataGridView1
		// 
		dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Date, Amount, Category, Description, Total, Delete });
		dataGridView1.Dock = DockStyle.Fill;
		dataGridView1.Location = new Point(0, 0);
		dataGridView1.Name = "dataGridView1";
		dataGridView1.Size = new Size(800, 450);
		dataGridView1.TabIndex = 0;
		dataGridView1.CellContentClick += dataGridView1_CellContentClick;
		// 
		// Date
		// 
		Date.HeaderText = "Date";
		Date.Name = "Date";
		Date.SortMode = DataGridViewColumnSortMode.Programmatic;
		// 
		// Amount
		// 
		Amount.HeaderText = "Amount";
		Amount.Name = "Amount";
		// 
		// Category
		// 
		Category.HeaderText = "Category";
		Category.Name = "Category";
		Category.Resizable = DataGridViewTriState.True;
		Category.SortMode = DataGridViewColumnSortMode.Automatic;
		// 
		// Description
		// 
		Description.HeaderText = "Description";
		Description.Name = "Description";
		// 
		// Total
		// 
		Total.HeaderText = "Total";
		Total.Name = "Total";
		Total.ReadOnly = true;
		// 
		// Delete
		// 
		Delete.HeaderText = "Delete";
		Delete.Name = "Delete";
		Delete.Text = "Delete";
		// 
		// TransactionList
		// 
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(800, 450);
		Controls.Add(dataGridView1);
		Name = "TransactionList";
		Text = "TransactionList";
		((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
		ResumeLayout(false);
	}

	#endregion

	private DataGridView dataGridView1;
	private DataGridViewTextBoxColumn Date;
	private DataGridViewTextBoxColumn Amount;
	private DataGridViewComboBoxColumn Category;
	private DataGridViewTextBoxColumn Description;
	private DataGridViewTextBoxColumn Total;
	private DataGridViewButtonColumn Delete;
}