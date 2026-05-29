using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using GDRomExplorer.Properties;
using GDRomExplorer.Resources;
using SEGATools.Disc;
using SEGATools.FileFormat;
using SEGATools.Registry;

namespace GDRomExplorer.Forms;

public class FormSettings : Form
{
	private class CheckedListBoxItem
	{
		public string FileExtension { get; private set; }

		public string FileDescription { get; private set; }

		public IImageFileFormat ImageFileFormat { get; private set; }

		internal CheckedListBoxItem(string FileExtension, string FileDescription, IImageFileFormat ImageFileFormat)
		{
			this.FileExtension = FileExtension;
			this.FileDescription = FileDescription;
			this.ImageFileFormat = ImageFileFormat;
		}

		public override string ToString()
		{
			return $"*{FileExtension.ToUpper(CultureInfo.InvariantCulture)} - {FileDescription}";
		}
	}

	private static readonly Logger.ILog logger = Logger.CreateLog();

	private readonly List<CheckedListBoxItem> initialFileExtensions;

	private IContainer components;

	private TableLayoutPanel tableLayoutPanel;

	private Button btSaveClose;

	private Button btCancel;

	private TabControl tabControl;

	private TabPage tpAppSettings;

	private TabPage tpImageReaderSettings;

	private DiscFormatProvider discFormatProvider;

	private GroupBox gbFileExtensions;

	private CheckedListBox checkedListBox;

	private FlowLayoutPanel flowLayoutPanel;

	private LinkLabel lbCheckAll;

	private LinkLabel lbSelectNone;

	private TableLayoutPanel tableLayoutPanelImageReading;

	private GroupBox gbImageReaderOptions;

	private CheckBox cbComputePathTable;

	private Label lbInfoPathTable;

	public FormSettings()
	{
		InitializeComponent();
		initialFileExtensions = new List<CheckedListBoxItem>();
		FillFileAssociationList();
		cbComputePathTable.Checked = Settings.Default.ImageReaderComputePathTable;
		((Control)lbInfoPathTable).Text = Strings.SettingsInfoPathTable;
	}

	private string GetFileAssociationInfoName(string FileExtension)
	{
		return "GDRomExplorer" + FileExtension;
	}

	private void FillFileAssociationList()
	{
		(((CheckedListBox.ObjectCollection)checkedListBox.Items)).Clear();
		foreach (IImageFileFormat item in discFormatProvider.SupportedFileFormat)
		{
			for (int i = 0; i < item.FileExtentions.Length; i++)
			{
				string fileExtension = item.FileExtentions[i];
				string fileDescription = item.FileExtentionDescriptions[i];
				bool flag = IsExtensionAssociatedToApplication(fileExtension);
				CheckedListBoxItem checkedListBoxItem = new CheckedListBoxItem(fileExtension, fileDescription, item);
				if (flag)
				{
					initialFileExtensions.Add(checkedListBoxItem);
				}
				checkedListBox.Items.Add((object)checkedListBoxItem, flag);
			}
		}
	}

	private bool IsExtensionAssociatedToApplication(string fileExtension)
	{
		FileAssociationInfo fileAssociationInfo = new FileAssociationInfo(fileExtension);
		if (fileAssociationInfo.Exists)
		{
			return fileAssociationInfo.ProgID.Equals(GetFileAssociationInfoName(fileExtension));
		}
		return false;
	}

	private void AddFileAssociation(CheckedListBoxItem item)
	{
		FileAssociationInfo fileAssociationInfo = new FileAssociationInfo(item.FileExtension);
		fileAssociationInfo.Create(GetFileAssociationInfoName(item.FileExtension));
		string fullPath = Path.GetFullPath(Environment.GetCommandLineArgs()[0]);
		ProgramAssociationInfo programAssociationInfo = new ProgramAssociationInfo(fileAssociationInfo.ProgID);
		programAssociationInfo.Create(item.FileDescription, new ProgramVerb("Open", fullPath + " \"%1\""));
		string path = fullPath;
		programAssociationInfo.DefaultIcon = new ProgramIcon(path, 1);
	}

	private void RemoveFileAssociation(string fileExtension)
	{
		FileAssociationInfo fileAssociationInfo = new FileAssociationInfo(fileExtension);
		if (IsExtensionAssociatedToApplication(fileExtension))
		{
			ProgramAssociationInfo programAssociationInfo = new ProgramAssociationInfo(fileAssociationInfo.ProgID);
			if (programAssociationInfo.Exists)
			{
				programAssociationInfo.Delete();
			}
			fileAssociationInfo.Delete();
		}
	}

