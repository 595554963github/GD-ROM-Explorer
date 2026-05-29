using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SEGATools.Audio;
using SEGATools.DiscFileSystem;

namespace GDRomExplorer.Forms;

public class FormGdda : Form
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private IDiscSession discSession;

	private List<IDiscTrack> selectedDiscTracks;

	private IContainer components;

	private Button btConvertSelection;

	private GroupBox groupBox;

	private Button btUnselectAll;

	private Button btInverseSelection;

	private Button btSelectAll;

	private ListView listViewTracks;

	private ColumnHeader columnHeader1;

	private ColumnHeader columnHeader2;

	private Button btClose;

	private FolderBrowserDialog folderBrowserDialogForAudio;

	private SaveFileDialog saveFileDialogForAudio;

	private AudioConversionSettingsViewer audioConversionSettingsViewer;

	public List<IDiscTrack> SelectedDiscTracks => selectedDiscTracks.ToList();

	public AudioConversionSettings AudioConversionSettings => audioConversionSettingsViewer.AudioConversionSettings;

	public FormGdda(IDiscSession discSession)
	{
		InitializeComponent();
		this.discSession = discSession;
		selectedDiscTracks = new List<IDiscTrack>();
	}

	private void frmGdda_Load(object sender, EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		LoadTracks();
		UpdateConvertButton();
		listViewTracks.ItemCheck += new ItemCheckEventHandler(listViewTracks_ItemCheck);
		listViewTracks.ItemChecked += new ItemCheckedEventHandler(listViewTracks_ItemChecked);
		listViewTracks.ItemSelectionChanged += new ListViewItemSelectionChangedEventHandler(listViewTracks_ItemSelectionChanged);
	}

	private void listViewTracks_ItemCheck(object sender, ItemCheckEventArgs e)
	{
		UpdateConvertButton();
	}

	private void listViewTracks_ItemChecked(object sender, ItemCheckedEventArgs e)
	{
		UpdateConvertButton();
	}

	private void listViewTracks_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
	{
		UpdateConvertButton();
	}

	private void UpdateConvertButton()
	{
		((Control)btConvertSelection).Enabled = listViewTracks.CheckedItems.Count > 0;
	}

	private void LoadTracks()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		listViewTracks.BeginUpdate();
		listViewTracks.Items.Clear();
		foreach (IDiscTrack audioTrack in discSession.AudioTracks)
		{
			ListViewItem val = new ListViewItem();
			val.SubItems.Add(audioTrack.ToString());
			val.Tag = audioTrack;
			val.Checked = true;
			val.ToolTipText = audioTrack.FileName;
			listViewTracks.Items.Add(val);
		}
		listViewTracks.EndUpdate();
	}

	private void EnableAll(bool isEnabled)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		foreach (ListViewItem item in listViewTracks.Items)
		{
			ListViewItem val = item;
			val.Checked = isEnabled;
		}
	}

	private void InverseSelection()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		foreach (ListViewItem item in listViewTracks.Items)
		{
			ListViewItem val = item;
			val.Checked = !val.Checked;
		}
	}

	private void btSelectAll_Click(object sender, EventArgs e)
	{
		EnableAll(isEnabled: true);
		UpdateConvertButton();
	}

	private void btUnselectAll_Click(object sender, EventArgs e)
	{
		EnableAll(isEnabled: false);
		UpdateConvertButton();
	}

	private void btInverseSelection_Click(object sender, EventArgs e)
	{
		InverseSelection();
		UpdateConvertButton();
	}

	private void btConvertSelection_Click(object sender, EventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		selectedDiscTracks.Clear();
		foreach (ListViewItem item in listViewTracks.Items)
		{
			ListViewItem val = item;
			if (val.Checked)
			{
				selectedDiscTracks.Add(val.Tag as IDiscTrack);
			}
		}
		if (selectedDiscTracks.Count > 0)
		{
			((Form)this).DialogResult = (DialogResult)1;
		}
		else
		{
			((Form)this).DialogResult = (DialogResult)0;
		}
	}

	private void btClose_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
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
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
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
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Expected O, but got Unknown
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Expected O, but got Unknown
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Expected O, but got Unknown
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Expected O, but got Unknown
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(FormGdda));
		btConvertSelection = new Button();
		groupBox = new GroupBox();
		listViewTracks = new ListView();
		columnHeader1 = new ColumnHeader();
		columnHeader2 = new ColumnHeader();
		btUnselectAll = new Button();
		btInverseSelection = new Button();
		btSelectAll = new Button();
		btClose = new Button();
		folderBrowserDialogForAudio = new FolderBrowserDialog();
		saveFileDialogForAudio = new SaveFileDialog();
		audioConversionSettingsViewer = new AudioConversionSettingsViewer();
		((Control)groupBox).SuspendLayout();
		((Control)this).SuspendLayout();
		((ButtonBase)btConvertSelection).FlatStyle = (FlatStyle)1;
		((Control)btConvertSelection).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btConvertSelection).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btConvertSelection).Location = new Point(248, 225);
		((Control)btConvertSelection).Name = "btConvertSelection";
		((Control)btConvertSelection).Size = new Size(108, 22);
		((Control)btConvertSelection).TabIndex = 5;
		((Control)btConvertSelection).Text = "转换到CDDA";
		((ButtonBase)btConvertSelection).UseVisualStyleBackColor = false;
		((Control)btConvertSelection).Click += btConvertSelection_Click;
		((Control)groupBox).Controls.Add((Control)(object)listViewTracks);
		((Control)groupBox).Controls.Add((Control)(object)btUnselectAll);
		((Control)groupBox).Controls.Add((Control)(object)btInverseSelection);
		((Control)groupBox).Controls.Add((Control)(object)btSelectAll);
		((Control)groupBox).Location = new Point(12, 12);
		((Control)groupBox).Name = "groupBox";
		((Control)groupBox).Size = new Size(344, 183);
		((Control)groupBox).TabIndex = 6;
		groupBox.TabStop = false;
		((Control)groupBox).Text = "选择要转换的GD-DA音轨:";
		listViewTracks.CheckBoxes = true;
		listViewTracks.Columns.AddRange((ColumnHeader[])(object)new ColumnHeader[2] { columnHeader1, columnHeader2 });
		listViewTracks.FullRowSelect = true;
		listViewTracks.HeaderStyle = (ColumnHeaderStyle)0;
		listViewTracks.HideSelection = false;
		((Control)listViewTracks).Location = new Point(6, 47);
		listViewTracks.MultiSelect = false;
		((Control)listViewTracks).Name = "listViewTracks";
		listViewTracks.ShowItemToolTips = true;
		((Control)listViewTracks).Size = new Size(332, 130);
		((Control)listViewTracks).TabIndex = 3;
		listViewTracks.UseCompatibleStateImageBehavior = false;
		listViewTracks.View = (View)1;
		columnHeader1.Text = "";
		columnHeader1.Width = 20;
		columnHeader2.Text = "音轨名称";
		columnHeader2.Width = 280;
		((ButtonBase)btUnselectAll).FlatStyle = (FlatStyle)1;
		((Control)btUnselectAll).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btUnselectAll).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btUnselectAll).Location = new Point(118, 19);
		((Control)btUnselectAll).Name = "btUnselectAll";
		((Control)btUnselectAll).Size = new Size(106, 22);
		((Control)btUnselectAll).TabIndex = 1;
		((Control)btUnselectAll).Text = "取消全选";
		((ButtonBase)btUnselectAll).UseVisualStyleBackColor = false;
		((Control)btUnselectAll).Click += btUnselectAll_Click;
		((ButtonBase)btInverseSelection).FlatStyle = (FlatStyle)1;
		((Control)btInverseSelection).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btInverseSelection).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btInverseSelection).Location = new Point(230, 19);
		((Control)btInverseSelection).Name = "btInverseSelection";
		((Control)btInverseSelection).Size = new Size(106, 22);
		((Control)btInverseSelection).TabIndex = 2;
		((Control)btInverseSelection).Text = "反选";
		((ButtonBase)btInverseSelection).UseVisualStyleBackColor = false;
		((Control)btInverseSelection).Click += btInverseSelection_Click;
		((ButtonBase)btSelectAll).FlatStyle = (FlatStyle)1;
		((Control)btSelectAll).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btSelectAll).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btSelectAll).Location = new Point(6, 19);
		((Control)btSelectAll).Name = "btSelectAll";
		((Control)btSelectAll).Size = new Size(106, 22);
		((Control)btSelectAll).TabIndex = 0;
		((Control)btSelectAll).Text = "全选";
		((ButtonBase)btSelectAll).UseVisualStyleBackColor = false;
		((Control)btSelectAll).Click += btSelectAll_Click;
		btClose.DialogResult = (DialogResult)2;
		((ButtonBase)btClose).FlatStyle = (FlatStyle)1;
		((Control)btClose).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btClose).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btClose).Location = new Point(12, 225);
		((Control)btClose).Name = "btClose";
		((Control)btClose).Size = new Size(108, 22);
		((Control)btClose).TabIndex = 4;
		((Control)btClose).Text = "关闭";
		((ButtonBase)btClose).UseVisualStyleBackColor = false;
		((Control)btClose).Click += btClose_Click;
		((Control)audioConversionSettingsViewer).AutoSize = true;
		((Control)audioConversionSettingsViewer).BackColor = Color.Transparent;
		((Control)audioConversionSettingsViewer).Location = new Point(13, 201);
		((Control)audioConversionSettingsViewer).Name = "audioConversionSettingsViewer";
		((Control)audioConversionSettingsViewer).Size = new Size(343, 23);
		((Control)audioConversionSettingsViewer).TabIndex = 7;
		((Form)this).AcceptButton = (IButtonControl)(object)btConvertSelection;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).CancelButton = (IButtonControl)(object)btClose;
		((Form)this).ClientSize = new Size(368, 259);
		((Control)this).Controls.Add((Control)(object)audioConversionSettingsViewer);
		((Control)this).Controls.Add((Control)(object)btClose);
		((Control)this).Controls.Add((Control)(object)groupBox);
		((Control)this).Controls.Add((Control)(object)btConvertSelection);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormGdda";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "转换GD-DA到CD-DA";
		((Form)this).Load += frmGdda_Load;
		((Control)groupBox).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
