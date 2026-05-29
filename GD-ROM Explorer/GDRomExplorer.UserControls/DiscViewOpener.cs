using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GDRomExplorer.Events;
using GDRomExplorer.Forms;
using GDRomExplorer.Properties;
using GDRomExplorer.Resources;
using ImageReader.DiscFileSystem;
using SEGATools.Disc;
using SEGATools.DiscFileSystem;
using SEGATools.FileFormat;
using SEGATools.Security;
using SEGATools.UserProcess;

namespace GDRomExplorer.UserControls;

public class DiscViewOpener : UserControl
{
	private static readonly Logger.ILog logger;

	private FormLoading formLoading;

	private List<string> fileDialogIncludeFilters = new List<string>();

	private string SelectedDiscImage;

	private bool notifyStatusEvents;

	private IContainer components;

	private TableLayoutPanel tableLayoutPanel;

	private Button btOpen;

	private TextBox tbDiscImageFile;

	private GroupBox groupBox;

	private DiscOpener discOpener;

	private DiscFormatProvider discFormatProvider;

	private OpenFileDialog openFileDialog;

	[Description("指定打开按钮的文本.")]
	[Category("Appearance")]
	[Browsable(true)]
	public override string Text
	{
		get
		{
			return ((Control)groupBox).Text;
		}
		set
		{
			((Control)groupBox).Text = value;
		}
	}

	[Description("指定打开按钮的文本.")]
	[Category("Appearance")]
	[Browsable(true)]
	public string ButtonText
	{
		get
		{
			return ((Control)btOpen).Text;
		}
		set
		{
			((Control)btOpen).Text = value;
		}
	}

	[Browsable(true)]
	[Description("指示打开文件对话框的初始目录.")]
	[Category("Behavior")]
	public string InitialDirectory
	{
		get
		{
			return ((FileDialog)openFileDialog).InitialDirectory;
		}
		set
		{
			((FileDialog)openFileDialog).InitialDirectory = value;
		}
	}

	[Description("指示控件是否应通知应用程序状态栏控件.")]
	[Category("Behavior")]
	[Browsable(true)]
	public bool NotifyStatusEvents
	{
		get
		{
			return notifyStatusEvents;
		}
		set
		{
			notifyStatusEvents = value;
		}
	}

