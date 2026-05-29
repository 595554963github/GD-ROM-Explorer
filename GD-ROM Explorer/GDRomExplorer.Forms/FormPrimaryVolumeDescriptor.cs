using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GDRomExplorer.UserControls;
using ImageReader.ISO9660.VolumeDescriptors;

namespace GDRomExplorer.Forms;

public class FormPrimaryVolumeDescriptor : Form
{
	private PrimaryVolumeDescriptor PrimaryVolumeDescriptor;

	private IContainer components;

	private Button btClose;

	private PrimaryVolumeDescriptorViewer primaryVolumeDescriptorViewer;

	public FormPrimaryVolumeDescriptor(PrimaryVolumeDescriptor PrimaryVolumeDescriptor)
	{
		InitializeComponent();
		this.PrimaryVolumeDescriptor = PrimaryVolumeDescriptor;
	}

	private void FormInfo_Load(object sender, EventArgs e)
	{
		primaryVolumeDescriptorViewer.LoadPrimaryVolumeDescriptor(PrimaryVolumeDescriptor);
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
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(FormPrimaryVolumeDescriptor));
		btClose = new Button();
		primaryVolumeDescriptorViewer = new PrimaryVolumeDescriptorViewer();
		((Control)this).SuspendLayout();
		btClose.DialogResult = (DialogResult)2;
		((ButtonBase)btClose).FlatStyle = (FlatStyle)1;
		((Control)btClose).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btClose).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btClose).Location = new Point(466, 198);
		((Control)btClose).Name = "btClose";
		((Control)btClose).Size = new Size(108, 22);
		((Control)btClose).TabIndex = 1;
		((Control)btClose).Text = "关闭";
		((ButtonBase)btClose).UseVisualStyleBackColor = false;
		((Control)primaryVolumeDescriptorViewer).AutoSize = true;
		((Control)primaryVolumeDescriptorViewer).Location = new Point(5, 8);
		((Control)primaryVolumeDescriptorViewer).Margin = new Padding(1);
		((Control)primaryVolumeDescriptorViewer).Name = "primaryVolumeDescriptorViewer";
		((Control)primaryVolumeDescriptorViewer).Size = new Size(571, 181);
		((Control)primaryVolumeDescriptorViewer).TabIndex = 2;
		((Form)this).AcceptButton = (IButtonControl)(object)btClose;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).CancelButton = (IButtonControl)(object)btClose;
		((Form)this).ClientSize = new Size(584, 226);
		((Control)this).Controls.Add((Control)(object)primaryVolumeDescriptorViewer);
		((Control)this).Controls.Add((Control)(object)btClose);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormPrimaryVolumeDescriptor";
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "主卷描述符查看器";
		((Form)this).Load += FormInfo_Load;
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
