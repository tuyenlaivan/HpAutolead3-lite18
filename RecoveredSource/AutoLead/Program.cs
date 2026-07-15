using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AutoLead;

internal static class Program
{
	[DllImport("kernel32.dll")]
	private static extern bool AllocConsole();

	[STAThread]
	private static void Main(string[] args)
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		if (args.Count() <= 0)
		{
			Application.Run(new Form1Reg("none"));
		}
		else
		{
			Application.Run(new Form1Reg(args[0]));
		}
	}
}