	[Category("Behavior")]
	[Description("限制有效文件扩展名列表.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[EditorBrowsable(EditorBrowsableState.Always)]
	[Browsable(true)]
	[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", "System.Drawing.Design.UITypeEditor, System.Drawing")]
	public List<string> FileDialogFilters
	{
		get
		{
			return fileDialogIncludeFilters;
		}
		set
		{
			fileDialogIncludeFilters = value;
		}
	}

	public event EventHandler<EventArgs<IDiscFileSystem>> ImageLoaded;

	public event EventHandler ImageNotLoaded;

	public DiscViewOpener()
	{
		InitializeComponent();
		((Control)btOpen).Text = Strings.DiscViewOpenerButtonOpen;
		((Control)groupBox).Text = Strings.DiscViewOpenerLabel + ":";
		((FileDialog)openFileDialog).Title = Strings.DiscViewOpenerFileDialogTitle;
		discOpener = new DiscOpener();
	}

	public void SetLoadedDiscImage(IDiscFileSystem discFileSystem)
	{
		string message = string.Format(Strings.StatusLabelImageLoaded, discFileSystem.FileName);
		logger.InfoFormat("镜像已成功打开:{0}", discFileSystem.FileName);
		((Control)tbDiscImageFile).Text = discFileSystem.FileName;
		((Control)tbDiscImageFile).BackColor = SystemColors.Window;
		if (this.ImageLoaded != null)
		{
			this.ImageLoaded(this, new EventArgs<IDiscFileSystem>(discFileSystem));
		}
		NotifyNewAppStatus(message);
	}

	public void Open()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		((FileDialog)openFileDialog).Filter = discFormatProvider.GetFileDialogFilters((FileDialogFilters != null) ? FileDialogFilters.ToArray() : null);
		if ((int)((CommonDialog)openFileDialog).ShowDialog() == 1)
		{
			Open(((FileDialog)openFileDialog).FileName);
		}
	}

	public void Open(string FileName)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (!File.Exists(FileName))
		{
			logger.ErrorFormat("文件未找到{0}", FileName);
			string text = string.Format(Strings.MsgBoxImageOpenerFileNotFoundErrorWithFormat, Path.GetFullPath(FileName));
			MessageBox.Show((IWin32Window)(object)this, text, Strings.MsgBoxImageOpenerTitle, (MessageBoxButtons)0, (MessageBoxIcon)16);
			NotifyNewAppStatus(text);
			Close();
			return;
		}
		string extension = Path.GetExtension(FileName);
		if (!discFormatProvider.IsFileExtensionSupported(extension))
		{
			logger.ErrorFormat("文件{0}的文件扩展名不支持", FileName);
			string text2 = string.Format(Strings.MsgBoxImageOpenerBadFileExtensionErrorWithFormat, Path.GetExtension(FileName));
			MessageBox.Show((IWin32Window)(object)this, text2, Strings.MsgBoxImageOpenerTitle, (MessageBoxButtons)0, (MessageBoxIcon)16);
			NotifyNewAppStatus(text2);
			Close();
			return;
		}
		SelectedDiscImage = FileName;
		IImageFileFormat imageFileFormat = discFormatProvider.FindImageFileFormatForFileExtension(extension);
		((FileDialog)openFileDialog).InitialDirectory = Path.GetDirectoryName(SelectedDiscImage);
		((FileDialog)openFileDialog).FileName = Path.GetFileName(SelectedDiscImage);
		if (((FileDialog)openFileDialog).FilterIndex > 1)
		{
			((FileDialog)openFileDialog).FilterIndex = discFormatProvider.GetFileFormatIndex(imageFileFormat);
		}
		formLoading = new FormLoading(Strings.DiscViewOpenerImageLoadingTitle, Strings.DiscViewOpenerImageLoadingMessage);
		discOpener.FileOpenerProgressChanged += GDRomFileSystem_GDRomImageOpenProgressChanged;
		discOpener.FileOpenerCompleted += GDRomFileSystem_GDRomImageOpenCompleted;
		discOpener.OpenImageAsync(SelectedDiscImage, imageFileFormat.ImageFileConverter, Settings.Default.ImageReaderComputePathTable);
	}

	public void Close()
	{
		((Control)tbDiscImageFile).Text = string.Empty;
		((Control)tbDiscImageFile).BackColor = SystemColors.Menu;
		SelectedDiscImage = string.Empty;
		discOpener.CloseImage();
		if (this.ImageNotLoaded != null)
		{
			this.ImageNotLoaded(this, new EventArgs());
		}
	}

	private void btOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void NotifyNewAppStatus(string message)
	{
		if (NotifyStatusEvents)
		{
			AppStatus.NotifyNewAppStatus(message);
		}
	}

	private string GetErrorMessage(Exception e)
	{
		if (e is DiscFileSystemException)
		{
			return string.Format(Strings.StatusLabelImageError, Strings.DiscViewOpenerNoFileSystemError);
		}
		if (e is InitialProgramException)
		{
			string arg = string.Format(Strings.DiscViewOpenerInvalidInitialProgram, e.Message);
			return string.Format(Strings.StatusLabelImageError, arg);
		}
		if (e is DiscFormatException)
		{
			return string.Format(Strings.StatusLabelImageError, e.Message);
		}
		return string.Format(Strings.StatusLabelImageError, Strings.DiscViewOpenerUnknownError);
	}

	private void GDRomFileSystem_GDRomImageOpenCompleted(object sender, UserProcessCompletedEventArgs e)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		((Form)formLoading).Close();
		formLoading = null;
		discOpener.FileOpenerProgressChanged -= GDRomFileSystem_GDRomImageOpenProgressChanged;
		discOpener.FileOpenerCompleted -= GDRomFileSystem_GDRomImageOpenCompleted;
		if (e.Error != null)
		{
			string errorMessage = GetErrorMessage(e.Error);
			logger.ErrorFormat("无法打开镜像{0}:{1}", e.ResourceName, e.Error);
			MessageBox.Show((IWin32Window)(object)this, errorMessage, Strings.MsgBoxImageOpenerTitle, (MessageBoxButtons)0, (MessageBoxIcon)16);
			NotifyNewAppStatus(errorMessage);
			Close();
		}
		else
		{
			SetLoadedDiscImage(discOpener.DiscFileSystem);
		}
	}

