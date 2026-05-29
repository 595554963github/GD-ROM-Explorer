using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GDRomExplorer.DiscView;
using GDRomExplorer.Events;
using GDRomExplorer.Forms;
using GDRomExplorer.Others;
using GDRomExplorer.Resources;
using GDRomExplorer.ShellDataTransfert;
using ImageReader.ISO9660.DirectoryRecords;
using ImageReader.ISO9660.VolumeDescriptors;
using SEGATools.CueSheet;
using SEGATools.Disc;
using SEGATools.DiscFileSystem;
using SEGATools.Encrypt;
using SEGATools.Security;
using SEGATools.SortFile;
using SEGATools.VirtualFile;

namespace GDRomExplorer.UserControls;

public class DiscViewExplorer : UserControl
{
	public sealed class ActionsForEditMenuItem
	{
		public bool AnyAvailable { get; private set; }

		public bool SelectionMenuAvailable { get; private set; }

		public ToolStripItem[] DiscMenuItems { get; private set; }

		public ToolStripItem[] SelectionMenuItems { get; private set; }

		internal ActionsForEditMenuItem(ToolStripItem[] DiscMenuItems, ToolStripItem[] SelectionMenuItems)
		{
			this.DiscMenuItems = DiscMenuItems;
			this.SelectionMenuItems = SelectionMenuItems;
			SelectionMenuAvailable = SelectionMenuItems != null && SelectionMenuItems.Length > 0;
			AnyAvailable = SelectionMenuAvailable || (DiscMenuItems != null && DiscMenuItems.Length > 0);
		}

		internal static ActionsForEditMenuItem NoEditActions()
		{
			return new ActionsForEditMenuItem(null, null);
		}
	}

	private static readonly Logger.ILog logger = Logger.CreateLog();

	private IDiscFileSystem discFileSystem;

	private TreeNode treeNodeInListView;

	private Control lastControlWithFocus;

	private MenuItemFactory menuItemFactory;

	private ContextMenuManager contextMenuManager;

	private UserActions userActions;

	private ToolStripItem[] discMenuItems;

	private DiscSelectionHandlerFactory treeViewSelectionHandlerFactory;

	private DiscSelectionHandlerFactory listViewSelectionHandlerFactory;

	private IContainer components;

	private GroupBox groupBox;

	private SplitContainer splitContainer;

	private TreeView treeView;

	private ListView listView;

	private DiscExtractor discExtractor;

	private SaveFileDialog saveFileDialogForInitialProgram;

	private SaveFileDialog saveFileDialogForExtraction;

	private SaveFileDialog saveFileDialogForCueSheet;

	private SaveFileDialog saveFileDialogForSortFile;

	private FolderBrowserDialog folderBrowserDialogForExtraction;

	private SaveFileDialog saveFileDialogForDesDecrypt;

	private GDDAConverterTool gddaConverterTool;

	private ImageList treeViewImageList;

	private ImageList listViewImageList;

	private ImageList contextMenuImageList;

	public string Title
	{
		get
		{
			return ((Control)groupBox).Text;
		}
		private set
		{
			((Control)groupBox).Text = string.Format(Strings.DiscViewExplorerGroupLabelWithFormat, value);
		}
	}

	public string Filename
	{
		get
		{
			if (discFileSystem != null)
			{
				return discFileSystem.FileName;
			}
			return string.Empty;
		}
	}

	public event EventHandler<EventArgs<ActionsForEditMenuItem>> SelectionChanged;

