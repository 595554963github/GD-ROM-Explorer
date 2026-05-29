using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace GDRomExplorer.Resources;

[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
internal class Strings
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("GDRomExplorer.Resources.Strings", typeof(Strings).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string ContextMenuItemConvertAudio => ResourceManager.GetString("ContextMenuItemConvertAudio", resourceCulture);

	internal static string ContextMenuItemConvertGDDA => ResourceManager.GetString("ContextMenuItemConvertGDDA", resourceCulture);

	internal static string ContextMenuItemCreateCUE => ResourceManager.GetString("ContextMenuItemCreateCUE", resourceCulture);

	internal static string ContextMenuItemDecryptAndExtract => ResourceManager.GetString("ContextMenuItemDecryptAndExtract", resourceCulture);

	internal static string ContextMenuItemExportForGDEmu => ResourceManager.GetString("ContextMenuItemExportForGDEmu", resourceCulture);

	internal static string ContextMenuItemExtract => ResourceManager.GetString("ContextMenuItemExtract", resourceCulture);

	internal static string ContextMenuItemExtractContent => ResourceManager.GetString("ContextMenuItemExtractContent", resourceCulture);

	internal static string ContextMenuItemExtractIP => ResourceManager.GetString("ContextMenuItemExtractIP", resourceCulture);

	internal static string ContextMenuItemGenerateSortFile => ResourceManager.GetString("ContextMenuItemGenerateSortFile", resourceCulture);

	internal static string ContextMenuItemViewIP => ResourceManager.GetString("ContextMenuItemViewIP", resourceCulture);

	internal static string ContextMenuItemViewPvd => ResourceManager.GetString("ContextMenuItemViewPvd", resourceCulture);

	internal static string DESDecryptorSubTitle => ResourceManager.GetString("DESDecryptorSubTitle", resourceCulture);

	internal static string DESDecryptorTitle => ResourceManager.GetString("DESDecryptorTitle", resourceCulture);

	internal static string DESDescriptorTypeName => ResourceManager.GetString("DESDescriptorTypeName", resourceCulture);

	internal static string DESEncryptorSubTitle => ResourceManager.GetString("DESEncryptorSubTitle", resourceCulture);

	internal static string DESEncryptorTitle => ResourceManager.GetString("DESEncryptorTitle", resourceCulture);

	internal static string DESEncryptorTypeName => ResourceManager.GetString("DESEncryptorTypeName", resourceCulture);

	internal static string DESKeyFormButtonLabelDecrypt => ResourceManager.GetString("DESKeyFormButtonLabelDecrypt", resourceCulture);

	internal static string DESKeyFormButtonLabelEncrypt => ResourceManager.GetString("DESKeyFormButtonLabelEncrypt", resourceCulture);

	internal static string DESKeyFormButtonLabelExtractAndDecrypt => ResourceManager.GetString("DESKeyFormButtonLabelExtractAndDecrypt", resourceCulture);

	internal static string DiscViewExplorerGroupLabelWithFormat => ResourceManager.GetString("DiscViewExplorerGroupLabelWithFormat", resourceCulture);

	internal static string DiscViewListColumnFileName => ResourceManager.GetString("DiscViewListColumnFileName", resourceCulture);

	internal static string DiscViewListColumnLBA => ResourceManager.GetString("DiscViewListColumnLBA", resourceCulture);

	internal static string DiscViewListColumnModifiedDate => ResourceManager.GetString("DiscViewListColumnModifiedDate", resourceCulture);

	internal static string DiscViewListColumnSize => ResourceManager.GetString("DiscViewListColumnSize", resourceCulture);

	internal static string DiscViewListColumnSizeInBytes => ResourceManager.GetString("DiscViewListColumnSizeInBytes", resourceCulture);

	internal static string DiscViewNoDiscTitle => ResourceManager.GetString("DiscViewNoDiscTitle", resourceCulture);

	internal static string DiscViewOpenerButtonClose => ResourceManager.GetString("DiscViewOpenerButtonClose", resourceCulture);

	internal static string DiscViewOpenerButtonOpen => ResourceManager.GetString("DiscViewOpenerButtonOpen", resourceCulture);

	internal static string DiscViewOpenerButtonToolStripText => ResourceManager.GetString("DiscViewOpenerButtonToolStripText", resourceCulture);

	internal static string DiscViewOpenerFileDialogTitle => ResourceManager.GetString("DiscViewOpenerFileDialogTitle", resourceCulture);

	internal static string DiscViewOpenerImageLoadingMessage => ResourceManager.GetString("DiscViewOpenerImageLoadingMessage", resourceCulture);

	internal static string DiscViewOpenerImageLoadingTitle => ResourceManager.GetString("DiscViewOpenerImageLoadingTitle", resourceCulture);

	internal static string DiscViewOpenerInvalidInitialProgram => ResourceManager.GetString("DiscViewOpenerInvalidInitialProgram", resourceCulture);

	internal static string DiscViewOpenerLabel => ResourceManager.GetString("DiscViewOpenerLabel", resourceCulture);

	internal static string DiscViewOpenerNoFileSystemError => ResourceManager.GetString("DiscViewOpenerNoFileSystemError", resourceCulture);

	internal static string DiscViewOpenerUnknownError => ResourceManager.GetString("DiscViewOpenerUnknownError", resourceCulture);

	internal static string EditDiscMenuItemName => ResourceManager.GetString("EditDiscMenuItemName", resourceCulture);

	internal static string EditSelectionMenuItemName => ResourceManager.GetString("EditSelectionMenuItemName", resourceCulture);

	internal static string FbdConvertGddaTitle => ResourceManager.GetString("FbdConvertGddaTitle", resourceCulture);

	internal static string FbdExtractFilesTitle => ResourceManager.GetString("FbdExtractFilesTitle", resourceCulture);

	internal static string FileExtractorSubTitle => ResourceManager.GetString("FileExtractorSubTitle", resourceCulture);

	internal static string FileExtractorTitle => ResourceManager.GetString("FileExtractorTitle", resourceCulture);

	internal static string FileExtractorTypeName => ResourceManager.GetString("FileExtractorTypeName", resourceCulture);

	internal static string FileScannerSubTitle => ResourceManager.GetString("FileScannerSubTitle", resourceCulture);

	internal static string FileScannerTitle => ResourceManager.GetString("FileScannerTitle", resourceCulture);

	internal static string FileScannerTypeName => ResourceManager.GetString("FileScannerTypeName", resourceCulture);

	internal static string GDEmuExporterBinaryPatcherHint => ResourceManager.GetString("GDEmuExporterBinaryPatcherHint", resourceCulture);

	internal static string GDEmuExporterDiscSectorEncoderHint => ResourceManager.GetString("GDEmuExporterDiscSectorEncoderHint", resourceCulture);

	internal static string GDEmuExporterFileConflictQuestionContent => ResourceManager.GetString("GDEmuExporterFileConflictQuestionContent", resourceCulture);

	internal static string GDEmuExporterFileConflictQuestionTitle => ResourceManager.GetString("GDEmuExporterFileConflictQuestionTitle", resourceCulture);

	internal static string GDEmuExporterSubTitle => ResourceManager.GetString("GDEmuExporterSubTitle", resourceCulture);

	internal static string GDEmuExporterTitle => ResourceManager.GetString("GDEmuExporterTitle", resourceCulture);

	internal static string GDEmuExporterTypeName => ResourceManager.GetString("GDEmuExporterTypeName", resourceCulture);

	internal static string GoToBlogLinkTitle => ResourceManager.GetString("GoToBlogLinkTitle", resourceCulture);

	internal static string InitialProgramLoadingMessage => ResourceManager.GetString("InitialProgramLoadingMessage", resourceCulture);

	internal static string InitialProgramLoadingTitle => ResourceManager.GetString("InitialProgramLoadingTitle", resourceCulture);

	internal static string InvalidDateTimeText => ResourceManager.GetString("InvalidDateTimeText", resourceCulture);

	internal static string MsgBoxAudioConverterError => ResourceManager.GetString("MsgBoxAudioConverterError", resourceCulture);

	internal static string MsgBoxAudioConverterNoTrackWarning => ResourceManager.GetString("MsgBoxAudioConverterNoTrackWarning", resourceCulture);

	internal static string MsgBoxAudioConverterTitle => ResourceManager.GetString("MsgBoxAudioConverterTitle", resourceCulture);

	internal static string MsgBoxCueCreatorError => ResourceManager.GetString("MsgBoxCueCreatorError", resourceCulture);

	internal static string MsgBoxCueCreatorSuccess => ResourceManager.GetString("MsgBoxCueCreatorSuccess", resourceCulture);

	internal static string MsgBoxCueCreatorTitle => ResourceManager.GetString("MsgBoxCueCreatorTitle", resourceCulture);

	internal static string MsgBoxGDEmuSettingsImageMissing => ResourceManager.GetString("MsgBoxGDEmuSettingsImageMissing", resourceCulture);

	internal static string MsgBoxGDEmuSettingsOutputPathMissing => ResourceManager.GetString("MsgBoxGDEmuSettingsOutputPathMissing", resourceCulture);

	internal static string MsgBoxImageOpenerBadFileExtensionErrorWithFormat => ResourceManager.GetString("MsgBoxImageOpenerBadFileExtensionErrorWithFormat", resourceCulture);

	internal static string MsgBoxImageOpenerFileNotFoundErrorWithFormat => ResourceManager.GetString("MsgBoxImageOpenerFileNotFoundErrorWithFormat", resourceCulture);

	internal static string MsgBoxImageOpenerTitle => ResourceManager.GetString("MsgBoxImageOpenerTitle", resourceCulture);

	internal static string MsgBoxInitialProgramExtractionErrorWithFormat => ResourceManager.GetString("MsgBoxInitialProgramExtractionErrorWithFormat", resourceCulture);

	internal static string MsgBoxInitialProgramExtractionSuccessWithFormat => ResourceManager.GetString("MsgBoxInitialProgramExtractionSuccessWithFormat", resourceCulture);

	internal static string MsgBoxInitialProgramExtractionTitle => ResourceManager.GetString("MsgBoxInitialProgramExtractionTitle", resourceCulture);

	internal static string MsgBoxInitialProgramOpenerErrorWithFormat => ResourceManager.GetString("MsgBoxInitialProgramOpenerErrorWithFormat", resourceCulture);

	internal static string MsgBoxInitialProgramOpenerSuccessWithFormat => ResourceManager.GetString("MsgBoxInitialProgramOpenerSuccessWithFormat", resourceCulture);

	internal static string MsgBoxInitialProgramOpenerTitle => ResourceManager.GetString("MsgBoxInitialProgramOpenerTitle", resourceCulture);

	internal static string MsgBoxSortFileCreationError => ResourceManager.GetString("MsgBoxSortFileCreationError", resourceCulture);

	internal static string MsgBoxSortFileCreationSuccess => ResourceManager.GetString("MsgBoxSortFileCreationSuccess", resourceCulture);

	internal static string MsgBoxSortFileCreationTitle => ResourceManager.GetString("MsgBoxSortFileCreationTitle", resourceCulture);

	internal static string MsgBoxToolStripMenuSelectedFiles => ResourceManager.GetString("MsgBoxToolStripMenuSelectedFiles", resourceCulture);

	internal static string NaomiEncryptDecryptToolOfdDecFilter => ResourceManager.GetString("NaomiEncryptDecryptToolOfdDecFilter", resourceCulture);

	internal static string NaomiEncryptDecryptToolOfdDecTitle => ResourceManager.GetString("NaomiEncryptDecryptToolOfdDecTitle", resourceCulture);

	internal static string NaomiEncryptDecryptToolOfdEncFilter => ResourceManager.GetString("NaomiEncryptDecryptToolOfdEncFilter", resourceCulture);

	internal static string NaomiEncryptDecryptToolOfdEncTitle => ResourceManager.GetString("NaomiEncryptDecryptToolOfdEncTitle", resourceCulture);

	internal static string NaomiEncryptDecryptToolSfdDecFilter => ResourceManager.GetString("NaomiEncryptDecryptToolSfdDecFilter", resourceCulture);

	internal static string NaomiEncryptDecryptToolSfdDecTitle => ResourceManager.GetString("NaomiEncryptDecryptToolSfdDecTitle", resourceCulture);

	internal static string NaomiEncryptDecryptToolSfdEncFilter => ResourceManager.GetString("NaomiEncryptDecryptToolSfdEncFilter", resourceCulture);

	internal static string NaomiEncryptDecryptToolSfdEncTitle => ResourceManager.GetString("NaomiEncryptDecryptToolSfdEncTitle", resourceCulture);

	internal static string OfdConvertGddaFilter => ResourceManager.GetString("OfdConvertGddaFilter", resourceCulture);

	internal static string OfdConvertGddaTitle => ResourceManager.GetString("OfdConvertGddaTitle", resourceCulture);

	internal static string OfdInitialProgramFilter => ResourceManager.GetString("OfdInitialProgramFilter", resourceCulture);

	internal static string OfdInitialProgramTitle => ResourceManager.GetString("OfdInitialProgramTitle", resourceCulture);

	internal static string Raw2WavConverterSubTitle => ResourceManager.GetString("Raw2WavConverterSubTitle", resourceCulture);

	internal static string Raw2WavConverterTitle => ResourceManager.GetString("Raw2WavConverterTitle", resourceCulture);

	internal static string Raw2WavConverterTypeName => ResourceManager.GetString("Raw2WavConverterTypeName", resourceCulture);

	internal static string SettingsInfoPathTable => ResourceManager.GetString("SettingsInfoPathTable", resourceCulture);

	internal static string SettingsSaved => ResourceManager.GetString("SettingsSaved", resourceCulture);

	internal static string SfdCddaDefaultFileName => ResourceManager.GetString("SfdCddaDefaultFileName", resourceCulture);

	internal static string SfdCddaFilter => ResourceManager.GetString("SfdCddaFilter", resourceCulture);

	internal static string SfdCddaTitle => ResourceManager.GetString("SfdCddaTitle", resourceCulture);

	internal static string SfdCueSheetFilter => ResourceManager.GetString("SfdCueSheetFilter", resourceCulture);

	internal static string SfdCueSheetTitle => ResourceManager.GetString("SfdCueSheetTitle", resourceCulture);

	internal static string SfdExtractFilter => ResourceManager.GetString("SfdExtractFilter", resourceCulture);

	internal static string SfdExtractTitle => ResourceManager.GetString("SfdExtractTitle", resourceCulture);

	internal static string SfdInitialProgramFilter => ResourceManager.GetString("SfdInitialProgramFilter", resourceCulture);

	internal static string SfdInitialProgramTitle => ResourceManager.GetString("SfdInitialProgramTitle", resourceCulture);

	internal static string SfdSortFileFilter => ResourceManager.GetString("SfdSortFileFilter", resourceCulture);

	internal static string SfdSortFileTitle => ResourceManager.GetString("SfdSortFileTitle", resourceCulture);

	internal static string SortFileOptionsHint => ResourceManager.GetString("SortFileOptionsHint", resourceCulture);

	internal static string StatusLabelImageError => ResourceManager.GetString("StatusLabelImageError", resourceCulture);

	internal static string StatusLabelImageLoaded => ResourceManager.GetString("StatusLabelImageLoaded", resourceCulture);

	internal static string StatusLabelImageNotLoaded => ResourceManager.GetString("StatusLabelImageNotLoaded", resourceCulture);

	internal static string ToolTipDirectories => ResourceManager.GetString("ToolTipDirectories", resourceCulture);

	internal static string ToolTipDirectory => ResourceManager.GetString("ToolTipDirectory", resourceCulture);

	internal static string ToolTipDirectoryContentWithFormat => ResourceManager.GetString("ToolTipDirectoryContentWithFormat", resourceCulture);

	internal static string ToolTipFile => ResourceManager.GetString("ToolTipFile", resourceCulture);

	internal static string ToolTipFiles => ResourceManager.GetString("ToolTipFiles", resourceCulture);

	internal static string ToolTipFileSizeWithFormat => ResourceManager.GetString("ToolTipFileSizeWithFormat", resourceCulture);

	internal static string ToolTipInvalidFileIdentifier => ResourceManager.GetString("ToolTipInvalidFileIdentifier", resourceCulture);

	internal static string ToolTipMainBinaryWithFormat => ResourceManager.GetString("ToolTipMainBinaryWithFormat", resourceCulture);

	internal Strings()
	{
	}
}
