using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SEGATools.Audio;

namespace GDRomExplorer.Forms;

public class FormAudioConversionSettings : Form
{
	private IContainer components;

	private Button btOk;

	private Button btCancel;

	private AudioConversionSettingsViewer audioConversionSettingsViewer;

	public AudioConversionSettings AudioConversionSettings => audioConversionSettingsViewer.AudioConversionSettings;

	public FormAudioConversionSettings()
	{
		InitializeComponent();
	}

	private void btCancel_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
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
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		btOk = new Button();
		btCancel = new Button();
		audioConversionSettingsViewer = new AudioConversionSettingsViewer();
		((Control)this).SuspendLayout();
		btOk.DialogResult = (DialogResult)1;
		((ButtonBase)btOk).FlatStyle = (FlatStyle)1;
		((Control)btOk).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btOk).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btOk).Location = new Point(195, 52);
		((Control)btOk).Name = "btOk";
		((Control)btOk).Size = new Size(127, 22);
		((Control)btOk).TabIndex = 1;
		((Control)btOk).Text = "确定";
		((ButtonBase)btOk).UseVisualStyleBackColor = false;
		btCancel.DialogResult = (DialogResult)2;
		((ButtonBase)btCancel).FlatStyle = (FlatStyle)1;
		((Control)btCancel).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btCancel).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btCancel).Location = new Point(12, 52);
		((Control)btCancel).Name = "btCancel";
		((Control)btCancel).Size = new Size(127, 22);
		((Control)btCancel).TabIndex = 2;
		((Control)btCancel).Text = "取消";
		((ButtonBase)btCancel).UseVisualStyleBackColor = false;
		((Control)btCancel).Click += btCancel_Click;
		((Control)audioConversionSettingsViewer).AutoSize = true;
		((Control)audioConversionSettingsViewer).BackColor = Color.Transparent;
		((Control)audioConversionSettingsViewer).Location = new Point(9, 12);
		((Control)audioConversionSettingsViewer).Name = "audioConversionSettingsViewer";
		((Control)audioConversionSettingsViewer).Size = new Size(325, 23);
		((Control)audioConversionSettingsViewer).TabIndex = 3;
		((Form)this).AcceptButton = (IButtonControl)(object)btOk;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).CancelButton = (IButtonControl)(object)btCancel;
		((Form)this).ClientSize = new Size(334, 86);
		((Control)this).Controls.Add((Control)(object)audioConversionSettingsViewer);
		((Control)this).Controls.Add((Control)(object)btCancel);
		((Control)this).Controls.Add((Control)(object)btOk);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormAudioConversionSettings";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "音频转换选项";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