	public DiscViewExplorer()
	{
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected O, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected O, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected O, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected O, but got Unknown
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected O, but got Unknown
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Expected O, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Expected O, but got Unknown
		InitializeComponent();
		userActions = new UserActions();
		userActions.SetHandler(UserActions.Action.ExportForGDEmu, UserActionExportForGDEmu);
		userActions.SetHandler(UserActions.Action.CreateCueSheet, UserActionCreateCueSheet);
		userActions.SetHandler(UserActions.Action.ShowGDDAConversion, UserActionShowGDDAConversionForm);
		userActions.SetHandler(UserActions.Action.ShowBootSector, UserActionShowBootSector);
		userActions.SetHandler(UserActions.Action.ExtractBootSector, UserActionExtractInitialProgram);
		userActions.SetHandler(UserActions.Action.ExtractItem, UserActionExtractItem);
		userActions.SetHandler(UserActions.Action.CreateSortFile, UserActionGenerateSortFile);
		userActions.SetHandler(UserActions.Action.ShowPrimaryVolumeDescriptor, UserActionShowPrimaryVolumeDescriptor);
		userActions.SetHandler(UserActions.Action.ConvertGDDA, UserActionConvertGDDA);
		userActions.SetHandler(UserActions.Action.DecryptNaomiBinary, UserActionDecryptBinaryFromDisc);
		treeViewSelectionHandlerFactory = new DiscTreeViewSelectionHandlerFactory(this, treeView);
		listViewSelectionHandlerFactory = new DiscListViewSelectionHandlerFactory(this, listView);
		menuItemFactory = new MenuItemFactory(userActions, contextMenuImageList);
		contextMenuManager = new ContextMenuManager(menuItemFactory);
		((Control)this).Resize += DiscViewExplorer_Resize;
		((Control)this).Leave += DiscViewExplorer_Leave;
		listView.Columns.Add(Strings.DiscViewListColumnFileName, -2, (HorizontalAlignment)0);
		listView.Columns.Add(Strings.DiscViewListColumnSize, -2, (HorizontalAlignment)1);
		listView.Columns.Add(Strings.DiscViewListColumnSizeInBytes, -2, (HorizontalAlignment)1);
		listView.Columns.Add(Strings.DiscViewListColumnLBA, -2, (HorizontalAlignment)1);
		listView.Columns.Add(Strings.DiscViewListColumnModifiedDate, -2, (HorizontalAlignment)1);
		((Control)listView).MouseClick += new MouseEventHandler(listView_MouseClick);
		((Control)listView).MouseDoubleClick += new MouseEventHandler(listView_MouseClick);
		((Control)listView).MouseUp += new MouseEventHandler(listView_MouseClick);
		listView.ColumnClick += new ColumnClickEventHandler(listView_ColumnClick);
		((Control)listView).KeyDown += new KeyEventHandler(listView_KeyDown);
		((Control)listView).KeyUp += new KeyEventHandler(listView_KeyUp);
		listView.ItemDrag += new ItemDragEventHandler(DiscViewExplorer_ItemDrag);
		((Control)listView).GotFocus += listView_GotFocus;
		((Control)listView).LostFocus += DiscViewExplorer_Leave;
		ListViewColumnSorter listViewItemSorter = new ListViewColumnSorter
		{
			Order = (SortOrder)1
		};
		listView.ListViewItemSorter = listViewItemSorter;
		treeView.AfterSelect += new TreeViewEventHandler(treeView_AfterSelect);
		((Control)treeView).MouseClick += new MouseEventHandler(treeView_MouseClick);
		((Control)treeView).MouseDoubleClick += new MouseEventHandler(treeView_MouseClick);
		treeView.ItemDrag += new ItemDragEventHandler(DiscViewExplorer_ItemDrag);
		((Control)treeView).GotFocus += treeView_GotFocus;
		((Control)treeView).Leave += DiscViewExplorer_Leave;
		((FileDialog)saveFileDialogForInitialProgram).Title = Strings.SfdInitialProgramTitle;
		((FileDialog)saveFileDialogForInitialProgram).Filter = Strings.SfdInitialProgramFilter;
		((FileDialog)saveFileDialogForExtraction).Title = Strings.SfdExtractTitle;
		((FileDialog)saveFileDialogForExtraction).Filter = Strings.SfdExtractFilter;
		((FileDialog)saveFileDialogForCueSheet).Title = Strings.SfdCueSheetTitle;
		((FileDialog)saveFileDialogForCueSheet).Filter = Strings.SfdCueSheetFilter;
		((FileDialog)saveFileDialogForSortFile).Title = Strings.SfdSortFileTitle;
		((FileDialog)saveFileDialogForSortFile).Filter = Strings.SfdSortFileFilter;
		((FileDialog)saveFileDialogForDesDecrypt).Title = Strings.NaomiEncryptDecryptToolSfdDecTitle;
		((FileDialog)saveFileDialogForDesDecrypt).Filter = Strings.NaomiEncryptDecryptToolSfdDecFilter;
		folderBrowserDialogForExtraction.Description = Strings.FbdExtractFilesTitle;
		folderBrowserDialogForExtraction.RootFolder = Environment.SpecialFolder.Desktop;
	}

