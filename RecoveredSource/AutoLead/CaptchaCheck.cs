using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoLead;

public class CaptchaCheck : Form
{
	public Bitmap bm;

	public string captcha;

	private IContainer components = null;

	private PictureBox pictureBox1;

	private TextBox textBox1;

	private Button button1;

	public CaptchaCheck()
	{
		InitializeComponent();
	}

	private void CaptchaCheck_Load(object sender, EventArgs e)
	{
		pictureBox1.Image = bm;
		textBox1.Text = captcha;
	}

	private void button1_Click(object sender, EventArgs e)
	{
		captcha = textBox1.Text;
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

	private void InitializeComponent()
	{
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.button1 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.pictureBox1.Location = new System.Drawing.Point(7, 7);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(275, 120);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox1.TabIndex = 0;
		this.pictureBox1.TabStop = false;
		this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBox1.Location = new System.Drawing.Point(7, 133);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(275, 38);
		this.textBox1.TabIndex = 1;
		this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.button1.Location = new System.Drawing.Point(76, 177);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(134, 44);
		this.button1.TabIndex = 2;
		this.button1.Text = "Accept";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		base.ClientSize = new System.Drawing.Size(288, 233);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.textBox1);
		base.Controls.Add(this.pictureBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.Name = "CaptchaCheck";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "CaptchaCheck";
		base.Load += new System.EventHandler(CaptchaCheck_Load);
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