	private void GDRomFileSystem_GDRomImageOpenProgressChanged(UserProcessProgressChangedEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((Control)formLoading).Visible)
		{
			((Form)formLoading).ShowDialog((IWin32Window)(object)this);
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
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		components = new Container();
		tableLayoutPanel = new TableLayoutPanel();
		tbDiscImageFile = new TextBox();
		btOpen = new Button();
		groupBox = new GroupBox();
		openFileDialog = new OpenFileDialog();
		discOpener = new DiscOpener(components);
		discFormatProvider = new DiscFormatProvider(components);
		((Control)tableLayoutPanel).SuspendLayout();
		((Control)groupBox).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)tableLayoutPanel).AutoSize = true;
		tableLayoutPanel.ColumnCount = 2;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)2, 100f));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)1, 20f));
		tableLayoutPanel.Controls.Add((Control)(object)tbDiscImageFile, 0, 0);
		tableLayoutPanel.Controls.Add((Control)(object)btOpen, 1, 0);
		((Control)tableLayoutPanel).Dock = (DockStyle)5;
		((Control)tableLayoutPanel).Location = new Point(3, 16);
		((Control)tableLayoutPanel).Margin = new Padding(0);
		((Control)tableLayoutPanel).Name = "tableLayoutPanel";
		tableLayoutPanel.RowCount = 1;
		tableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		((Control)tableLayoutPanel).Size = new Size(762, 31);
		((Control)tableLayoutPanel).TabIndex = 0;
		((Control)tbDiscImageFile).BackColor = Color.White;
		((Control)tbDiscImageFile).Dock = (DockStyle)5;
		((TextBoxBase)tbDiscImageFile).HideSelection = false;
		((Control)tbDiscImageFile).Location = new Point(3, 3);
		((Control)tbDiscImageFile).Name = "tbDiscImageFile";
		((TextBoxBase)tbDiscImageFile).ReadOnly = true;
		((Control)tbDiscImageFile).Size = new Size(670, 20);
		((Control)tbDiscImageFile).TabIndex = 1;
		((Control)tbDiscImageFile).TabStop = false;
		((TextBoxBase)tbDiscImageFile).WordWrap = false;
		((Control)btOpen).Anchor = (AnchorStyles)9;
		((Control)btOpen).AutoSize = true;
		((ButtonBase)btOpen).FlatStyle = (FlatStyle)1;
		((Control)btOpen).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btOpen).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btOpen).Location = new Point(679, 1);
		((Control)btOpen).Margin = new Padding(3, 1, 3, 3);
		((Control)btOpen).Name = "btOpen";
		((Control)btOpen).Size = new Size(80, 24);
		((Control)btOpen).TabIndex = 2;
		((Control)btOpen).Text = "打开";
		((ButtonBase)btOpen).UseVisualStyleBackColor = false;
		((Control)btOpen).Click += btOpen_Click;
		((Control)groupBox).BackColor = SystemColors.Window;
		((Control)groupBox).Controls.Add((Control)(object)tableLayoutPanel);
		((Control)groupBox).Dock = (DockStyle)5;
		((Control)groupBox).Location = new Point(4, 4);
		((Control)groupBox).Margin = new Padding(0);
		((Control)groupBox).MaximumSize = new Size(0, 50);
		((Control)groupBox).MinimumSize = new Size(0, 50);
		((Control)groupBox).Name = "groupBox";
		((Control)groupBox).Size = new Size(768, 50);
		((Control)groupBox).TabIndex = 0;
		groupBox.TabStop = false;
		((Control)groupBox).Text = "光盘镜像";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).AutoSize = true;
		((Control)this).Controls.Add((Control)(object)groupBox);
		((Control)this).Name = "DiscViewOpener";
		((Control)this).Padding = new Padding(4);
		((Control)this).Size = new Size(776, 55);
		((Control)tableLayoutPanel).ResumeLayout(false);
		((Control)tableLayoutPanel).PerformLayout();
		((Control)groupBox).ResumeLayout(false);
		((Control)groupBox).PerformLayout();
		((Control)this).ResumeLayout(false);
	}

	static DiscViewOpener()
	{
		logger = Logger.CreateLog();
	}
}
