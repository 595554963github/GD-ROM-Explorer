using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GDRomExplorer.Events;
using SEGATools.DiscFileSystem;
using SEGATools.GDEmu;

namespace GDRomExplorer.UserControls;

public class GDEmuExportSettings : UserControl
{
	private IContainer components;

	private FolderBrowserDialog folderBrowserDialog;

	private GroupBox gbOutputDiscImage;

	private TextBox tbAppOutputFolder;

	private Button btSelectOutputFolder;

	private DiscViewOpener discViewOpener;

	private GroupBox gbExportOptions;

	private FlowLayoutPanel flpExportOptions;

	private CheckBox cbRegionFree;

	private CheckBox cbForceVGA;

	public string InitialDirectory
	{
		get
		{
			return folderBrowserDialog.SelectedPath;
		}
		set
		{
			folderBrowserDialog.SelectedPath = value;
			discViewOpener.InitialDirectory = value;
		}
	}

	public IDiscFileSystem InputDiscImage { get; private set; }

	public GDEmuExportOptions ExportOptions { get; private set; }

	private static GDEmuExportOptions GetDefaultOptions()
	{
		GDEmuExportOptions gDEmuExportOptions = new GDEmuExportOptions();
		gDEmuExportOptions.ForceVGA = true;
		gDEmuExportOptions.RegionFree = true;
		return gDEmuExportOptions;
	}

	public GDEmuExportSettings()
	{
		InitializeComponent();
		ExportOptions = GetDefaultOptions();
		cbRegionFree.Checked = ExportOptions.RegionFree;
		cbForceVGA.Checked = ExportOptions.ForceVGA;
		InitializeUI();
	}

	public void SetLoadedDiscImage(IDiscFileSystem discFileSystem)
	{
		InputDiscImage = discFileSystem;
		discViewOpener.SetLoadedDiscImage(discFileSystem);
		InitialDirectory = Path.GetDirectoryName(discFileSystem.FileName);
	}

	private void InitializeUI()
	{
		discViewOpener.ImageLoaded += discViewOpener_ImageLoaded;
		discViewOpener.ImageNotLoaded += discViewOpener_ImageNotLoaded;
		cbRegionFree.CheckedChanged += cbRegionFree_CheckedChanged;
		cbForceVGA.CheckedChanged += cbForceVGA_CheckedChanged;
	}

	private void discViewOpener_ImageNotLoaded(object sender, EventArgs e)
	{
		InputDiscImage = null;
	}

	private void discViewOpener_ImageLoaded(object sender, EventArgs<IDiscFileSystem> e)
	{
		InputDiscImage = e.Value;
		InitialDirectory = Path.GetDirectoryName(InputDiscImage.FileName);
	}