	private void UpdateFileExtensions()
	{
		logger.Info("Updating file extensions");
		foreach (CheckedListBoxItem item in ((CheckedListBox.ObjectCollection)checkedListBox.Items))
		{
			bool flag = initialFileExtensions.Contains(item);
			bool flag2 = checkedListBox.CheckedItems.Contains((object)item);
			if (!flag && flag2)
			{
				AddFileAssociation(item);
			}
			if (flag && !flag2)
			{
				RemoveFileAssociation(item.FileExtension);
			}
		}
	}

	private void UpdateImageReaderSettings()
	{
		logger.Info("Updating image reader settings");
		Settings.Default.ImageReaderComputePathTable = cbComputePathTable.Checked;
	}

	private void btSaveClose_Click(object sender, EventArgs e)
	{
		UpdateFileExtensions();
		UpdateImageReaderSettings();
		AppStatus.NotifyNewAppStatus(Strings.SettingsSaved);
	}

	private void lbSelectNone_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		for (int i = 0; i < (((CheckedListBox.ObjectCollection)checkedListBox.Items)).Count; i++)
		{
			checkedListBox.SetItemChecked(i, false);
		}
	}

	private void lbCheckAll_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		for (int i = 0; i < (((CheckedListBox.ObjectCollection)checkedListBox.Items)).Count; i++)
		{
			checkedListBox.SetItemChecked(i, true);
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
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
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected O, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected O, but got Unknown
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Expected O, but got Unknown
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Expected O, but got Unknown
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Expected O, but got Unknown
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Expected O, but got Unknown
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Expected O, but got Unknown
		//IL_091c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Expected O, but got Unknown
		tableLayoutPanel = new TableLayoutPanel();
		btCancel = new Button();
		btSaveClose = new Button();
		tabControl = new TabControl();
		tpAppSettings = new TabPage();
		gbFileExtensions = new GroupBox();
		flowLayoutPanel = new FlowLayoutPanel();
		lbCheckAll = new LinkLabel();
		lbSelectNone = new LinkLabel();
		checkedListBox = new CheckedListBox();
		tpImageReaderSettings = new TabPage();
		tableLayoutPanelImageReading = new TableLayoutPanel();
		gbImageReaderOptions = new GroupBox();
		lbInfoPathTable = new Label();
		cbComputePathTable = new CheckBox();
		discFormatProvider = new DiscFormatProvider();
		((Control)tableLayoutPanel).SuspendLayout();
		((Control)tabControl).SuspendLayout();
		((Control)tpAppSettings).SuspendLayout();
		((Control)gbFileExtensions).SuspendLayout();
		((Control)flowLayoutPanel).SuspendLayout();
		((Control)tpImageReaderSettings).SuspendLayout();
		((Control)tableLayoutPanelImageReading).SuspendLayout();
		((Control)gbImageReaderOptions).SuspendLayout();
		((Control)this).SuspendLayout();
		tableLayoutPanel.ColumnCount = 2;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		tableLayoutPanel.Controls.Add((Control)(object)btCancel, 0, 1);
		tableLayoutPanel.Controls.Add((Control)(object)btSaveClose, 1, 1);
		tableLayoutPanel.Controls.Add((Control)(object)tabControl, 0, 0);
		((Control)tableLayoutPanel).Dock = (DockStyle)5;
		((Control)tableLayoutPanel).Location = new Point(0, 0);
		((Control)tableLayoutPanel).Name = "tableLayoutPanel";
		tableLayoutPanel.RowCount = 2;
		tableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 89.3617f));
		tableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 10.6383f));
		tableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)1, 20f));
		((Control)tableLayoutPanel).Size = new Size(271, 235);
		((Control)tableLayoutPanel).TabIndex = 0;
		btCancel.DialogResult = (DialogResult)2;
		((Control)btCancel).Dock = (DockStyle)5;
		((ButtonBase)btCancel).FlatStyle = (FlatStyle)1;
		((Control)btCancel).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btCancel).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btCancel).Location = new Point(3, 212);
		((Control)btCancel).Name = "btCancel";
		((Control)btCancel).Size = new Size(129, 20);
		((Control)btCancel).TabIndex = 11;
		((Control)btCancel).Text = "取消";
		((ButtonBase)btCancel).UseVisualStyleBackColor = false;
		btSaveClose.DialogResult = (DialogResult)2;
		((Control)btSaveClose).Dock = (DockStyle)5;
		((ButtonBase)btSaveClose).FlatStyle = (FlatStyle)1;
		((Control)btSaveClose).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btSaveClose).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btSaveClose).Location = new Point(138, 212);
		((Control)btSaveClose).Name = "btSaveClose";
		((Control)btSaveClose).Size = new Size(130, 20);
		((Control)btSaveClose).TabIndex = 10;
		((Control)btSaveClose).Text = "确定";
		((ButtonBase)btSaveClose).UseVisualStyleBackColor = false;
		((Control)btSaveClose).Click += btSaveClose_Click;
		tableLayoutPanel.SetColumnSpan((Control)(object)tabControl, 2);
		((Control)tabControl).Controls.Add((Control)(object)tpAppSettings);
		((Control)tabControl).Controls.Add((Control)(object)tpImageReaderSettings);
		((Control)tabControl).Dock = (DockStyle)5;
		((Control)tabControl).Location = new Point(3, 3);
		((Control)tabControl).Name = "tabControl";
		tabControl.SelectedIndex = 0;
		((Control)tabControl).Size = new Size(265, 203);
		((Control)tabControl).TabIndex = 12;
		((Control)tpAppSettings).BackColor = SystemColors.Window;
		((Control)tpAppSettings).Controls.Add((Control)(object)gbFileExtensions);
		tpAppSettings.Location = new Point(4, 22);
		((Control)tpAppSettings).Name = "tpAppSettings";
		((Control)tpAppSettings).Padding = new Padding(3);
		((Control)tpAppSettings).Size = new Size(257, 177);
		tpAppSettings.TabIndex = 0;
		((Control)tpAppSettings).Text = "常规";
		((Control)gbFileExtensions).BackColor = SystemColors.Window;
		((Control)gbFileExtensions).Controls.Add((Control)(object)flowLayoutPanel);
		((Control)gbFileExtensions).Controls.Add((Control)(object)checkedListBox);
		((Control)gbFileExtensions).Dock = (DockStyle)1;
		((Control)gbFileExtensions).Location = new Point(3, 3);
		((Control)gbFileExtensions).Name = "gbFileExtensions";
		((Control)gbFileExtensions).Size = new Size(251, 167);
		((Control)gbFileExtensions).TabIndex = 1;
		gbFileExtensions.TabStop = false;
		((Control)gbFileExtensions).Text = "文件扩展名:";
		((Control)flowLayoutPanel).Controls.Add((Control)(object)lbCheckAll);
		((Control)flowLayoutPanel).Controls.Add((Control)(object)lbSelectNone);
		((Control)flowLayoutPanel).Dock = (DockStyle)2;
		((Control)flowLayoutPanel).Location = new Point(3, 147);
		((Control)flowLayoutPanel).Name = "flowLayoutPanel";
		((Control)flowLayoutPanel).Size = new Size(245, 17);
		((Control)flowLayoutPanel).TabIndex = 3;
		((Control)lbCheckAll).AutoSize = true;
		((Control)lbCheckAll).Dock = (DockStyle)2;
		((Control)lbCheckAll).Location = new Point(3, 0);
		((Control)lbCheckAll).Name = "lbCheckAll";
		((Control)lbCheckAll).Size = new Size(48, 13);
		((Control)lbCheckAll).TabIndex = 6;
		((Label)lbCheckAll).TabStop = true;
		((Control)lbCheckAll).Text = "全选";
		lbCheckAll.LinkClicked += new LinkLabelLinkClickedEventHandler(lbCheckAll_LinkClicked);
		((Control)lbSelectNone).AutoSize = true;
		((Control)lbSelectNone).Dock = (DockStyle)2;
		((Control)lbSelectNone).Location = new Point(57, 0);
		((Control)lbSelectNone).Name = "lbSelectNone";
		((Control)lbSelectNone).Size = new Size(62, 13);
		((Control)lbSelectNone).TabIndex = 7;
		((Label)lbSelectNone).TabStop = true;
		((Control)lbSelectNone).Text = "全不选";
		lbSelectNone.LinkClicked += new LinkLabelLinkClickedEventHandler(lbSelectNone_LinkClicked);
		checkedListBox.CheckOnClick = true;
		((Control)checkedListBox).Dock = (DockStyle)1;
		((Control)checkedListBox).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)checkedListBox).FormattingEnabled = true;
		((Control)checkedListBox).Location = new Point(3, 16);
		((Control)checkedListBox).Name = "checkedListBox";
		((Control)checkedListBox).Size = new Size(245, 124);
		((ListBox)checkedListBox).Sorted = true;
		((Control)checkedListBox).TabIndex = 1;
		((Control)tpImageReaderSettings).BackColor = SystemColors.Window;
		((Control)tpImageReaderSettings).Controls.Add((Control)(object)tableLayoutPanelImageReading);
		tpImageReaderSettings.Location = new Point(4, 22);
		((Control)tpImageReaderSettings).Name = "tpImageReaderSettings";
		((Control)tpImageReaderSettings).Padding = new Padding(3);
		((Control)tpImageReaderSettings).Size = new Size(257, 177);
		tpImageReaderSettings.TabIndex = 1;
		((Control)tpImageReaderSettings).Text = "镜像读取";
		((Control)tableLayoutPanelImageReading).BackColor = Color.Transparent;
		tableLayoutPanelImageReading.ColumnCount = 1;
		tableLayoutPanelImageReading.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		tableLayoutPanelImageReading.Controls.Add((Control)(object)gbImageReaderOptions, 0, 0);
		((Control)tableLayoutPanelImageReading).Dock = (DockStyle)5;
		((Control)tableLayoutPanelImageReading).Location = new Point(3, 3);
		((Control)tableLayoutPanelImageReading).Name = "tableLayoutPanelImageReading";
		tableLayoutPanelImageReading.RowCount = 1;
		tableLayoutPanelImageReading.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		((Control)tableLayoutPanelImageReading).Size = new Size(251, 171);
		((Control)tableLayoutPanelImageReading).TabIndex = 0;
		((Control)gbImageReaderOptions).Controls.Add((Control)(object)lbInfoPathTable);
		((Control)gbImageReaderOptions).Controls.Add((Control)(object)cbComputePathTable);
		((Control)gbImageReaderOptions).Dock = (DockStyle)1;
		((Control)gbImageReaderOptions).Location = new Point(3, 3);
		((Control)gbImageReaderOptions).Name = "gbImageReaderOptions";
		((Control)gbImageReaderOptions).Size = new Size(245, 90);
		((Control)gbImageReaderOptions).TabIndex = 0;
		gbImageReaderOptions.TabStop = false;
		((Control)gbImageReaderOptions).Text = "ISO9660文件系统:";
		((Control)lbInfoPathTable).Dock = (DockStyle)2;
		((Control)lbInfoPathTable).Location = new Point(3, 40);
		((Control)lbInfoPathTable).Name = "lbInfoPathTable";
		((Control)lbInfoPathTable).Size = new Size(239, 47);
		((Control)lbInfoPathTable).TabIndex = 1;
		((Control)lbInfoPathTable).Text = "信息路径表";
		((Control)cbComputePathTable).AutoSize = true;
		((Control)cbComputePathTable).Location = new Point(7, 20);
		((Control)cbComputePathTable).Name = "cbComputePathTable";
		((Control)cbComputePathTable).Size = new Size(118, 17);
		((Control)cbComputePathTable).TabIndex = 0;
		((Control)cbComputePathTable).Text = "计算路径表";
		((ButtonBase)cbComputePathTable).UseVisualStyleBackColor = true;
		((Form)this).AcceptButton = (IButtonControl)(object)btSaveClose;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).CancelButton = (IButtonControl)(object)btCancel;
		((Form)this).ClientSize = new Size(271, 235);
		((Control)this).Controls.Add((Control)(object)tableLayoutPanel);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormSettings";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "设置";
		((Control)tableLayoutPanel).ResumeLayout(false);
		((Control)tabControl).ResumeLayout(false);
		((Control)tpAppSettings).ResumeLayout(false);
		((Control)gbFileExtensions).ResumeLayout(false);
		((Control)flowLayoutPanel).ResumeLayout(false);
		((Control)flowLayoutPanel).PerformLayout();
		((Control)tpImageReaderSettings).ResumeLayout(false);
		((Control)tableLayoutPanelImageReading).ResumeLayout(false);
		((Control)gbImageReaderOptions).ResumeLayout(false);
		((Control)gbImageReaderOptions).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
