using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoLead;

public class InputDialog : Form
{
	private string input;

	private IContainer components = null;

	private TextBox tbInput;

	private Label lbName;

	private Button btnCancel;

	private Button btnOK;

	public InputDialog()
	{
		InitializeComponent();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		input = tbInput.Text;
		base.DialogResult = DialogResult.OK;
		Close();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	public string getInput()
	{
		return tbInput.Text;
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutoLead.InputDialog));
		this.tbInput = new System.Windows.Forms.TextBox();
		this.lbName = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnOK = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.tbInput.Location = new System.Drawing.Point(24, 45);
		this.tbInput.Name = "tbInput";
		this.tbInput.Size = new System.Drawing.Size(209, 20);
		this.tbInput.TabIndex = 0;
		this.lbName.AutoSize = true;
		this.lbName.Location = new System.Drawing.Point(24, 26);
		this.lbName.Name = "lbName";
		this.lbName.Size = new System.Drawing.Size(34, 13);
		this.lbName.TabIndex = 1;
		this.lbName.Text = "Input:";
		this.btnCancel.Location = new System.Drawing.Point(157, 72);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.btnOK.Location = new System.Drawing.Point(76, 72);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(75, 23);
		this.btnOK.TabIndex = 3;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(btnOK_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(251, 119);
		base.Controls.Add(this.btnOK);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.lbName);
		base.Controls.Add(this.tbInput);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "InputDialog";
		this.Text = "InputDialog";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void setName(string name)
	{
		lbName.Text = name;
	}

	public static string showInputDialog(string description)
	{
		InputDialog inputDialog = new InputDialog();
		inputDialog.setName(description);
		if (DialogResult.OK != inputDialog.ShowDialog())
		{
			return null;
		}
		return inputDialog.getInput();
	}
}
