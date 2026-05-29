using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GDRomExplorer.Forms;
using GDRomExplorer.Resources;
using SEGATools.Audio;
using SEGATools.DiscFileSystem;
using SEGATools.VirtualFile;

namespace GDRomExplorer.UserControls;

public class GDDAConverterTool : Component
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	public string InitialDirectory;

	private IWin32Window owner;

	private Raw2WavConverter raw2wavConverter;

	private IContainer components;

	private OpenFileDialog openFileDialog;

	private SaveFileDialog saveFileDialog;

	private FolderBrowserDialog folderBrowserDialog;

	public GDDAConverterTool()
	{
		InitializeComponent();
		InitializeDialogs();
		raw2wavConverter = new Raw2WavConverter();
	}

	public GDDAConverterTool(IContainer container)
	{
		container.Add(this);
		InitializeComponent();
		InitializeDialogs();
		raw2wavConverter = new Raw2WavConverter(container);
	}

	public void OpenAndConvertGDDAFiles(IWin32Window owner, AudioConversionSettings AudioConversionSettings)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		this.owner = owner;
		UpdateInitialDirectory(InitialDirectory);
		if ((int)AskUserForInputFiles(out var inputFiles) == 1 && (int)AskUserForSaveLocation(inputFiles, out var outputLocation) == 1)
		{
			StartAudioConversion(inputFiles, outputLocation, AudioConversionSettings);
		}
	}

	public void ConvertGDDATracks(IDiscTrack AudioTrack, AudioConversionSettings AudioConversionSettings)
	{
		List<IDiscTrack> list = new List<IDiscTrack>();
		list.Add(AudioTrack);
		ConvertGDDATracks(list, AudioConversionSettings);
	}

	public void ConvertGDDATracks(IList<IDiscTrack> AudioTracks, AudioConversionSettings AudioConversionSettings)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		CheckTrackListIsValid(AudioTracks);
		UpdateInitialDirectory(InitialDirectory);
		if (AudioTracks.Count == 0)
		{
			ShowNoTrackWarning();
			return;
		}
		IList<IVirtualFile> list = ((IEnumerable<IDiscTrack>)AudioTracks).Select((Func<IDiscTrack, IVirtualFile>)((IDiscTrack track) => track)).ToList();
		if ((int)AskUserForSaveLocation(list, out var outputLocation) == 1)
		{
			StartAudioConversion(list, outputLocation, AudioConversionSettings);
		}
	}

	private void StartAudioConversion(IList<IVirtualFile> files, string outputPath, AudioConversionSettings AudioConversionSettings)
	{
		Guid guid = Guid.NewGuid();
		raw2wavConverter.AudioConversionSettings = AudioConversionSettings;
		FormProcess.createForRawToWavConverter(raw2wavConverter, guid);
		raw2wavConverter.ConvertAsync(files, outputPath, guid);
	}

	private void InitializeDialogs()
	{
		((FileDialog)openFileDialog).Title = Strings.OfdConvertGddaTitle;
		((FileDialog)openFileDialog).Filter = Strings.OfdConvertGddaFilter;
		((FileDialog)saveFileDialog).Title = Strings.SfdCddaTitle;
		((FileDialog)saveFileDialog).Filter = Strings.SfdCddaFilter;
		folderBrowserDialog.Description = Strings.FbdConvertGddaTitle;
		folderBrowserDialog.RootFolder = Environment.SpecialFolder.Desktop;
	}

	private void UpdateInitialDirectory(string newInitialDirectory)
	{
		((FileDialog)openFileDialog).InitialDirectory = newInitialDirectory;
		((FileDialog)saveFileDialog).InitialDirectory = newInitialDirectory;
		folderBrowserDialog.SelectedPath = newInitialDirectory;
	}

	private DialogResult AskUserForInputFiles(out IList<IVirtualFile> inputFiles)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		inputFiles = null;
		if ((int)((CommonDialog)openFileDialog).ShowDialog(owner) == 1)
		{
			inputFiles = ((IEnumerable<string>)((FileDialog)openFileDialog).FileNames).Select((Func<string, IVirtualFile>)((string inputFilename) => VirtualFileFactory.createVirtualFile(inputFilename))).ToList();
			((FileDialog)openFileDialog).InitialDirectory = Path.GetDirectoryName(((FileDialog)openFileDialog).FileName);
			((FileDialog)openFileDialog).FileName = Path.GetFileName(((FileDialog)openFileDialog).FileName);
			return (DialogResult)1;
		}
		return (DialogResult)2;
	}

	private DialogResult AskUserForSaveLocation(IList<IVirtualFile> AudioTracks, out string outputLocation)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		outputLocation = null;
		if (AudioTracks.Count == 1)
		{
			if ((int)AskUserForSaveFileLocation(AudioTracks[0], out outputLocation) != 1)
			{
				return (DialogResult)2;
			}
		}
		else if ((int)AskUserForSaveDirectoryLocation(out outputLocation) != 1)
		{
			return (DialogResult)2;
		}
		return (DialogResult)1;
	}

	private DialogResult AskUserForSaveFileLocation(IVirtualFile suggestedFileName, out string outputPath)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		outputPath = null;
		((FileDialog)saveFileDialog).FileName = Path.GetFileNameWithoutExtension(suggestedFileName.VirtualName);
		if ((int)((CommonDialog)saveFileDialog).ShowDialog(owner) == 1)
		{
			outputPath = ((FileDialog)saveFileDialog).FileName;
			UpdateInitialDirectory(Path.GetDirectoryName(outputPath));
			((FileDialog)saveFileDialog).FileName = Path.GetFileName(outputPath);
			return (DialogResult)1;
		}
		return (DialogResult)2;
	}

	private DialogResult AskUserForSaveDirectoryLocation(out string outputDirectory)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		outputDirectory = null;
		if ((int)((CommonDialog)folderBrowserDialog).ShowDialog(owner) == 1)
		{
			outputDirectory = folderBrowserDialog.SelectedPath;
			UpdateInitialDirectory(outputDirectory);
			return (DialogResult)1;
		}
		return (DialogResult)2;
	}

	private void CheckTrackListIsValid(IList<IDiscTrack> tracks)
	{
		if (tracks == null)
		{
			throw new ArgumentNullException();
		}
		foreach (IDiscTrack track in tracks)
		{
			if (track.TrackData != 0)
			{
				logger.ErrorFormat("轨道{0}不是音轨!", track);
				throw new ArgumentException("必须是音轨");
			}
		}
	}

	private void ShowNoTrackWarning()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		logger.Warn("没有要转换的音轨!");
		MessageBox.Show(owner, Strings.MsgBoxAudioConverterNoTrackWarning, Strings.MsgBoxAudioConverterTitle, (MessageBoxButtons)0, (MessageBoxIcon)48);
		AppStatus.NotifyNewAppStatus(Strings.MsgBoxAudioConverterNoTrackWarning);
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
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		openFileDialog = new OpenFileDialog();
		saveFileDialog = new SaveFileDialog();
		folderBrowserDialog = new FolderBrowserDialog();
		openFileDialog.Multiselect = true;
	}
}
