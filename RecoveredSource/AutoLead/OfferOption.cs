using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoLead;

public class OfferOption : Form
{
	public delegate void PassControl(bool add, object sender);

	public delegate void updateCombo();

	public bool add;

	public updateCombo UpdateCombo;

	public PassControl passControl;

	private IContainer components = null;

	private Label label1;

	private TextBox textBox1;

	private CheckBox checkBox1;

	private Label label2;

	private TextBox textBox2;

	private Label label3;

	private ComboBox comboBox1;

	private Label label4;

	private Button button1;

	private Button button2;

	private Button button3;

	private Label label5;

	private NumericUpDown numericUpDown1;

	private Label label7;

	private NumericUpDown numericUpDown2;

	private CheckBox checkBox3;

	private NumericUpDown numericUpDown3;

	private Label label9;

	private NumericUpDown numericUpDown4;

	private Label package;

	private Label label6;

	private Label label8;

	private TextBox textBox3;

	private Label label11;

	public OfferOption()
	{
		InitializeComponent();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (textBox1.Text == "")
		{
			MessageBox.Show("Offer name is required!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (textBox2.Text != "")
		{
			if (!Uri.TryCreate(textBox2.Text, UriKind.Absolute, out var result) || (!(result.Scheme == Uri.UriSchemeHttp) && !(result.Scheme == Uri.UriSchemeHttps)))
			{
				MessageBox.Show("Offer URL is invalid!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (comboBox1.SelectedIndex < 0)
			{
				MessageBox.Show("App not selected!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (passControl != null)
			{
				appDetail appDetail2 = comboBox1.SelectedItem as appDetail;
				offerItem sender2 = new offerItem
				{
					appName = comboBox1.Text,
					appID = appDetail2.appID,
					offerEnable = checkBox1.Checked,
					offerName = textBox1.Text,
					offerURL = textBox2.Text,
					offerReferer = "",
					timeSleepBefore = (int)numericUpDown2.Value,
					timeSleepBeforeRandom = true,
					range1 = (int)numericUpDown3.Value,
					range2 = (int)numericUpDown4.Value,
					timeSleep = (int)numericUpDown1.Value
				};
				passControl(add, sender2);
				Hide();
			}
		}
		else
		{
			MessageBox.Show("Offer URL is required!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void button3_Click(object sender, EventArgs e)
	{
		if (UpdateCombo != null)
		{
			UpdateCombo();
		}
	}

	private void checkBox3_CheckedChanged(object sender, EventArgs e)
	{
		if (!checkBox3.Checked)
		{
			numericUpDown2.Enabled = true;
			numericUpDown3.Enabled = false;
			numericUpDown4.Enabled = false;
		}
		else
		{
			numericUpDown2.Enabled = false;
			numericUpDown3.Enabled = true;
			numericUpDown4.Enabled = true;
		}
	}

	public void disableButton3()
	{
		button3.Enabled = false;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutoLead.OfferOption));
		this.label1 = new System.Windows.Forms.Label();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.label2 = new System.Windows.Forms.Label();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.comboBox1 = new System.Windows.Forms.ComboBox();
		this.label4 = new System.Windows.Forms.Label();
		this.button1 = new System.Windows.Forms.Button();
		this.button2 = new System.Windows.Forms.Button();
		this.button3 = new System.Windows.Forms.Button();
		this.label5 = new System.Windows.Forms.Label();
		this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
		this.label7 = new System.Windows.Forms.Label();
		this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
		this.checkBox3 = new System.Windows.Forms.CheckBox();
		this.numericUpDown3 = new System.Windows.Forms.NumericUpDown();
		this.label9 = new System.Windows.Forms.Label();
		this.numericUpDown4 = new System.Windows.Forms.NumericUpDown();
		this.label11 = new System.Windows.Forms.Label();
		this.package = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.textBox3 = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown4).BeginInit();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(12, 16);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(62, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "Offer name:";
		this.textBox1.Location = new System.Drawing.Point(75, 13);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(190, 20);
		this.textBox1.TabIndex = 1;
		this.checkBox1.AutoSize = true;
		this.checkBox1.Location = new System.Drawing.Point(286, 15);
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.Size = new System.Drawing.Size(59, 17);
		this.checkBox1.TabIndex = 2;
		this.checkBox1.Text = "Enable";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(12, 44);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(58, 13);
		this.label2.TabIndex = 3;
		this.label2.Text = "Offer URL:";
		this.textBox2.Location = new System.Drawing.Point(76, 41);
		this.textBox2.Name = "textBox2";
		this.textBox2.Size = new System.Drawing.Size(269, 20);
		this.textBox2.TabIndex = 4;
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(12, 217);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(51, 13);
		this.label3.TabIndex = 5;
		this.label3.Text = "Tên App:";
		this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox1.FormattingEnabled = true;
		this.comboBox1.Location = new System.Drawing.Point(69, 214);
		this.comboBox1.Name = "comboBox1";
		this.comboBox1.Size = new System.Drawing.Size(153, 21);
		this.comboBox1.Sorted = true;
		this.comboBox1.TabIndex = 6;
		this.comboBox1.SelectedIndexChanged += new System.EventHandler(comboBox1_SelectedIndexChanged);
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(12, 255);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(119, 13);
		this.label4.TabIndex = 7;
		this.label4.Text = "Thời gian mở ứng dụng:";
		this.button1.Location = new System.Drawing.Point(69, 293);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(75, 23);
		this.button1.TabIndex = 11;
		this.button1.Text = "OK";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click);
		this.button2.Location = new System.Drawing.Point(193, 293);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(75, 23);
		this.button2.TabIndex = 12;
		this.button2.Text = "Cancel";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(button2_Click);
		this.button3.Location = new System.Drawing.Point(228, 212);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(75, 23);
		this.button3.TabIndex = 13;
		this.button3.Text = "Get List App:";
		this.button3.UseVisualStyleBackColor = true;
		this.button3.Click += new System.EventHandler(button3_Click);
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(208, 255);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(26, 13);
		this.label5.TabIndex = 14;
		this.label5.Text = "Sec";
		this.numericUpDown1.Location = new System.Drawing.Point(147, 253);
		this.numericUpDown1.Maximum = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.numericUpDown1.Name = "numericUpDown1";
		this.numericUpDown1.Size = new System.Drawing.Size(55, 20);
		this.numericUpDown1.TabIndex = 15;
		this.numericUpDown1.Value = new decimal(new int[4] { 30, 0, 0, 0 });
		this.numericUpDown1.ValueChanged += new System.EventHandler(numericUpDown1_ValueChanged);
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(12, 154);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(118, 13);
		this.label7.TabIndex = 17;
		this.label7.Text = "Thời gian mở AppStore:";
		this.label7.Visible = false;
		this.numericUpDown2.Location = new System.Drawing.Point(131, 152);
		this.numericUpDown2.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
		this.numericUpDown2.Name = "numericUpDown2";
		this.numericUpDown2.Size = new System.Drawing.Size(52, 20);
		this.numericUpDown2.TabIndex = 18;
		this.numericUpDown2.Value = new decimal(new int[4] { 30, 0, 0, 0 });
		this.numericUpDown2.Visible = false;
		this.checkBox3.AutoSize = true;
		this.checkBox3.Checked = true;
		this.checkBox3.CheckState = System.Windows.Forms.CheckState.Checked;
		this.checkBox3.Location = new System.Drawing.Point(15, 181);
		this.checkBox3.Name = "checkBox3";
		this.checkBox3.Size = new System.Drawing.Size(110, 17);
		this.checkBox3.TabIndex = 20;
		this.checkBox3.Text = "Ngẫu nhiên mở từ";
		this.checkBox3.UseVisualStyleBackColor = true;
		this.checkBox3.CheckedChanged += new System.EventHandler(checkBox3_CheckedChanged);
		this.numericUpDown3.Location = new System.Drawing.Point(131, 180);
		this.numericUpDown3.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		this.numericUpDown3.Name = "numericUpDown3";
		this.numericUpDown3.Size = new System.Drawing.Size(52, 20);
		this.numericUpDown3.TabIndex = 21;
		this.numericUpDown3.Value = new decimal(new int[4] { 30, 0, 0, 0 });
		this.label9.AutoSize = true;
		this.label9.Location = new System.Drawing.Point(189, 182);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(27, 13);
		this.label9.TabIndex = 22;
		this.label9.Text = "Đến";
		this.numericUpDown4.Location = new System.Drawing.Point(222, 180);
		this.numericUpDown4.Maximum = new decimal(new int[4] { 10000, 0, 0, 0 });
		this.numericUpDown4.Name = "numericUpDown4";
		this.numericUpDown4.Size = new System.Drawing.Size(46, 20);
		this.numericUpDown4.TabIndex = 23;
		this.numericUpDown4.Value = new decimal(new int[4] { 40, 0, 0, 0 });
		this.label11.AutoSize = true;
		this.label11.Location = new System.Drawing.Point(274, 182);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(28, 13);
		this.label11.TabIndex = 25;
		this.label11.Text = "Giây";
		this.package.AutoSize = true;
		this.package.Location = new System.Drawing.Point(72, 238);
		this.package.Name = "package";
		this.package.Size = new System.Drawing.Size(0, 13);
		this.package.TabIndex = 26;
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(190, 154);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(28, 13);
		this.label6.TabIndex = 27;
		this.label6.Text = "Giây";
		this.label6.Visible = false;
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(12, 79);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(45, 13);
		this.label8.TabIndex = 28;
		this.label8.Text = "Referer:";
		this.textBox3.Location = new System.Drawing.Point(76, 76);
		this.textBox3.Multiline = true;
		this.textBox3.Name = "textBox3";
		this.textBox3.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this.textBox3.Size = new System.Drawing.Size(269, 70);
		this.textBox3.TabIndex = 29;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(355, 329);
		base.Controls.Add(this.textBox3);
		base.Controls.Add(this.label8);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.package);
		base.Controls.Add(this.label11);
		base.Controls.Add(this.numericUpDown4);
		base.Controls.Add(this.label9);
		base.Controls.Add(this.numericUpDown3);
		base.Controls.Add(this.checkBox3);
		base.Controls.Add(this.numericUpDown2);
		base.Controls.Add(this.label7);
		base.Controls.Add(this.numericUpDown1);
		base.Controls.Add(this.label5);
		base.Controls.Add(this.button3);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.comboBox1);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.textBox2);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.checkBox1);
		base.Controls.Add(this.textBox1);
		base.Controls.Add(this.label1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "OfferOption";
		this.Text = "OfferOption";
		base.Load += new System.EventHandler(OfferOption_Load);
		((System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown4).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void numericUpDown1_ValueChanged(object sender, EventArgs e)
	{
	}

	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		if (keyData != Keys.Escape)
		{
			return base.ProcessCmdKey(ref msg, keyData);
		}
		Hide();
		return true;
	}

	public void resetFormData()
	{
		add = true;
		checkBox1.Checked = true;
		textBox1.Text = "";
		textBox2.Text = "";
		comboBox1.Text = "";
		checkBox3.Checked = true;
		numericUpDown3.Value = 30m;
		numericUpDown4.Value = 40m;
		numericUpDown2.Value = 30m;
		numericUpDown3.Enabled = true;
		numericUpDown4.Enabled = true;
		numericUpDown1.Value = 30m;
	}

	public void setButton3(bool getting)
	{
		if (!getting)
		{
			button3.Text = "Get list";
			button3.Enabled = true;
		}
		else
		{
			button3.Text = "Getting";
			button3.Enabled = false;
		}
	}

	public void setComboBoxItem(object appList)
	{
		comboBox1.Items.Clear();
		if (appList == null)
		{
			return;
		}
		foreach (appDetail item in (List<appDetail>)appList)
		{
			comboBox1.Items.Add(item);
		}
	}

	public void setFormData(offerItem item)
	{
		add = false;
		checkBox1.Checked = item.offerEnable;
		textBox1.Text = item.offerName;
		textBox2.Text = item.offerURL;
		comboBox1.Text = item.appName;
		textBox3.Text = "";
		checkBox3.Checked = true;
		try
		{
			numericUpDown3.Value = item.range1;
		}
		catch
		{
		}
		try
		{
			numericUpDown4.Value = item.range2;
		}
		catch
		{
		}
		try
		{
			numericUpDown2.Value = item.timeSleepBefore;
		}
		catch
		{
		}
		try
		{
			numericUpDown1.Value = item.timeSleep;
		}
		catch
		{
		}
	}

	private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		appDetail appDetail2 = comboBox1.SelectedItem as appDetail;
		package.Text = appDetail2.appID;
	}

	private void OfferOption_Load(object sender, EventArgs e)
	{
	}
}