	private void btSelectOutputFolder_Click(object sender, EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)((CommonDialog)folderBrowserDialog).ShowDialog() == 1)
		{
			((Control)tbAppOutputFolder).Text = Path.Combine(folderBrowserDialog.SelectedPath, ExportOptions.GDIFileName);
			ExportOptions.OutputPath = folderBrowserDialog.SelectedPath;
		}
	}

	private void cbForceVGA_CheckedChanged(object sender, EventArgs e)
	{
		ExportOptions.ForceVGA = cbForceVGA.Checked;
	}

	private void cbRegionFree_CheckedChanged(object sender, EventArgs e)
	{
		ExportOptions.RegionFree = cbRegionFree.Checked;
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
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GDEmuExportSettings));
		folderBrowserDialog = new FolderBrowserDialog();
		gbOutputDiscImage = new GroupBox();
		btSelectOutputFolder = new Button();
		tbAppOutputFolder = new TextBox();
		gbExportOptions = new GroupBox();
		flpExportOptions = new FlowLayoutPanel();
		cbRegionFree = new CheckBox();
		cbForceVGA = new CheckBox();
		discViewOpener = new DiscViewOpener();
		((Control)gbOutputDiscImage).SuspendLayout();
		((Control)gbExportOptions).SuspendLayout();
		((Control)flpExportOptions).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)gbOutputDiscImage).BackColor = SystemColors.Window;
		((Control)gbOutputDiscImage).Controls.Add((Control)(object)btSelectOutputFolder);
		((Control)gbOutputDiscImage).Controls.Add((Control)(object)tbAppOutputFolder);
		((Control)gbOutputDiscImage).Location = new Point(3, 60);
		((Control)gbOutputDiscImage).Name = "gbOutputDiscImage";
		((Control)gbOutputDiscImage).Padding = new Padding(0);
		((Control)gbOutputDiscImage).Size = new Size(473, 46);
		((Control)gbOutputDiscImage).TabIndex = 1;
		gbOutputDiscImage.TabStop = false;
		((Control)gbOutputDiscImage).Text = "输出光盘镜像:";
		((Control)btSelectOutputFolder).CausesValidation = false;
		((ButtonBase)btSelectOutputFolder).FlatStyle = (FlatStyle)1;
		((Control)btSelectOutputFolder).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btSelectOutputFolder).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btSelectOutputFolder).Location = new Point(388, 14);
		((Control)btSelectOutputFolder).Name = "btSelectOutputFolder";
		((Control)btSelectOutputFolder).Size = new Size(79, 24);
		((Control)btSelectOutputFolder).TabIndex = 2;
		((Control)btSelectOutputFolder).Text = "...";
		((ButtonBase)btSelectOutputFolder).UseVisualStyleBackColor = false;
		((Control)btSelectOutputFolder).Click += btSelectOutputFolder_Click;
		((Control)tbAppOutputFolder).BackColor = SystemColors.Window;
		((Control)tbAppOutputFolder).Location = new Point(6, 17);
		((Control)tbAppOutputFolder).Name = "tbAppOutputFolder";
		((TextBoxBase)tbAppOutputFolder).ReadOnly = true;
		((Control)tbAppOutputFolder).Size = new Size(376, 20);
		((Control)tbAppOutputFolder).TabIndex = 3;
		((Control)tbAppOutputFolder).TabStop = false;
		((Control)gbExportOptions).BackColor = SystemColors.Window;
		((Control)gbExportOptions).Controls.Add((Control)(object)flpExportOptions);
		((Control)gbExportOptions).Location = new Point(4, 112);
		((Control)gbExportOptions).Name = "gbExportOptions";
		((Control)gbExportOptions).Padding = new Padding(3, 0, 3, 3);
		((Control)gbExportOptions).Size = new Size(473, 42);
		((Control)gbExportOptions).TabIndex = 4;
		gbExportOptions.TabStop = false;
		((Control)gbExportOptions).Text = "导出选项:";
		((Control)flpExportOptions).AutoSize = true;
		((Control)flpExportOptions).Controls.Add((Control)(object)cbRegionFree);
		((Control)flpExportOptions).Controls.Add((Control)(object)cbForceVGA);
		((Control)flpExportOptions).Dock = (DockStyle)5;
		((Control)flpExportOptions).Location = new Point(3, 13);
		((Control)flpExportOptions).Name = "flpExportOptions";
		((Control)flpExportOptions).Padding = new Padding(3);
		((Control)flpExportOptions).Size = new Size(467, 26);
		((Control)flpExportOptions).TabIndex = 0;
		((Control)cbRegionFree).AutoSize = true;
		((Control)cbRegionFree).Location = new Point(6, 6);
		((Control)cbRegionFree).Name = "cbRegionFree";
		((Control)cbRegionFree).Size = new Size(84, 17);
		((Control)cbRegionFree).TabIndex = 0;
		((Control)cbRegionFree).Text = "无区域限制";
		((ButtonBase)cbRegionFree).UseVisualStyleBackColor = true;
		((Control)cbForceVGA).AutoSize = true;
		((Control)cbForceVGA).Location = new Point(96, 6);
		((Control)cbForceVGA).Name = "cbForceVGA";
		((Control)cbForceVGA).Size = new Size(78, 17);
		((Control)cbForceVGA).TabIndex = 1;
		((Control)cbForceVGA).Text = "强制VGA";
		((ButtonBase)cbForceVGA).UseVisualStyleBackColor = true;
		((Control)discViewOpener).AutoSize = true;
		((Control)discViewOpener).BackColor = SystemColors.Window;
		discViewOpener.ButtonText = "打开";
		discViewOpener.FileDialogFilters = (List<string>)componentResourceManager.GetObject("discViewOpener.FileDialogFilters");
		discViewOpener.InitialDirectory = "";
		((Control)discViewOpener).Location = new Point(0, 0);
		((Control)discViewOpener).Margin = new Padding(0);
		((Control)discViewOpener).Name = "discViewOpener";
		discViewOpener.NotifyStatusEvents = false;
		((Control)discViewOpener).Padding = new Padding(3);
		((Control)discViewOpener).Size = new Size(479, 57);
		((Control)discViewOpener).TabIndex = 0;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).AutoSize = true;
		((Control)this).BackColor = SystemColors.Window;
		((Control)this).Controls.Add((Control)(object)gbExportOptions);
		((Control)this).Controls.Add((Control)(object)gbOutputDiscImage);
		((Control)this).Controls.Add((Control)(object)discViewOpener);
		((Control)this).Name = "GDEmuExportSettings";
		((Control)this).Size = new Size(480, 157);
		((Control)gbOutputDiscImage).ResumeLayout(false);
		((Control)gbOutputDiscImage).PerformLayout();
		((Control)gbExportOptions).ResumeLayout(false);
		((Control)gbExportOptions).PerformLayout();
		((Control)flpExportOptions).ResumeLayout(false);
		((Control)flpExportOptions).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
