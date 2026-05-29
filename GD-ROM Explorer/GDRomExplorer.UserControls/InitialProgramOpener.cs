using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using GDRomExplorer.Forms;
using GDRomExplorer.Resources;
using SEGATools.Binary;
using SEGATools.Scanner;
using SEGATools.Security;
using SEGATools.VirtualFile;

namespace GDRomExplorer.UserControls;

public class InitialProgramOpener : Component
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private IWin32Window owner;

	private FormLoading formLoading;

	private IContainer components;

	private BackgroundWorker backgroundWorker;

	private OpenFileDialog openFileDialogForInitialProgram;

	public InitialProgramOpener()
	{
		InitializeComponent();
		Initialize();
	}

	private void Initialize()
	{
		((FileDialog)openFileDialogForInitialProgram).Title = Strings.OfdInitialProgramTitle;
		((FileDialog)openFileDialogForInitialProgram).Filter = Strings.OfdInitialProgramFilter;
		backgroundWorker.DoWork += bwOpenInitialProgramFile_DoWork;
		backgroundWorker.RunWorkerCompleted += bwOpenInitialProgramFile_RunWorkerCompleted;
	}

	public void OpenAndViewInitialProgram(IWin32Window owner)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		this.owner = owner;
		if ((int)((CommonDialog)openFileDialogForInitialProgram).ShowDialog(owner) != 1)
		{
			return;
		}
		backgroundWorker.RunWorkerAsync(VirtualFileFactory.createVirtualFile(((FileDialog)openFileDialogForInitialProgram).FileName));
		FormLoading formLoading = (this.formLoading = new FormLoading(Strings.InitialProgramLoadingTitle, Strings.InitialProgramLoadingMessage));
		try
		{
			((Form)this.formLoading).ShowDialog(owner);
		}
		finally
		{
			((IDisposable)formLoading)?.Dispose();
		}
	}

	private void bwOpenInitialProgramFile_DoWork(object sender, DoWorkEventArgs e)
	{
		IVirtualFile virtualFile = (IVirtualFile)e.Argument;
		InitialProgram initialProgram;
		using (Stream stream = virtualFile.FileInputStream)
		{
			byte[] array = new byte[InitialProgramConverter.INITIAL_PROGRAM_SIZE];
			stream.Read(array, 0, array.Length);
			initialProgram = InitialProgramConverter.ToInitialProgram(array, 0);
		}
		List<SEGALibrary> libraries;
		using (FileScanner fileScanner = new FileScanner())
		{
			IVirtualFile file = VirtualFileFactory.createVirtualFile(initialProgram.Stream, virtualFile.OriginalFileName);
			libraries = fileScanner.ScanFile(file, FileScannerPattern.aPatternForSEGALibraries(), new FileScannerResultConverterForSEGALibrary());
		}
		e.Result = InitialProgramExtended.create(initialProgram, libraries);
	}

	private void bwOpenInitialProgramFile_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (!((Control)formLoading).IsDisposed)
		{
			((Component)(object)formLoading).Dispose();
		}
		if (e.Error != null)
		{
			string text = string.Format(Strings.MsgBoxInitialProgramOpenerErrorWithFormat, e.Error.Message);
			logger.ErrorFormat("无法打开ip:{0}", e.Error);
			MessageBox.Show(owner, text, Strings.MsgBoxInitialProgramOpenerTitle, (MessageBoxButtons)0, (MessageBoxIcon)16);
			AppStatus.NotifyNewAppStatus(text);
			return;
		}
		string fileName = ((FileDialog)openFileDialogForInitialProgram).FileName;
		((FileDialog)openFileDialogForInitialProgram).FileName = Path.GetFileName(fileName);
		string message = string.Format(Strings.MsgBoxInitialProgramOpenerSuccessWithFormat, fileName);
		logger.InfoFormat("文件{0}已成功打开", fileName);
		AppStatus.NotifyNewAppStatus(message);
		InitialProgramExtended ip = (InitialProgramExtended)e.Result;
		FormInitialProgram formInitialProgram = new FormInitialProgram(ip, Path.GetDirectoryName(fileName));
		try
		{
			((Form)formInitialProgram).ShowDialog(owner);
		}
		finally
		{
			((IDisposable)formInitialProgram)?.Dispose();
		}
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
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		backgroundWorker = new BackgroundWorker();
		openFileDialogForInitialProgram = new OpenFileDialog();
		openFileDialogForInitialProgram.Multiselect = true;
	}
}
