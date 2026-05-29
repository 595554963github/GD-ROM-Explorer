using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SEGATools.Security;

namespace GDRomExplorer.Forms;

public class FormInitialProgram : Form
{
	private InitialProgramExtended ip;

	private string basePath;

	private IContainer components;

	private Button btClose;

	private TabControl tcInitialProgram;

	private TabPage tpGeneralSettings;

	private InitialProgramGeneralSettingsViewer ipGeneralSettingsViewer;

	private TabPage tpPeripheralSettings;

	private InitialProgramPeripheralsViewer ipPeriperalsViewer;

	private TabPage tpMRImages;

	private InitialProgramImagesViewer ipImagesViewer;

	private TabPage tpLibraryReferences;

	private TabPage tpTrackList;

	private InitialProgramLibraryReferences ipLibraryReferences;

	private InitialProgramTocViewer ipTocViewer;

	public FormInitialProgram(InitialProgramExtended ip, string basePath)
	{
		InitializeComponent();
		((Form)this).StartPosition = (FormStartPosition)4;
		this.ip = ip;
		this.basePath = basePath;
	}

	private void FormIp_Load(object sender, EventArgs e)
	{
		((Control)this).Text = "初始化程序查看器: " + ip.FileName;
		ipGeneralSettingsViewer.LoadInitialProgram(ip);
		ipPeriperalsViewer.LoadInitialProgram(ip);
		ipImagesViewer.LoadInitialProgram(ip, basePath);
		ipLibraryReferences.LoadInitialProgram(ip);
		ipTocViewer.LoadInitialProgram(ip);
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
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		btClose = new Button();
		tcInitialProgram = new TabControl();
		tpGeneralSettings = new TabPage();
		ipGeneralSettingsViewer = new InitialProgramGeneralSettingsViewer();
		tpPeripheralSettings = new TabPage();
		ipPeriperalsViewer = new InitialProgramPeripheralsViewer();
		tpMRImages = new TabPage();
		ipImagesViewer = new InitialProgramImagesViewer();
		tpLibraryReferences = new TabPage();
		ipLibraryReferences = new InitialProgramLibraryReferences();
		tpTrackList = new TabPage();
		ipTocViewer = new InitialProgramTocViewer();
		((Control)tcInitialProgram).SuspendLayout();
		((Control)tpGeneralSettings).SuspendLayout();
		((Control)tpPeripheralSettings).SuspendLayout();
		((Control)tpMRImages).SuspendLayout();
		((Control)tpLibraryReferences).SuspendLayout();
		((Control)tpTrackList).SuspendLayout();
		((Control)this).SuspendLayout();
		btClose.DialogResult = (DialogResult)2;
		((ButtonBase)btClose).FlatStyle = (FlatStyle)1;
		((Control)btClose).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btClose).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btClose).Location = new Point(378, 292);
		((Control)btClose).Name = "btClose";
		((Control)btClose).Size = new Size(108, 22);
		((Control)btClose).TabIndex = 0;
		((Control)btClose).Text = "关闭";
		((ButtonBase)btClose).UseVisualStyleBackColor = false;
		((Control)tcInitialProgram).Controls.Add((Control)(object)tpGeneralSettings);
		((Control)tcInitialProgram).Controls.Add((Control)(object)tpPeripheralSettings);
		((Control)tcInitialProgram).Controls.Add((Control)(object)tpMRImages);
		((Control)tcInitialProgram).Controls.Add((Control)(object)tpLibraryReferences);
		((Control)tcInitialProgram).Controls.Add((Control)(object)tpTrackList);
		((Control)tcInitialProgram).Location = new Point(12, 12);
		((Control)tcInitialProgram).Name = "tcInitialProgram";
		tcInitialProgram.SelectedIndex = 0;
		((Control)tcInitialProgram).Size = new Size(474, 274);
		((Control)tcInitialProgram).TabIndex = 0;
		((Control)tpGeneralSettings).BackColor = Color.Transparent;
		((Control)tpGeneralSettings).Controls.Add((Control)(object)ipGeneralSettingsViewer);
		((Control)tpGeneralSettings).Cursor = Cursors.Default;
		tpGeneralSettings.Location = new Point(4, 22);
		((Control)tpGeneralSettings).Name = "tpGeneralSettings";
		((Control)tpGeneralSettings).Padding = new Padding(3);
		((Control)tpGeneralSettings).Size = new Size(466, 248);
		tpGeneralSettings.TabIndex = 0;
		((Control)tpGeneralSettings).Text = "常规设置";
		tpGeneralSettings.UseVisualStyleBackColor = true;
		((Control)ipGeneralSettingsViewer).Anchor = (AnchorStyles)15;
		((Control)ipGeneralSettingsViewer).AutoSize = true;
		((Control)ipGeneralSettingsViewer).BackColor = Color.Transparent;
		((Control)ipGeneralSettingsViewer).Location = new Point(3, 3);
		((Control)ipGeneralSettingsViewer).Name = "ipGeneralSettingsViewer";
		((Control)ipGeneralSettingsViewer).Size = new Size(460, 243);
		((Control)ipGeneralSettingsViewer).TabIndex = 12;
		((Control)tpPeripheralSettings).BackColor = Color.Transparent;
		((Control)tpPeripheralSettings).Controls.Add((Control)(object)ipPeriperalsViewer);
		tpPeripheralSettings.Location = new Point(4, 22);
		((Control)tpPeripheralSettings).Name = "tpPeripheralSettings";
		((Control)tpPeripheralSettings).Padding = new Padding(3);
		((Control)tpPeripheralSettings).Size = new Size(466, 248);
		tpPeripheralSettings.TabIndex = 1;
		((Control)tpPeripheralSettings).Text = "外围设置";
		tpPeripheralSettings.UseVisualStyleBackColor = true;
		((Control)ipPeriperalsViewer).Anchor = (AnchorStyles)15;
		((Control)ipPeriperalsViewer).AutoSize = true;
		((Control)ipPeriperalsViewer).BackColor = Color.Transparent;
		((Control)ipPeriperalsViewer).Location = new Point(3, 3);
		((Control)ipPeriperalsViewer).Name = "ipPeriperalsViewer";
		((Control)ipPeriperalsViewer).Size = new Size(463, 242);
		((Control)ipPeriperalsViewer).TabIndex = 13;
		((Control)tpMRImages).BackColor = Color.Transparent;
		((Control)tpMRImages).Controls.Add((Control)(object)ipImagesViewer);
		tpMRImages.Location = new Point(4, 22);
		((Control)tpMRImages).Name = "tpMRImages";
		((Control)tpMRImages).Padding = new Padding(3);
		((Control)tpMRImages).Size = new Size(466, 248);
		tpMRImages.TabIndex = 2;
		((Control)tpMRImages).Text = "MR镜像";
		tpMRImages.UseVisualStyleBackColor = true;
		((Control)ipImagesViewer).BackColor = Color.Transparent;
		((Control)ipImagesViewer).Location = new Point(0, 6);
		((Control)ipImagesViewer).Name = "ipImagesViewer";
		((Control)ipImagesViewer).Size = new Size(463, 239);
		((Control)ipImagesViewer).TabIndex = 0;
		((Control)tpLibraryReferences).BackColor = Color.Transparent;
		((Control)tpLibraryReferences).Controls.Add((Control)(object)ipLibraryReferences);
		tpLibraryReferences.Location = new Point(4, 22);
		((Control)tpLibraryReferences).Name = "tpLibraryReferences";
		((Control)tpLibraryReferences).Padding = new Padding(3);
		((Control)tpLibraryReferences).Size = new Size(466, 248);
		tpLibraryReferences.TabIndex = 3;
		((Control)tpLibraryReferences).Text = "参考库";
		tpLibraryReferences.UseVisualStyleBackColor = true;
		((Control)ipLibraryReferences).BackColor = Color.Transparent;
		((Control)ipLibraryReferences).Dock = (DockStyle)5;
		((Control)ipLibraryReferences).Location = new Point(3, 3);
		((Control)ipLibraryReferences).Name = "ipLibraryReferences";
		((Control)ipLibraryReferences).Size = new Size(460, 242);
		((Control)ipLibraryReferences).TabIndex = 0;
		((Control)tpTrackList).Controls.Add((Control)(object)ipTocViewer);
		tpTrackList.Location = new Point(4, 22);
		((Control)tpTrackList).Name = "tpTrackList";
		((Control)tpTrackList).Padding = new Padding(3);
		((Control)tpTrackList).Size = new Size(466, 248);
		tpTrackList.TabIndex = 4;
		((Control)tpTrackList).Text = "轨道列表";
		tpTrackList.UseVisualStyleBackColor = true;
		((Control)ipTocViewer).BackColor = Color.Transparent;
		((Control)ipTocViewer).Dock = (DockStyle)5;
		((Control)ipTocViewer).Location = new Point(3, 3);
		((Control)ipTocViewer).Name = "ipTocViewer";
		((Control)ipTocViewer).Size = new Size(460, 242);
		((Control)ipTocViewer).TabIndex = 0;
		((Form)this).AcceptButton = (IButtonControl)(object)btClose;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).CancelButton = (IButtonControl)(object)btClose;
		((Form)this).ClientSize = new Size(497, 321);
		((Control)this).Controls.Add((Control)(object)tcInitialProgram);
		((Control)this).Controls.Add((Control)(object)btClose);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormInitialProgram";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "IP查看器";
		((Form)this).Load += FormIp_Load;
		((Control)tcInitialProgram).ResumeLayout(false);
		((Control)tpGeneralSettings).ResumeLayout(false);
		((Control)tpGeneralSettings).PerformLayout();
		((Control)tpPeripheralSettings).ResumeLayout(false);
		((Control)tpPeripheralSettings).PerformLayout();
		((Control)tpMRImages).ResumeLayout(false);
		((Control)tpLibraryReferences).ResumeLayout(false);
		((Control)tpTrackList).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
