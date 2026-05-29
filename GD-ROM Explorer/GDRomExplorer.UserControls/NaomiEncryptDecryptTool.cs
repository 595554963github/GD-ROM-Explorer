using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using GDRomExplorer.Forms;
using GDRomExplorer.Resources;
using SEGATools.Encrypt;
using SEGATools.VirtualFile;

namespace GDRomExplorer.UserControls;

public class NaomiEncryptDecryptTool : Component
{
	private class InputOutputFilesAndKeyHolder
	{
		public IVirtualFile InputFile;

		public IVirtualFile OutputFile;

		public DESKey DESKey;
	}

	private static readonly Logger.ILog logger = Logger.CreateLog();

	private IWin32Window owner;

	public string InitialDirectory;

	private IContainer components;

	private OpenFileDialog openFileDialog;

	private SaveFileDialog saveFileDialog;

	public NaomiEncryptDecryptTool()
	{
		InitializeComponent();
	}

	public NaomiEncryptDecryptTool(IContainer container)
	{
		container.Add(this);
		InitializeComponent();
	}

	public void OpenAndEncryptNaomiBinary(IWin32Window owner)
	{
		this.owner = owner;
		ChangeFileDialogsForEncryption();
		InputOutputFilesAndKeyHolder inputOutputFilesAndKeyHolder = OpenDialogsForInputAndOutputFiles(isForEncryption: true);
		if (inputOutputFilesAndKeyHolder != null)
		{
			DesEncryptDecryptTool desEncryptDecryptTool = new DesEncryptDecryptTool();
			Guid guid = Guid.NewGuid();
			FormProcess.createForDesEncryptor(desEncryptDecryptTool, guid);
			desEncryptDecryptTool.EncryptAsync(inputOutputFilesAndKeyHolder.InputFile, inputOutputFilesAndKeyHolder.OutputFile, inputOutputFilesAndKeyHolder.DESKey, guid);
		}
	}

	public void OpenAndDecryptNaomiBinary(IWin32Window owner)
	{
		this.owner = owner;
		ChangeFileDialogsForDecryption();
		InputOutputFilesAndKeyHolder inputOutputFilesAndKeyHolder = OpenDialogsForInputAndOutputFiles(isForEncryption: false);
		if (inputOutputFilesAndKeyHolder != null)
		{
			DesEncryptDecryptTool desEncryptDecryptTool = new DesEncryptDecryptTool();
			Guid guid = Guid.NewGuid();
			FormProcess.createForDesDecryptor(desEncryptDecryptTool, guid);
			desEncryptDecryptTool.DecryptAsync(inputOutputFilesAndKeyHolder.InputFile, inputOutputFilesAndKeyHolder.OutputFile, inputOutputFilesAndKeyHolder.DESKey, guid);
		}
	}

	private InputOutputFilesAndKeyHolder OpenDialogsForInputAndOutputFiles(bool isForEncryption)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		if ((int)((CommonDialog)openFileDialog).ShowDialog(owner) != 1)
		{
			return null;
		}
		IVirtualFile inputFile = VirtualFileFactory.createVirtualFile(((FileDialog)openFileDialog).FileName);
		((FileDialog)openFileDialog).InitialDirectory = Path.GetDirectoryName(((FileDialog)openFileDialog).FileName);
		((FileDialog)openFileDialog).FileName = Path.GetFileName(((FileDialog)openFileDialog).FileName);
		FormGetDESKey formGetDESKey = ((!isForEncryption) ? FormGetDESKey.aGetDESKeyFormWithDecryptLabel() : FormGetDESKey.aGetDESKeyFormWithEncryptLabel());
		if ((int)((Form)formGetDESKey).ShowDialog(owner) != 1)
		{
			((Component)(object)formGetDESKey).Dispose();
			return null;
		}
		((Component)(object)formGetDESKey).Dispose();
		DESKey dESKey = formGetDESKey.DESKey;
		((FileDialog)saveFileDialog).FileName = Path.GetFileNameWithoutExtension(((FileDialog)openFileDialog).FileName);
		if ((int)((CommonDialog)saveFileDialog).ShowDialog(owner) != 1)
		{
			return null;
		}
		IVirtualFile outputFile = VirtualFileFactory.createVirtualFile(((FileDialog)saveFileDialog).FileName);
		((FileDialog)saveFileDialog).InitialDirectory = Path.GetDirectoryName(((FileDialog)saveFileDialog).FileName);
		((FileDialog)saveFileDialog).FileName = Path.GetFileName(((FileDialog)saveFileDialog).FileName);
		InputOutputFilesAndKeyHolder inputOutputFilesAndKeyHolder = new InputOutputFilesAndKeyHolder();
		inputOutputFilesAndKeyHolder.InputFile = inputFile;
		inputOutputFilesAndKeyHolder.OutputFile = outputFile;
		inputOutputFilesAndKeyHolder.DESKey = dESKey;
		return inputOutputFilesAndKeyHolder;
	}

	private void ChangeFileDialogsForEncryption()
	{
		((FileDialog)openFileDialog).Title = Strings.NaomiEncryptDecryptToolOfdEncTitle;
		((FileDialog)openFileDialog).Filter = Strings.NaomiEncryptDecryptToolOfdEncFilter;
		((FileDialog)openFileDialog).InitialDirectory = InitialDirectory;
		((FileDialog)saveFileDialog).Title = Strings.NaomiEncryptDecryptToolSfdEncTitle;
		((FileDialog)saveFileDialog).Filter = Strings.NaomiEncryptDecryptToolSfdEncFilter;
		((FileDialog)saveFileDialog).InitialDirectory = InitialDirectory;
	}

	private void ChangeFileDialogsForDecryption()
	{
		((FileDialog)openFileDialog).Title = Strings.NaomiEncryptDecryptToolOfdDecTitle;
		((FileDialog)openFileDialog).Filter = Strings.NaomiEncryptDecryptToolOfdDecFilter;
		((FileDialog)openFileDialog).InitialDirectory = InitialDirectory;
		((FileDialog)saveFileDialog).Title = Strings.NaomiEncryptDecryptToolSfdDecTitle;
		((FileDialog)saveFileDialog).Filter = Strings.NaomiEncryptDecryptToolSfdDecFilter;
		((FileDialog)saveFileDialog).InitialDirectory = InitialDirectory;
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		openFileDialog = new OpenFileDialog();
		saveFileDialog = new SaveFileDialog();
	}
}
