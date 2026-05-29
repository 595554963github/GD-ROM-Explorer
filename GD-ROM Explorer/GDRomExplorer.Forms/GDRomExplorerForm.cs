using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.Layout;
using GDRomExplorer.DiscView;
using GDRomExplorer.Events;
using GDRomExplorer.Resources;
using GDRomExplorer.UserControls;
using SEGATools.Audio;
using SEGATools.Disc;
using SEGATools.DiscFileSystem;

namespace GDRomExplorer.Forms;

public class GDRomExplorerForm : Form
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private IDiscFileSystem discFileSystem;

	private DiscViewExplorer.ActionsForEditMenuItem editMenuActions;

	private string initialDirectory;

	private IContainer components;

	private StatusStrip statusStrip;

	private DiscViewOpener discViewOpener;

	private ToolStripStatusLabel toolStripStatusLabel;

	private DiscViewExplorer discView;

	private ToolStripMenuItem fileToolStripMenuItem;

	private ToolStripMenuItem openToolStripMenuItem;

	private ToolStripMenuItem closeToolStripMenuItem;

	private ToolStripMenuItem exitToolStripMenuItem;

	private ToolStripMenuItem toolsToolStripMenuItem;

	private ToolStripMenuItem ConvertToolStripMenuItem;

	private ToolStripMenuItem naomiBinarydecryptionToolStripMenuItem;

	private ToolStripSeparator toolStripSeparator;

	private ToolStripMenuItem aboutToolStripMenuItem;

	private ToolStripMenuItem aboutGDRomExplorerToolStripMenuItem;

	private MenuStrip menuStrip;

	private DiscFormatProvider discFormatProvider;

	private ToolStripMenuItem settingsToolStripMenuItem;

	private ToolStripMenuItem ipViewerToolStripMenuItem;

	private InitialProgramOpener ipOpener;

	private ToolStripMenuItem encryptANaomiBinaryToolStripMenuItem;

	private NaomiEncryptDecryptTool naomiEncryptDecryptTool;

	private ToolStripMenuItem convertGDIForGDEMUToolStripMenuItem;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripMenuItem editToolStripMenuItem;

	private GDDAConverterTool gddaConverterTool;

	public GDRomExplorerForm()
	{
		InitializeComponent();
		((Control)this).Text = Assembly.GetExecutingAssembly().GetName().Name;
	}

	private void GDRomExplorerForm_Load(object sender, EventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		RemoveImageMargin(menuStrip);
		MenuClose();
		((Control)this).DragDrop += new DragEventHandler(GDRomExplorerForm_DragDrop);
		((Control)this).DragEnter += new DragEventHandler(GDRomExplorerForm_DragEnter);
		discViewOpener.ImageLoaded += discViewOpener_ImageLoaded;
		discViewOpener.ImageNotLoaded += discViewOpener_ImageNotLoaded;
		discView.SelectionChanged += discView_SelectionChanged;
		AppStatus.OnAppStatusUpdate += AppStatus_OnAppStatusUpdate;
		string progamArgument = Program.GetProgamArgument();
		if (!string.IsNullOrEmpty(progamArgument))
		{
			UpdateDialogInitialDirectory(progamArgument);
		}
		else
		{
			UpdateDialogInitialDirectory(Assembly.GetExecutingAssembly().Location);
		}
		if (!string.IsNullOrEmpty(progamArgument))
		{
			discViewOpener.Open(progamArgument);
		}
	}

	private void AppStatus_OnAppStatusUpdate(string message)
	{
		string text = char.ToUpper(message[0]) + message.Substring(1);
		((ToolStripItem)toolStripStatusLabel).Text = text;
		((ToolStripItem)toolStripStatusLabel).ToolTipText = text;
	}

	private void GDRomExplorerForm_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			e.Effect = (DragDropEffects)(-2147483645);
		}
		else
		{
			e.Effect = (DragDropEffects)0;
		}
	}

	private void GDRomExplorerForm_DragDrop(object sender, DragEventArgs e)
	{
		string[] array = (string[])e.Data.GetData(DataFormats.FileDrop, false);
		if (array.Length == 1)
		{
			string fullPath = Path.GetFullPath(array[0]);
			discViewOpener.Open(fullPath);
		}
		else
		{
			logger.Error("拖放操作未处理的数据!");
		}
	}

	private void discViewOpener_ImageLoaded(object sender, EventArgs<IDiscFileSystem> e)
	{
		discFileSystem = e.Value;
		MenuOpen();
		UpdateDialogInitialDirectory(discFileSystem.FileName);
		discView.LoadDisc(discFileSystem);
	}

	private void discViewOpener_ImageNotLoaded(object sender, EventArgs e)
	{
		discFileSystem = null;
		MenuClose();
	}

	private void discView_SelectionChanged(object sender, EventArgs<DiscViewExplorer.ActionsForEditMenuItem> e)
	{
		editMenuActions = e.Value;
		if (!editMenuActions.AnyAvailable)
		{
			((ToolStripItem)editToolStripMenuItem).Enabled = false;
		}
		else
		{
			((ToolStripItem)editToolStripMenuItem).Enabled = true;
		}
	}

	private void MenuClose()
	{
		((ToolStripItem)toolStripStatusLabel).Text = Strings.StatusLabelImageNotLoaded;
		((ToolStripItem)closeToolStripMenuItem).Enabled = false;
		((ToolStripItem)editToolStripMenuItem).Enabled = false;
		discView.CloseDisc();
	}

	private void MenuOpen()
	{
		((ToolStripItem)closeToolStripMenuItem).Enabled = true;
		((ToolStripItem)editToolStripMenuItem).Enabled = true;
	}

	private void UpdateDialogInitialDirectory(string initialPath)
	{
		initialDirectory = Path.GetDirectoryName(initialPath);
		gddaConverterTool.InitialDirectory = initialDirectory;
		naomiEncryptDecryptTool.InitialDirectory = initialDirectory;
	}

	private void RemoveImageMargin(MenuStrip Menu)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (ToolStripItem item2 in (ArrangedElementCollection)((ToolStrip)Menu).Items)
		{
			ToolStripItem item = item2;
			RemoveItemImageMargin(item);
		}
	}

	private void RemoveItemImageMargin(ToolStripItem Item)
	{
		if (!(Item is ToolStripMenuItem))
		{
			return;
		}
		ToolStripMenuItem val = (ToolStripMenuItem)(object)((Item is ToolStripMenuItem) ? Item : null);
		ToolStripDropDown dropDown = ((ToolStripDropDownItem)val).DropDown;
		ToolStripDropDownMenu val2 = (ToolStripDropDownMenu)(object)((dropDown is ToolStripDropDownMenu) ? dropDown : null);
		val2.ShowImageMargin = false;
		foreach (object item in (ArrangedElementCollection)((ToolStripDropDownItem)val).DropDownItems)
		{
			if (item is ToolStripItem)
			{
				RemoveItemImageMargin((ToolStripItem)((item is ToolStripItem) ? item : null));
			}
		}
	}

	private void ToolStripMenuItemExit_Click(object sender, EventArgs e)
	{
		discViewOpener.Close();
		discView.CloseDisc();
		discFileSystem = null;
		Application.Exit();
	}

	private void ToolStripMenuItemClose_Click(object sender, EventArgs e)
	{
		discViewOpener.Close();
	}

	private void ToolStripMenuItemOpenImageFile_Click(object sender, EventArgs e)
	{
		discViewOpener.Open();
	}

	private void ToolStripMenuItemShowGDDAConverter_Click(object sender, EventArgs e)
	{
		gddaConverterTool.OpenAndConvertGDDAFiles((IWin32Window)(object)this, AudioConversionSettings.defaultAudioConvOptions());
	}

	private void ToolStripMenuItemAboutGDRomExplorer_Click(object sender, EventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		FormAbout formAbout = new FormAbout();
		try
		{
			((Form)formAbout).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)formAbout)?.Dispose();
		}
	}

	private void ToolStripMenuItemExportGDIForGDEMU_Click(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		FormGDEmuExportSettings formGDEmuExportSettings = new FormGDEmuExportSettings(initialDirectory);
		try
		{
			((Form)formGDEmuExportSettings).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)formGDEmuExportSettings)?.Dispose();
		}
	}

	private void ToolStripMenuItemEncryptNaomiBinary_Click(object sender, EventArgs e)
	{
		naomiEncryptDecryptTool.OpenAndEncryptNaomiBinary((IWin32Window)(object)this);
	}

	private void ToolStripMenuItemDecryptNaomiBinary_Click(object sender, EventArgs e)
	{
		naomiEncryptDecryptTool.OpenAndDecryptNaomiBinary((IWin32Window)(object)this);
	}

	private void ToolStripMenuItemSettings_Click(object sender, EventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		FormSettings formSettings = new FormSettings();
		try
		{
			((Form)formSettings).ShowDialog((IWin32Window)(object)this);
		}
		finally
		{
			((IDisposable)formSettings)?.Dispose();
		}
	}

	private void ToolStripMenuItemIPViewer_Click(object sender, EventArgs e)
	{
		ipOpener.OpenAndViewInitialProgram((IWin32Window)(object)this);
	}

	private void ToolStripMenuItemEdit_DropDownOpening(object sender, EventArgs e)
	{
		((ToolStripDropDownItem)editToolStripMenuItem).DropDownItems.Clear();
		ToolStripItem[] array = MenuItemFactory.CreateEditMenuItems(editMenuActions.DiscMenuItems, editMenuActions.SelectionMenuItems);
		((ToolStripDropDownItem)editToolStripMenuItem).DropDownItems.AddRange(array);
		RemoveItemImageMargin((ToolStripItem)(object)editToolStripMenuItem);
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
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Expected O, but got Unknown
		components = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GDRomExplorerForm));
		statusStrip = new StatusStrip();
		toolStripStatusLabel = new ToolStripStatusLabel();
		fileToolStripMenuItem = new ToolStripMenuItem();
		openToolStripMenuItem = new ToolStripMenuItem();
		closeToolStripMenuItem = new ToolStripMenuItem();
		exitToolStripMenuItem = new ToolStripMenuItem();
		toolsToolStripMenuItem = new ToolStripMenuItem();
		ipViewerToolStripMenuItem = new ToolStripMenuItem();
		ConvertToolStripMenuItem = new ToolStripMenuItem();
		convertGDIForGDEMUToolStripMenuItem = new ToolStripMenuItem();
		toolStripSeparator1 = new ToolStripSeparator();
		encryptANaomiBinaryToolStripMenuItem = new ToolStripMenuItem();
		naomiBinarydecryptionToolStripMenuItem = new ToolStripMenuItem();
		toolStripSeparator = new ToolStripSeparator();
		settingsToolStripMenuItem = new ToolStripMenuItem();
		aboutToolStripMenuItem = new ToolStripMenuItem();
		aboutGDRomExplorerToolStripMenuItem = new ToolStripMenuItem();
		menuStrip = new MenuStrip();
		editToolStripMenuItem = new ToolStripMenuItem();
		discFormatProvider = new DiscFormatProvider(components);
		discView = new DiscViewExplorer();
		discViewOpener = new DiscViewOpener();
		ipOpener = new InitialProgramOpener();
		naomiEncryptDecryptTool = new NaomiEncryptDecryptTool(components);
		gddaConverterTool = new GDDAConverterTool(components);
		((Control)statusStrip).SuspendLayout();
		((Control)menuStrip).SuspendLayout();
		((Control)this).SuspendLayout();
		((ToolStrip)statusStrip).BackColor = Color.Transparent;
		((ToolStrip)statusStrip).Items.AddRange((ToolStripItem[])(object)new ToolStripItem[1] { (ToolStripItem)toolStripStatusLabel });
		((Control)statusStrip).Location = new Point(0, 540);
		((Control)statusStrip).Name = "statusStrip";
		statusStrip.ShowItemToolTips = true;
		((Control)statusStrip).Size = new Size(784, 22);
		((Control)statusStrip).TabIndex = 27;
		((Control)statusStrip).Text = "statusStrip";
		((ToolStripItem)toolStripStatusLabel).AutoToolTip = true;
		((ToolStripItem)toolStripStatusLabel).DisplayStyle = (ToolStripItemDisplayStyle)1;
		((ToolStripItem)toolStripStatusLabel).Margin = new Padding(3, 3, 0, 2);
		((ToolStripItem)toolStripStatusLabel).Name = "toolStripStatusLabel";
		((ToolStripItem)toolStripStatusLabel).Size = new Size(766, 17);
		toolStripStatusLabel.Spring = true;
		((ToolStripItem)toolStripStatusLabel).Text = "应用状态";
		((ToolStripItem)toolStripStatusLabel).TextAlign = (ContentAlignment)16;
		((ToolStripItem)fileToolStripMenuItem).DisplayStyle = (ToolStripItemDisplayStyle)1;
		((ToolStripDropDownItem)fileToolStripMenuItem).DropDownItems.AddRange((ToolStripItem[])(object)new ToolStripItem[3]
		{
			(ToolStripItem)openToolStripMenuItem,
			(ToolStripItem)closeToolStripMenuItem,
			(ToolStripItem)exitToolStripMenuItem
		});
		((ToolStripItem)fileToolStripMenuItem).Name = "fileToolStripMenuItem";
		((ToolStripItem)fileToolStripMenuItem).Size = new Size(37, 20);
		((ToolStripItem)fileToolStripMenuItem).Text = "文件";
		((ToolStripItem)openToolStripMenuItem).BackColor = SystemColors.Window;
		((ToolStripItem)openToolStripMenuItem).BackgroundImageLayout = (ImageLayout)0;
		((ToolStripItem)openToolStripMenuItem).DisplayStyle = (ToolStripItemDisplayStyle)1;
		((ToolStripItem)openToolStripMenuItem).Name = "openToolStripMenuItem";
		openToolStripMenuItem.ShortcutKeys = (Keys)131151;
		((ToolStripItem)openToolStripMenuItem).Size = new Size(155, 22);
		((ToolStripItem)openToolStripMenuItem).Text = "打开...";
		((ToolStripItem)openToolStripMenuItem).TextImageRelation = (TextImageRelation)2;
		((ToolStripItem)openToolStripMenuItem).Click += ToolStripMenuItemOpenImageFile_Click;
		((ToolStripItem)closeToolStripMenuItem).BackColor = SystemColors.Window;
		((ToolStripItem)closeToolStripMenuItem).Name = "closeToolStripMenuItem";
		((ToolStripItem)closeToolStripMenuItem).Size = new Size(155, 22);
		((ToolStripItem)closeToolStripMenuItem).Text = "关闭";
		((ToolStripItem)closeToolStripMenuItem).Click += ToolStripMenuItemClose_Click;
		((ToolStripItem)exitToolStripMenuItem).BackColor = SystemColors.Window;
		((ToolStripItem)exitToolStripMenuItem).DisplayStyle = (ToolStripItemDisplayStyle)1;
		((ToolStripItem)exitToolStripMenuItem).Name = "exitToolStripMenuItem";
		exitToolStripMenuItem.ShortcutKeys = (Keys)262259;
		((ToolStripItem)exitToolStripMenuItem).Size = new Size(155, 22);
		((ToolStripItem)exitToolStripMenuItem).Text = "退出";
		((ToolStripItem)exitToolStripMenuItem).Click += ToolStripMenuItemExit_Click;
		((ToolStripItem)toolsToolStripMenuItem).DisplayStyle = (ToolStripItemDisplayStyle)1;
		((ToolStripDropDownItem)toolsToolStripMenuItem).DropDownItems.AddRange((ToolStripItem[])(object)new ToolStripItem[8]
		{
			(ToolStripItem)ipViewerToolStripMenuItem,
			(ToolStripItem)ConvertToolStripMenuItem,
			(ToolStripItem)convertGDIForGDEMUToolStripMenuItem,
			(ToolStripItem)toolStripSeparator1,
			(ToolStripItem)encryptANaomiBinaryToolStripMenuItem,
			(ToolStripItem)naomiBinarydecryptionToolStripMenuItem,
			(ToolStripItem)toolStripSeparator,
			(ToolStripItem)settingsToolStripMenuItem
		});
		((ToolStripItem)toolsToolStripMenuItem).Name = "toolsToolStripMenuItem";
		((ToolStripItem)toolsToolStripMenuItem).Size = new Size(48, 20);
		((ToolStripItem)toolsToolStripMenuItem).Text = "工具";
		((ToolStripItem)ipViewerToolStripMenuItem).Name = "ipViewerToolStripMenuItem";
		ipViewerToolStripMenuItem.ShortcutKeys = (Keys)131145;
		((ToolStripItem)ipViewerToolStripMenuItem).Size = new Size(242, 22);
		((ToolStripItem)ipViewerToolStripMenuItem).Text = "IP.BIN查看器";
		((ToolStripItem)ipViewerToolStripMenuItem).Click += ToolStripMenuItemIPViewer_Click;
		((ToolStripItem)ConvertToolStripMenuItem).BackColor = SystemColors.Window;
		((ToolStripItem)ConvertToolStripMenuItem).Name = "ConvertToolStripMenuItem";
		ConvertToolStripMenuItem.ShortcutKeys = (Keys)131156;
		((ToolStripItem)ConvertToolStripMenuItem).Size = new Size(242, 22);
		((ToolStripItem)ConvertToolStripMenuItem).Text = "转换音轨";
		((ToolStripItem)ConvertToolStripMenuItem).Click += ToolStripMenuItemShowGDDAConverter_Click;
		((ToolStripItem)convertGDIForGDEMUToolStripMenuItem).Name = "convertGDIForGDEMUToolStripMenuItem";
		convertGDIForGDEMUToolStripMenuItem.ShortcutKeys = (Keys)131143;
		((ToolStripItem)convertGDIForGDEMUToolStripMenuItem).Size = new Size(242, 22);
		((ToolStripItem)convertGDIForGDEMUToolStripMenuItem).Text = "为GDEMU转换GDI";
		((ToolStripItem)convertGDIForGDEMUToolStripMenuItem).Click += ToolStripMenuItemExportGDIForGDEMU_Click;
		((ToolStripItem)toolStripSeparator1).Name = "toolStripSeparator1";
		((ToolStripItem)toolStripSeparator1).Size = new Size(239, 6);
		((ToolStripItem)encryptANaomiBinaryToolStripMenuItem).Name = "encryptANaomiBinaryToolStripMenuItem";
		encryptANaomiBinaryToolStripMenuItem.ShortcutKeys = (Keys)131141;
		((ToolStripItem)encryptANaomiBinaryToolStripMenuItem).Size = new Size(242, 22);
		((ToolStripItem)encryptANaomiBinaryToolStripMenuItem).Text = "加密Naomi二进制文件";
		((ToolStripItem)encryptANaomiBinaryToolStripMenuItem).Click += ToolStripMenuItemEncryptNaomiBinary_Click;
		((ToolStripItem)naomiBinarydecryptionToolStripMenuItem).BackColor = SystemColors.Window;
		((ToolStripItem)naomiBinarydecryptionToolStripMenuItem).Name = "naomiBinarydecryptionToolStripMenuItem";
		naomiBinarydecryptionToolStripMenuItem.ShortcutKeys = (Keys)131140;
		((ToolStripItem)naomiBinarydecryptionToolStripMenuItem).Size = new Size(242, 22);
		((ToolStripItem)naomiBinarydecryptionToolStripMenuItem).Text = "解密Naomi二进制文件";
		((ToolStripItem)naomiBinarydecryptionToolStripMenuItem).Click += ToolStripMenuItemDecryptNaomiBinary_Click;
		((ToolStripItem)toolStripSeparator).BackColor = SystemColors.Window;
		((ToolStripItem)toolStripSeparator).ForeColor = SystemColors.ControlText;
		((ToolStripItem)toolStripSeparator).Name = "toolStripSeparator";
		((ToolStripItem)toolStripSeparator).Size = new Size(239, 6);
		((ToolStripItem)settingsToolStripMenuItem).BackColor = SystemColors.Window;
		((ToolStripItem)settingsToolStripMenuItem).Name = "settingsToolStripMenuItem";
		((ToolStripItem)settingsToolStripMenuItem).Size = new Size(242, 22);
		((ToolStripItem)settingsToolStripMenuItem).Text = "设置";
		((ToolStripItem)settingsToolStripMenuItem).Click += ToolStripMenuItemSettings_Click;
		((ToolStripItem)aboutToolStripMenuItem).BackColor = SystemColors.Window;
		((ToolStripItem)aboutToolStripMenuItem).DisplayStyle = (ToolStripItemDisplayStyle)1;
		((ToolStripDropDownItem)aboutToolStripMenuItem).DropDownItems.AddRange((ToolStripItem[])(object)new ToolStripItem[1] { (ToolStripItem)aboutGDRomExplorerToolStripMenuItem });
		((ToolStripItem)aboutToolStripMenuItem).Name = "aboutToolStripMenuItem";
		((ToolStripItem)aboutToolStripMenuItem).Size = new Size(24, 20);
		((ToolStripItem)aboutToolStripMenuItem).Text = "?";
		((ToolStripItem)aboutGDRomExplorerToolStripMenuItem).BackColor = SystemColors.Window;
		((ToolStripItem)aboutGDRomExplorerToolStripMenuItem).Name = "aboutGDRomExplorerToolStripMenuItem";
		((ToolStripItem)aboutGDRomExplorerToolStripMenuItem).Size = new Size(107, 22);
		((ToolStripItem)aboutGDRomExplorerToolStripMenuItem).Text = "关于";
		((ToolStripItem)aboutGDRomExplorerToolStripMenuItem).Click += ToolStripMenuItemAboutGDRomExplorer_Click;
		((ToolStrip)menuStrip).BackColor = SystemColors.Window;
		((ToolStrip)menuStrip).Items.AddRange((ToolStripItem[])(object)new ToolStripItem[4]
		{
			(ToolStripItem)fileToolStripMenuItem,
			(ToolStripItem)editToolStripMenuItem,
			(ToolStripItem)toolsToolStripMenuItem,
			(ToolStripItem)aboutToolStripMenuItem
		});
		((Control)menuStrip).Location = new Point(0, 0);
		((Control)menuStrip).Name = "menuStrip";
		menuStrip.ShowItemToolTips = true;
		((Control)menuStrip).Size = new Size(784, 24);
		((Control)menuStrip).TabIndex = 25;
		((Control)menuStrip).Text = "menuStrip";
		((ToolStripItem)editToolStripMenuItem).Name = "editToolStripMenuItem";
		((ToolStripItem)editToolStripMenuItem).Size = new Size(39, 20);
		((ToolStripItem)editToolStripMenuItem).Text = "编辑";
		((ToolStripDropDownItem)editToolStripMenuItem).DropDownOpening += ToolStripMenuItemEdit_DropDownOpening;
		((Control)discView).AutoSize = true;
		((Control)discView).BackColor = SystemColors.Window;
		((Control)discView).Dock = (DockStyle)5;
		((Control)discView).Location = new Point(0, 82);
		((Control)discView).Name = "discView";
		((Control)discView).Padding = new Padding(4);
		((Control)discView).Size = new Size(784, 458);
		((Control)discView).TabIndex = 31;
		((Control)discViewOpener).AutoSize = true;
		discViewOpener.ButtonText = "打开";
		((Control)discViewOpener).Dock = (DockStyle)1;
		discViewOpener.FileDialogFilters = null;
		discViewOpener.InitialDirectory = "";
		((Control)discViewOpener).Location = new Point(0, 24);
		((Control)discViewOpener).MinimumSize = new Size(0, 58);
		((Control)discViewOpener).Name = "discViewOpener";
		discViewOpener.NotifyStatusEvents = true;
		((Control)discViewOpener).Padding = new Padding(4);
		((Control)discViewOpener).Size = new Size(784, 58);
		((Control)discViewOpener).TabIndex = 28;
		((Control)this).AllowDrop = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((ScrollableControl)this).AutoScroll = true;
		((Control)this).AutoSize = true;
		((Control)this).BackColor = SystemColors.Window;
		((Control)this).BackgroundImageLayout = (ImageLayout)0;
		((Form)this).ClientSize = new Size(784, 562);
		((Control)this).Controls.Add((Control)(object)discView);
		((Control)this).Controls.Add((Control)(object)discViewOpener);
		((Control)this).Controls.Add((Control)(object)statusStrip);
		((Control)this).Controls.Add((Control)(object)menuStrip);
		this.DoubleBuffered = true;
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Form)this).MainMenuStrip = menuStrip;
		((Control)this).MinimumSize = new Size(800, 600);
		((Control)this).Name = "GDRomExplorerForm";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "GD-ROM浏览器";
		((Form)this).Load += GDRomExplorerForm_Load;
		((Control)statusStrip).ResumeLayout(false);
		((Control)statusStrip).PerformLayout();
		((Control)menuStrip).ResumeLayout(false);
		((Control)menuStrip).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