	private void DiscViewExplorer_ItemDrag(object sender, ItemDragEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)e.Button != 1048576)
		{
			return;
		}
		if (sender == listView)
		{
			HandleDragAndDropFrom(listView);
			return;
		}
		if (sender != treeView)
		{
			throw new NotSupportedException();
		}
		TreeView val = treeView;
		object item = e.Item;
		((TreeView)val).SelectedNode = (TreeNode)((item is TreeNode) ? item : null);
		HandleDragAndDropFrom(treeView);
	}

	private void DiscViewExplorer_Load(object sender, EventArgs e)
	{
		CloseDisc();
	}

	private void DiscViewExplorer_Resize(object sender, EventArgs e)
	{
		ResizeListView();
	}

	private void DiscViewExplorer_Leave(object sender, EventArgs e)
	{
		contextMenuManager.CloseContextMenuIfAny();
	}

	public void LoadDisc(IDiscFileSystem discFileSystem)
	{
		EnableUIElements();
		this.discFileSystem = discFileSystem;
		discExtractor.DiscFileSystem = discFileSystem;
		Title = discFileSystem.DiscName;
		discMenuItems = menuItemFactory.CreateDiscWithSessionTopMenuItem(discFileSystem);
		UpdateDialogsPath(Path.GetDirectoryName(discFileSystem.FileName));
		TreeNode val = ExplorerTreeNodeFactory.CreateTree(discFileSystem);
		treeView.Nodes.Add(val);
		TreeNode newSelection = FindFileSystemTreeNode(discFileSystem, val);
		UpdateTreeViewSelectedNode(newSelection);
	}

	public void CloseDisc()
	{
		DisableUIElements();
		treeNodeInListView = null;
		discFileSystem = null;
		DisableSelectionAndNotify();
	}

	private TreeNode FindFileSystemTreeNode(IDiscFileSystem disc, TreeNode rootNode)
	{
		TreeNode result = rootNode;
		foreach (IDiscSession item in disc.Sessions.OrderByDescending((IDiscSession session) => session.Index))
		{
			TreeNode[] array = rootNode.Nodes.Find(item.Name, false);
			if (array.Length == 0)
			{
				continue;
			}
			TreeNode val = array[0];
			result = val;
			if (val.FirstNode != null)
			{
				TreeNode firstNode = val.FirstNode;
				if (firstNode.Tag is IDiscTrack { TrackData: TrackModeType.Data } && firstNode.LastNode != null && firstNode.LastNode.Tag is DirectoryRecord)
				{
					result = firstNode.LastNode;
					break;
				}
			}
		}
		return result;
	}

	private void DisableUIElements()
	{
		Title = Strings.DiscViewNoDiscTitle;
		((Control)treeView).Enabled = false;
		treeView.Nodes.Clear();
		((Control)treeView).BackColor = SystemColors.Control;
		((Control)listView).Enabled = false;
		listView.Items.Clear();
		listView.Scrollable = false;
	}

	private void EnableUIElements()
	{
		((Control)treeView).BackColor = SystemColors.Window;
		treeView.Nodes.Clear();
		((Control)treeView).Enabled = true;
		listView.Items.Clear();
		listView.Scrollable = true;
		((Control)listView).Enabled = true;
	}

	private void ShowBootSector(InitialProgramExtended ip)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		FormInitialProgram formInitialProgram = new FormInitialProgram(ip, Path.GetDirectoryName(discFileSystem.FileName));
		try
		{
			((Form)formInitialProgram).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)formInitialProgram)?.Dispose();
		}
	}

	private void ShowPVD(PrimaryVolumeDescriptor PrimVolDesc)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		FormPrimaryVolumeDescriptor formPrimaryVolumeDescriptor = new FormPrimaryVolumeDescriptor(PrimVolDesc);
		try
		{
			((Form)formPrimaryVolumeDescriptor).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)formPrimaryVolumeDescriptor)?.Dispose();
		}
	}

	private void FillListView(DirectoryRecord directoryRecordToRead, TreeNode origin)
	{
		((Control)listView).Cursor = Cursors.AppStarting;
		listView.BeginUpdate();
		listView.Items.Clear();
		ListViewItem focusedItem = null;
		if (!directoryRecordToRead.IsRoot)
		{
			ListViewItem val = ExplorerListItemFactory.CreateParentDirectoryItem(directoryRecordToRead);
			listView.Items.Add(val);
			focusedItem = val;
		}
		ListViewItem[] array = (ListViewItem[])(object)new ListViewItem[directoryRecordToRead.SubDirectories.Count];
		int num = 0;
		foreach (DirectoryRecord subDirectory in directoryRecordToRead.SubDirectories)
		{
			ListViewItem val2 = ExplorerListItemFactory.CreateItem(subDirectory, discFileSystem);
			array[num++] = val2;
			if (origin != null && val2.Tag == origin.Tag)
			{
				focusedItem = val2;
			}
		}
		listView.Items.AddRange(array);
		listView.FocusedItem = focusedItem;
		((Control)listView).Cursor = Cursors.Default;
		listView.EndUpdate();
		ResizeListView();
	}

	private void ConvertGDDA(IDiscTrack discTrack)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		FormAudioConversionSettings formAudioConversionSettings = new FormAudioConversionSettings();
		try
		{
			if ((int)((Form)formAudioConversionSettings).ShowDialog((IWin32Window)(object)this) == 1)
			{
				gddaConverterTool.ConvertGDDATracks(discTrack, formAudioConversionSettings.AudioConversionSettings);
			}
		}
		finally
		{
			((IDisposable)formAudioConversionSettings)?.Dispose();
		}
	}

	private void ExtractAndDecryptFile(DirectoryRecord directoryRecord)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		if (directoryRecord == null || directoryRecord.IsDirectory)
		{
			return;
		}
		FormGetDESKey formGetDESKey = FormGetDESKey.aGetDESKeyFormWithExtractAndDecryptLabel(discFileSystem.NaomiDESKey);
		DESKey dESKey;
		try
		{
			if ((int)((Form)formGetDESKey).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			dESKey = formGetDESKey.DESKey;
		}
		finally
		{
			((IDisposable)formGetDESKey)?.Dispose();
		}
		((FileDialog)saveFileDialogForDesDecrypt).FileName = Path.GetFileNameWithoutExtension(directoryRecord.Name);
		if ((int)((CommonDialog)saveFileDialogForDesDecrypt).ShowDialog((IWin32Window)(object)this) == 1)
		{
			string fileName = ((FileDialog)saveFileDialogForDesDecrypt).FileName;
			UpdateDialogsPath(Path.GetDirectoryName(fileName));
			((FileDialog)saveFileDialogForDesDecrypt).FileName = Path.GetFileNameWithoutExtension(fileName);
			IVirtualFile<DirectoryRecord> inputFile = VirtualFileFactory.createVirtualFile(directoryRecord, discFileSystem);
			IVirtualFile<string> outputFile = VirtualFileFactory.createVirtualFile(fileName);
			DesEncryptDecryptTool desEncryptDecryptTool = new DesEncryptDecryptTool();
			Guid guid = Guid.NewGuid();
			FormProcess.createForDesDecryptor(desEncryptDecryptTool, guid);
			desEncryptDecryptTool.DecryptAsync(inputFile, outputFile, dESKey, guid);
		}
	}

	private void ExtractInitialProgram(InitialProgramExtended initialProgramExtended)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		((FileDialog)saveFileDialogForInitialProgram).FileName = initialProgramExtended.FileName;
		if ((int)((CommonDialog)saveFileDialogForInitialProgram).ShowDialog((IWin32Window)(object)this) != 1)
		{
			return;
		}
		string fileName = ((FileDialog)saveFileDialogForInitialProgram).FileName;
		UpdateDialogsPath(Path.GetDirectoryName(fileName));
		try
		{
			discExtractor.ExtractBootStrap(initialProgramExtended, fileName);
			AppStatus.NotifyNewAppStatus(string.Format(Strings.MsgBoxInitialProgramExtractionSuccessWithFormat, fileName));
		}
		catch (Exception arg)
		{
			logger.ErrorFormat("无法提取引导文件:{0}", arg);
			MessageBox.Show((IWin32Window)(object)this, Strings.MsgBoxInitialProgramExtractionErrorWithFormat, Strings.MsgBoxInitialProgramExtractionTitle, (MessageBoxButtons)0, (MessageBoxIcon)16);
			AppStatus.NotifyNewAppStatus(string.Format(Strings.MsgBoxInitialProgramExtractionErrorWithFormat, fileName));
		}
	}

	private void ExportForGDEmu(IDiscFileSystem discFileSystem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		FormGDEmuExportSettings formGDEmuExportSettings = new FormGDEmuExportSettings(discFileSystem);
		try
		{
			((Form)formGDEmuExportSettings).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)formGDEmuExportSettings)?.Dispose();
		}
	}

	private void CreateCueSheet(IDiscSession discSession)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		string text = $"{discFileSystem.DiscName} ({discSession.Name})";
		((FileDialog)saveFileDialogForCueSheet).FileName = text;
		if ((int)((CommonDialog)saveFileDialogForCueSheet).ShowDialog((IWin32Window)(object)this) != 1)
		{
			return;
		}
		string fileName = ((FileDialog)saveFileDialogForCueSheet).FileName;
		UpdateDialogsPath(Path.GetDirectoryName(fileName));
		((FileDialog)saveFileDialogForCueSheet).FileName = Path.GetFileNameWithoutExtension(fileName);
		try
		{
			CueSheetCreator.CreateFromDiscSession(discSession, fileName, text);
			AppStatus.NotifyNewAppStatus(Strings.MsgBoxCueCreatorSuccess);
		}
		catch (Exception arg)
		{
			logger.ErrorFormat("无法创建排序文件:{0}", arg);
			MessageBox.Show((IWin32Window)(object)this, Strings.MsgBoxCueCreatorError, Strings.MsgBoxCueCreatorTitle, (MessageBoxButtons)0, (MessageBoxIcon)16);
			AppStatus.NotifyNewAppStatus(Strings.MsgBoxCueCreatorError);
		}
	}

	private void CreateSortFile(IDiscSession discSession)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		FormSortFileOptions formSortFileOptions = new FormSortFileOptions();
		string pathPrefix;
		int lowestFileWeight;
		try
		{
			if ((int)((Form)formSortFileOptions).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			pathPrefix = formSortFileOptions.PathPrefix;
			lowestFileWeight = formSortFileOptions.LowestFileWeight;
		}
		finally
		{
			((IDisposable)formSortFileOptions)?.Dispose();
		}
		if (string.IsNullOrEmpty(Path.GetFileName(((FileDialog)saveFileDialogForSortFile).FileName)))
		{
			((FileDialog)saveFileDialogForSortFile).FileName = SortFileCreator.DefaultFileName;
		}
		if ((int)((CommonDialog)saveFileDialogForSortFile).ShowDialog((IWin32Window)(object)this) != 1)
		{
			return;
		}
		string fileName = ((FileDialog)saveFileDialogForSortFile).FileName;
		((FileDialog)saveFileDialogForSortFile).FileName = Path.GetFileNameWithoutExtension(fileName);
		UpdateDialogsPath(Path.GetDirectoryName(fileName));
		try
		{
			SortFileCreator.CreateSortFile(discSession, pathPrefix, lowestFileWeight, fileName);
			AppStatus.NotifyNewAppStatus(Strings.MsgBoxSortFileCreationSuccess);
		}
		catch (Exception arg)
		{
			logger.ErrorFormat("无法创建排序文件:{0}", arg);
			MessageBox.Show((IWin32Window)(object)this, Strings.MsgBoxSortFileCreationError, Strings.MsgBoxSortFileCreationTitle, (MessageBoxButtons)0, (MessageBoxIcon)16);
			AppStatus.NotifyNewAppStatus(Strings.MsgBoxSortFileCreationError);
		}
	}

	private void OpenExtractNodesDialog(List<DirectoryRecord> DirectoryRecords)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (DirectoryRecords == null || DirectoryRecords.Count == 0)
		{
			logger.Debug("没什么可提取的!");
			return;
		}
		string text;
		if (DirectoryRecords.Count == 1 && !DirectoryRecords[0].IsDirectory)
		{
			((FileDialog)saveFileDialogForExtraction).FileName = DirectoryRecords[0].Name;
			if ((int)((CommonDialog)saveFileDialogForExtraction).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			text = ((FileDialog)saveFileDialogForExtraction).FileName;
			UpdateDialogsPath(Path.GetDirectoryName(text));
		}
		else
		{
			if ((int)((CommonDialog)folderBrowserDialogForExtraction).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			text = folderBrowserDialogForExtraction.SelectedPath;
			UpdateDialogsPath(text);
		}
		Guid guid = Guid.NewGuid();
		FormProcess.createForDiscExtractor(discExtractor, guid);
		discExtractor.ExtractPathsAsync(DirectoryRecords, text, guid);
	}

	private void OpenExtractNodesDialogForDiscTrack(IDiscTrack discTrack)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		((FileDialog)saveFileDialogForExtraction).FileName = Path.GetFileName(discTrack.VirtualName);
		if ((int)((CommonDialog)saveFileDialogForExtraction).ShowDialog((IWin32Window)(object)this) == 1)
		{
			string fileName = ((FileDialog)saveFileDialogForExtraction).FileName;
			UpdateDialogsPath(Path.GetDirectoryName(fileName));
			Guid guid = Guid.NewGuid();
			FormProcess.createForDiscExtractor(discExtractor, guid);
			discExtractor.ExtractDiscTracksAsync(discTrack, fileName, guid);
		}
	}

	private void UpdateDialogsPath(string outputPath)
	{
		SaveFileDialog obj = saveFileDialogForInitialProgram;
		SaveFileDialog obj2 = saveFileDialogForExtraction;
		SaveFileDialog obj3 = saveFileDialogForCueSheet;
		SaveFileDialog obj4 = saveFileDialogForSortFile;
		SaveFileDialog obj5 = saveFileDialogForDesDecrypt;
		string text2 = (folderBrowserDialogForExtraction.SelectedPath = outputPath);
		string text4 = (((FileDialog)obj5).InitialDirectory = text2);
		string text6 = (((FileDialog)obj4).InitialDirectory = text4);
		string text8 = (((FileDialog)obj3).InitialDirectory = text6);
		string initialDirectory = (((FileDialog)obj2).InitialDirectory = text8);
		((FileDialog)obj).InitialDirectory = initialDirectory;
	}

	private void ResizeListView()
	{
		((Control)listView).SuspendLayout();
		for (int i = 0; i < listView.Columns.Count; i++)
		{
			listView.Columns[i].Width = -2;
		}
		((Control)listView).ResumeLayout(false);
	}

	private void DisableSelectionAndNotify()
	{
		if (this.SelectionChanged != null)
		{
			EventArgs<ActionsForEditMenuItem> e = new EventArgs<ActionsForEditMenuItem>(ActionsForEditMenuItem.NoEditActions());
			this.SelectionChanged(this, e);
		}
	}

	private void RemoveSelectionAndNotify()
	{
		if (this.SelectionChanged != null)
		{
			ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionDisabledTopMenuItem();
			this.SelectionChanged(this, CreateNewSelectionEvent(newSelectionMenuItems));
		}
	}

	private void NotifySelectionChanged(ToolStripItem[] NewSelectionMenuItems)
	{
		if (this.SelectionChanged != null)
		{
			this.SelectionChanged(this, CreateNewSelectionEvent(NewSelectionMenuItems));
		}
	}

	private EventArgs<ActionsForEditMenuItem> CreateNewSelectionEvent(ToolStripItem[] NewSelectionMenuItems)
	{
		ActionsForEditMenuItem value = new ActionsForEditMenuItem(discMenuItems, NewSelectionMenuItems);
		return new EventArgs<ActionsForEditMenuItem>(value);
	}

	private void UpdateTreeViewSelectedNode(TreeNode newSelection)
	{
		treeView.SelectedNode = newSelection;
		treeView.SelectedNode.EnsureVisible();
		treeView.SelectedNode.Expand();
	}

	private void NagivateUp()
	{
		if (treeNodeInListView.Parent != null && treeNodeInListView.Parent.Tag is DirectoryRecord)
		{
			treeView.SelectedNode = treeNodeInListView.Parent;
		}
	}

	private void NavigateDown()
	{
		if (listView.FocusedItem == null || !(listView.FocusedItem.Tag is DirectoryRecord))
		{
			return;
		}
		DirectoryRecord directoryRecord = listView.FocusedItem.Tag as DirectoryRecord;
		if (!directoryRecord.IsDirectory)
		{
			return;
		}
		if (treeNodeInListView.Tag == listView.FocusedItem.Tag)
		{
			NagivateUp();
			return;
		}
		TreeNode[] array = treeNodeInListView.Nodes.Find(listView.FocusedItem.Name, false);
		if (array.Length == 1)
		{
			ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForTreeView(array[0].Tag);
			NotifySelectionChanged(newSelectionMenuItems);
		}
	}

	private void SelectAllListViewItems()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		foreach (ListViewItem item in listView.Items)
		{
			ListViewItem val = item;
			if (!DirectoryRecord.PARENT_DIRECTORY_NAME.Equals(val.Text))
			{
				val.Selected = true;
			}
		}
	}

	private void UserActionExportForGDEmu(object sender, EventArgs e)
	{
		if (sender is ToolStripItem)
		{
			ToolStripItem val = (ToolStripItem)((sender is ToolStripItem) ? sender : null);
			if (val.Tag is IDiscFileSystem)
			{
				IDiscFileSystem discFileSystem = val.Tag as IDiscFileSystem;
				ExportForGDEmu(discFileSystem);
			}
		}
	}

	private void UserActionCreateCueSheet(object sender, EventArgs e)
	{
		if (sender is ToolStripItem)
		{
			ToolStripItem val = (ToolStripItem)((sender is ToolStripItem) ? sender : null);
			if (val.Tag is IDiscSession)
			{
				IDiscSession discSession = val.Tag as IDiscSession;
				CreateCueSheet(discSession);
			}
		}
	}

	private void UserActionShowGDDAConversionForm(object sender, EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if (!(sender is ToolStripItem))
		{
			return;
		}
		ToolStripItem val = (ToolStripItem)((sender is ToolStripItem) ? sender : null);
		if (!(val.Tag is IDiscSession))
		{
			return;
		}
		IDiscSession discSession = val.Tag as IDiscSession;
		FormGdda formGdda = new FormGdda(discSession);
		try
		{
			if ((int)((Form)formGdda).ShowDialog((IWin32Window)(object)this) == 1)
			{
				gddaConverterTool.ConvertGDDATracks(formGdda.SelectedDiscTracks, formGdda.AudioConversionSettings);
			}
		}
		finally
		{
			((IDisposable)formGdda)?.Dispose();
		}
	}

	private void UserActionShowBootSector(object sender, EventArgs e)
	{
		if (sender is ToolStripItem)
		{
			ToolStripItem val = (ToolStripItem)((sender is ToolStripItem) ? sender : null);
			if (val.Tag is InitialProgramExtended)
			{
				ShowBootSector(val.Tag as InitialProgramExtended);
			}
		}
	}

	private void UserActionExtractInitialProgram(object sender, EventArgs eventArgs)
	{
		if (sender is ToolStripItem)
		{
			ToolStripItem val = (ToolStripItem)((sender is ToolStripItem) ? sender : null);
			if (val.Tag is InitialProgramExtended)
			{
				ExtractInitialProgram(val.Tag as InitialProgramExtended);
			}
		}
	}

	private void UserActionExtractItem(object sender, EventArgs e)
	{
		if (sender is ToolStripItem)
		{
			ToolStripItem val = (ToolStripItem)((sender is ToolStripItem) ? sender : null);
			List<DirectoryRecord> list = new List<DirectoryRecord>();
			if (val.Tag is List<DirectoryRecord>)
			{
				list = val.Tag as List<DirectoryRecord>;
				OpenExtractNodesDialog(list);
			}
			else if (val.Tag is DirectoryRecord)
			{
				list.Add(val.Tag as DirectoryRecord);
				OpenExtractNodesDialog(list);
			}
			else if (val.Tag is IDiscTrack)
			{
				IDiscTrack discTrack = val.Tag as IDiscTrack;
				OpenExtractNodesDialogForDiscTrack(discTrack);
			}
			else
			{
				logger.ErrorFormat("ToolStripItem{1}的未处理标签对象{0}", val.Tag, val);
			}
		}
	}

	private void UserActionGenerateSortFile(object sender, EventArgs e)
	{
		if (sender is ToolStripItem)
		{
			ToolStripItem val = (ToolStripItem)((sender is ToolStripItem) ? sender : null);
			if (val.Tag is IDiscSession)
			{
				IDiscSession discSession = val.Tag as IDiscSession;
				CreateSortFile(discSession);
			}
		}
	}

	private void UserActionShowPrimaryVolumeDescriptor(object sender, EventArgs e)
	{
		if (sender is ToolStripItem)
		{
			ToolStripItem val = (ToolStripItem)((sender is ToolStripItem) ? sender : null);
			if (val.Tag is IDiscTrack)
			{
				IDiscTrack discTrack = val.Tag as IDiscTrack;
				ShowPVD(discTrack.Session.PrimaryVolumeDescriptor);
			}
		}
	}

	private void UserActionConvertGDDA(object sender, EventArgs e)
	{
		if (sender is ToolStripItem)
		{
			ToolStripItem val = (ToolStripItem)((sender is ToolStripItem) ? sender : null);
			if (val.Tag is IDiscTrack)
			{
				IDiscTrack discTrack = val.Tag as IDiscTrack;
				ConvertGDDA(discTrack);
			}
		}
	}

	private void UserActionDecryptBinaryFromDisc(object sender, EventArgs e)
	{
		if (listView.SelectedItems.Count == 1 && listView.SelectedItems[0].Tag is DirectoryRecord)
		{
			DirectoryRecord directoryRecord = listView.SelectedItems[0].Tag as DirectoryRecord;
			ExtractAndDecryptFile(directoryRecord);
		}
	}

	private void HandleDragAndDropFrom(ListView ListView)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		List<DirectoryRecord> list = (from ListViewItem item in (IEnumerable)ListView.SelectedItems
			select (DirectoryRecord)item.Tag).ToList();
		DataObject val = FileDescriptorFactory.createDataObject(list, discFileSystem);
		if (val != null)
		{
			((Control)this).DoDragDrop((object)val, (DragDropEffects)1);
		}
		else
		{
			logger.WarnFormat("拖放已取消:文件描述符工厂不支持{0}", list);
		}
	}

	private void HandleDragAndDropFrom(TreeView TreeView)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		object tag = TreeView.SelectedNode.Tag;
		DataObject val = FileDescriptorFactory.createDataObject(tag, discFileSystem);
		if (val != null)
		{
			((Control)this).DoDragDrop((object)val, (DragDropEffects)1);
		}
		else
		{
			logger.WarnFormat("拖放已取消:文件描述符工厂不支持{0}", tag);
		}
	}

	public void Disc_AfterSelectHandler(IDiscFileSystem disc)
	{
		ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForTreeView(disc);
		NotifySelectionChanged(newSelectionMenuItems);
	}

	public void Disc_MouseRightClickHandler(IDiscFileSystem disc)
	{
		ToolStripItem[] array = menuItemFactory.CreateSelectionMenuItemsForTreeView(disc);
		contextMenuManager.CreateAndShowContextMenu(array);
		NotifySelectionChanged(array);
	}

	public void DirectoryRecord_AfterSelectClickHandler(DirectoryRecord DirectoryRecord)
	{
		logger.InfoFormat("Opening path \"{0}\"", DirectoryRecord.FullPath);
		ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForTreeView(DirectoryRecord);
		TreeNode origin = treeNodeInListView;
		treeNodeInListView = treeView.SelectedNode;
		FillListView(DirectoryRecord, origin);
		NotifySelectionChanged(newSelectionMenuItems);
	}

	public void DirectoryRecord_MouseRightClickHandler(DirectoryRecord DirectoryRecord)
	{
		ToolStripItem[] array = menuItemFactory.CreateSelectionMenuItemsForTreeView(DirectoryRecord);
		contextMenuManager.CreateAndShowContextMenu(array);
		NotifySelectionChanged(array);
	}

	public void DirectoryRecords_MouseLeftClickHandler(IList<DirectoryRecord> DirectoryRecords)
	{
		DirectoryRecord firstDirectoryRecord = DirectoryRecords[0];
		if (!DirectoryRecords.All((DirectoryRecord directoryRecord) => directoryRecord.ParentDirectory == firstDirectoryRecord.ParentDirectory))
		{
			RemoveSelectionAndNotify();
			return;
		}
		ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForListView(DirectoryRecords, discFileSystem);
		NotifySelectionChanged(newSelectionMenuItems);
	}

	public void DirectoryRecords_MouseDoubleLeftClicksHandler(IList<DirectoryRecord> DirectoryRecords)
	{
		DirectoryRecord directoryRecord = DirectoryRecords[0];
		if (directoryRecord.IsDirectory)
		{
			DirectoryRecord directoryRecord2 = treeNodeInListView.Tag as DirectoryRecord;
			TreeNode newSelection = ((directoryRecord2 != directoryRecord || treeNodeInListView.Parent == null) ? treeNodeInListView.Nodes[directoryRecord.Name] : treeNodeInListView.Parent);
			UpdateTreeViewSelectedNode(newSelection);
		}
	}

	public void DirectoryRecords_MouseRightClickHandler(IList<DirectoryRecord> DirectoryRecords)
	{
		DirectoryRecord firstDirectoryRecord = DirectoryRecords[0];
		if (!DirectoryRecords.All((DirectoryRecord directoryRecord) => directoryRecord.ParentDirectory == firstDirectoryRecord.ParentDirectory))
		{
			RemoveSelectionAndNotify();
			return;
		}
		ToolStripItem[] array = menuItemFactory.CreateSelectionMenuItemsForListView(DirectoryRecords, discFileSystem);
		contextMenuManager.CreateAndShowContextMenu(array);
		NotifySelectionChanged(array);
	}

	public void InitialProgram_AfterSelectHandler(InitialProgramExtended InitialProgram)
	{
		ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForTreeView(InitialProgram);
		NotifySelectionChanged(newSelectionMenuItems);
	}

	public void InitialProgram_MouseDoubleLeftClicksHandler(InitialProgramExtended InitialProgram)
	{
		ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForTreeView(InitialProgram);
		ShowBootSector(InitialProgram);
		NotifySelectionChanged(newSelectionMenuItems);
	}

	public void InitialProgram_MouseRightClickHandler(InitialProgramExtended InitialProgram)
	{
		ToolStripItem[] menuItems = menuItemFactory.CreateSelectionMenuItemsForTreeView(InitialProgram);
		contextMenuManager.CreateAndShowContextMenu(menuItems);
	}

	public void DiscSession_AfterSelectHandler(IDiscSession DiscSession)
	{
		ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForTreeView(DiscSession);
		NotifySelectionChanged(newSelectionMenuItems);
	}

	public void DiscSession_MouseRightClickHandler(IDiscSession DiscSession)
	{
		ToolStripItem[] array = menuItemFactory.CreateSelectionMenuItemsForTreeView(DiscSession);
		contextMenuManager.CreateAndShowContextMenu(array);
		NotifySelectionChanged(array);
	}

	public void DiscTrack_AfterSelectHandler(IDiscTrack DiscTrack)
	{
		ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForTreeView(DiscTrack);
		NotifySelectionChanged(newSelectionMenuItems);
	}

	public void DiscTrack_MouseRightClickHandler(IDiscTrack DiscTrack)
	{
		ToolStripItem[] array = menuItemFactory.CreateSelectionMenuItemsForTreeView(DiscTrack);
		contextMenuManager.CreateAndShowContextMenu(array);
		NotifySelectionChanged(array);
	}

	private void treeView_MouseClick(object sender, MouseEventArgs e)
	{
		TreeNode nodeAt = treeView.GetNodeAt(e.Location);
		if (nodeAt != null)
		{
			treeView.SelectedNode = nodeAt;
			IDiscViewSelection discViewSelection = treeViewSelectionHandlerFactory.newSelectionHandlers(treeView.SelectedNode.Tag);
			if (discViewSelection != null)
			{
				discViewSelection.HandleMouseEvent(e);
			}
			else
			{
				logger.ErrorFormat("Unhandled object {0}", ((Control)this).Handle);
			}
		}
	}

	private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
	{
		TreeNode node = e.Node;
		if (node != null)
		{
			treeViewSelectionHandlerFactory.newSelectionHandlers(node.Tag)?.HandleAfterSelect();
		}
	}

	private void treeView_GotFocus(object sender, EventArgs e)
	{
		if (lastControlWithFocus != treeView)
		{
			lastControlWithFocus = (Control)(object)treeView;
			if (treeView.SelectedNode != null)
			{
				object tag = treeView.SelectedNode.Tag;
				ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForTreeView(tag);
				NotifySelectionChanged(newSelectionMenuItems);
			}
			else
			{
				RemoveSelectionAndNotify();
			}
		}
	}

	private void listView_MouseClick(object sender, MouseEventArgs mouseEvent)
	{
		if (listView.SelectedItems.Count == 0)
		{
			RemoveSelectionAndNotify();
			return;
		}
		List<DirectoryRecord> handle = (from ListViewItem item in (IEnumerable)listView.SelectedItems
			select (DirectoryRecord)item.Tag).ToList();
		IDiscViewSelection discViewSelection = listViewSelectionHandlerFactory.newSelectionHandlers(handle);
		discViewSelection.HandleMouseEvent(mouseEvent);
	}

	private void listView_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		listView.BeginUpdate();
		if ((int)listView.Sorting == 1)
		{
			ListView obj = listView;
			ListViewColumnSorter obj2 = (ListViewColumnSorter)listView.ListViewItemSorter;
			SortOrder sorting = (SortOrder)2;
			obj2.Order = (SortOrder)2;
			obj.Sorting = sorting;
		}
		else
		{
			ListView obj3 = listView;
			ListViewColumnSorter obj4 = (ListViewColumnSorter)listView.ListViewItemSorter;
			SortOrder sorting2 = (SortOrder)1;
			obj4.Order = (SortOrder)1;
			obj3.Sorting = sorting2;
		}
		((ListViewColumnSorter)listView.ListViewItemSorter).SortColumn = e.Column;
		listView.Sort();
		listView.EndUpdate();
	}

	private void listView_KeyUp(object sender, KeyEventArgs e)
	{
		if (listView.SelectedItems.Count == 0)
		{
			RemoveSelectionAndNotify();
			return;
		}
		List<DirectoryRecord> handle = (from ListViewItem item in (IEnumerable)listView.SelectedItems
			select (DirectoryRecord)item.Tag).ToList();
		IDiscViewSelection discViewSelection = listViewSelectionHandlerFactory.newSelectionHandlers(handle);
		discViewSelection.HandleLeftClick();
	}

	private void listView_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		if (e.Control)
		{
			if ((int)e.KeyCode == 65)
			{
				SelectAllListViewItems();
			}
		}
		else if ((int)e.KeyCode == 13)
		{
			NavigateDown();
		}
		else if ((int)e.KeyCode == 8)
		{
			NagivateUp();
		}
	}

	private void listView_GotFocus(object sender, EventArgs e)
	{
		if (lastControlWithFocus == listView)
		{
			return;
		}
		lastControlWithFocus = (Control)(object)listView;
		if (listView.SelectedItems.Count > 0)
		{
			List<DirectoryRecord> newSelection = (from ListViewItem item in (IEnumerable)listView.SelectedItems
				select (DirectoryRecord)item.Tag).ToList();
			ToolStripItem[] newSelectionMenuItems = menuItemFactory.CreateSelectionMenuItemsForListView(newSelection, discFileSystem);
			NotifySelectionChanged(newSelectionMenuItems);
		}
		else
		{
			RemoveSelectionAndNotify();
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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected O, but got Unknown
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Expected O, but got Unknown
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Expected O, but got Unknown
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Expected O, but got Unknown
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		components = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(DiscViewExplorer));
		groupBox = new GroupBox();
		splitContainer = new SplitContainer();
		treeView = new TreeView();
		treeViewImageList = new ImageList(components);
		listView = new ListView();
		listViewImageList = new ImageList(components);
		saveFileDialogForInitialProgram = new SaveFileDialog();
		saveFileDialogForExtraction = new SaveFileDialog();
		saveFileDialogForCueSheet = new SaveFileDialog();
		saveFileDialogForSortFile = new SaveFileDialog();
		folderBrowserDialogForExtraction = new FolderBrowserDialog();
		saveFileDialogForDesDecrypt = new SaveFileDialog();
		discExtractor = new DiscExtractor(components);
		contextMenuImageList = new ImageList(components);
		gddaConverterTool = new GDDAConverterTool(components);
		((Control)groupBox).SuspendLayout();
		((Control)splitContainer.Panel1).SuspendLayout();
		((Control)splitContainer.Panel2).SuspendLayout();
		((Control)splitContainer).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)groupBox).AutoSize = true;
		((Control)groupBox).BackColor = SystemColors.Window;
		((Control)groupBox).Controls.Add((Control)(object)splitContainer);
		((Control)groupBox).Dock = (DockStyle)5;
		((Control)groupBox).Location = new Point(4, 4);
		((Control)groupBox).Name = "groupBox";
		((Control)groupBox).Size = new Size(632, 472);
		((Control)groupBox).TabIndex = 0;
		groupBox.TabStop = false;
		((Control)groupBox).Text = "光盘标题";
		splitContainer.Dock = (DockStyle)5;
		((Control)splitContainer).Location = new Point(3, 16);
		((Control)splitContainer).Name = "splitContainer";
		((Control)splitContainer.Panel1).Controls.Add((Control)(object)treeView);
		((Control)splitContainer.Panel2).Controls.Add((Control)(object)listView);
		((Control)splitContainer).Size = new Size(626, 453);
		splitContainer.SplitterDistance = 207;
		((Control)splitContainer).TabIndex = 0;
		splitContainer.TabStop = false;
		((Control)treeView).BackColor = SystemColors.Window;
		((Control)treeView).Dock = (DockStyle)5;
		treeView.HideSelection = false;
		treeView.HotTracking = true;
		treeView.ImageIndex = 0;
		treeView.ImageList = treeViewImageList;
		treeView.Indent = 18;
		treeView.ItemHeight = 18;
		((Control)treeView).Location = new Point(0, 0);
		((Control)treeView).Name = "treeView";
		treeView.SelectedImageIndex = 0;
		treeView.ShowLines = false;
		treeView.ShowNodeToolTips = true;
		((Control)treeView).Size = new Size(207, 453);
		((Control)treeView).TabIndex = 1;
		treeViewImageList.ImageStream = (ImageListStreamer)componentResourceManager.GetObject("treeViewImageList.ImageStream");
		treeViewImageList.TransparentColor = Color.Transparent;
		treeViewImageList.Images.SetKeyName(0, "gd_icon.png");
		treeViewImageList.Images.SetKeyName(1, "dclogo_black.png");
		treeViewImageList.Images.SetKeyName(2, "cdrom_data.png");
		treeViewImageList.Images.SetKeyName(3, "cdrom_audio.png");
		treeViewImageList.Images.SetKeyName(4, "file_binary.png");
		treeViewImageList.Images.SetKeyName(5, "iso9660.png");
		treeViewImageList.Images.SetKeyName(6, "folder_closed.ico");
		treeViewImageList.Images.SetKeyName(7, "folder_open.ico");
		listView.AllowColumnReorder = true;
		((Control)listView).Dock = (DockStyle)5;
		((Control)listView).Font = new Font("Microsoft Sans Serif", 8.25f);
		listView.FullRowSelect = true;
		listView.HideSelection = false;
		listView.LabelWrap = false;
		((Control)listView).Location = new Point(0, 0);
		((Control)listView).Name = "listView";
		listView.ShowGroups = false;
		listView.ShowItemToolTips = true;
		((Control)listView).Size = new Size(415, 453);
		listView.SmallImageList = listViewImageList;
		listView.Sorting = (SortOrder)1;
		((Control)listView).TabIndex = 2;
		listView.UseCompatibleStateImageBehavior = false;
		listView.View = (View)1;
		listViewImageList.ImageStream = (ImageListStreamer)componentResourceManager.GetObject("listViewImageList.ImageStream");
		listViewImageList.TransparentColor = Color.Transparent;
		listViewImageList.Images.SetKeyName(0, "file.ico");
		listViewImageList.Images.SetKeyName(1, "folder_closed.ico");
		listViewImageList.Images.SetKeyName(2, "folder_up.ico");
		discExtractor.DiscFileSystem = null;
		contextMenuImageList.ImageStream = (ImageListStreamer)componentResourceManager.GetObject("contextMenuImageList.ImageStream");
		contextMenuImageList.TransparentColor = Color.Transparent;
		contextMenuImageList.Images.SetKeyName(0, "extract_icon.ico");
		contextMenuImageList.Images.SetKeyName(1, "file.ico");
		contextMenuImageList.Images.SetKeyName(2, "zoom.ico");
		contextMenuImageList.Images.SetKeyName(3, "help.ico");
		contextMenuImageList.Images.SetKeyName(4, "folder_open.ico");
		contextMenuImageList.Images.SetKeyName(5, "folder_up.ico");
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).AutoSize = true;
		((Control)this).Controls.Add((Control)(object)groupBox);
		this.DoubleBuffered = true;
		((Control)this).Name = "DiscViewExplorer";
		((Control)this).Padding = new Padding(4);
		((Control)this).Size = new Size(640, 480);
		((UserControl)this).Load += DiscViewExplorer_Load;
		((Control)this).Leave += DiscViewExplorer_Leave;
		((Control)groupBox).ResumeLayout(false);
		((Control)splitContainer.Panel1).ResumeLayout(false);
		((Control)splitContainer.Panel2).ResumeLayout(false);
		((Control)splitContainer).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
