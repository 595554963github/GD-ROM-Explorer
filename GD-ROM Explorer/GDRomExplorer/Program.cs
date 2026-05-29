using System;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using GDRomExplorer.Forms;

namespace GDRomExplorer;

public class Program
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private static string inputImageFile = string.Empty;

	public static string GetProgamArgument()
	{
		return inputImageFile;
	}

	[STAThread]
	private static void Main(string[] args)
	{
		if (args.Length > 0)
		{
			inputImageFile = args[0];
		}
		new Program();
	}

	public Program()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		Application.SetUnhandledExceptionMode((UnhandledExceptionMode)0);
		Application.ThreadException += Application_ThreadException;
		if (LoadAssembly("ImageReader", "ImageReader.AssemblyTest") && LoadAssembly("SEGATools", "SEGATools.AssemblyTest"))
		{
			Application.Run((Form)(object)new GDRomExplorerForm());
		}
	}

	private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
	{
		logger.ErrorFormat("Unhandled exception: {0}", e.Exception);
		MessageBox.Show(e.Exception.ToString(), "Error in Application", (MessageBoxButtons)0, (MessageBoxIcon)16, (MessageBoxDefaultButton)0);
	}

	private static bool LoadAssembly(string assemblyName, string typeName)
	{
		try
		{
			Assembly.Load(assemblyName);
		}
		catch (Exception message)
		{
			logger.Error(message);
			MessageBox.Show(assemblyName + ".dll损坏或丢失!", Application.ProductName + ": Error!", (MessageBoxButtons)0, (MessageBoxIcon)16);
			return false;
		}
		return true;
	}
}
