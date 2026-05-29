using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GDRomExplorer.Resources;
using GDRomExplorer.UserControls;
using SEGATools.DiscFileSystem;
using SEGATools.GDEmu;

namespace GDRomExplorer.Forms;

public class FormGDEmuExportSettings : Form
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private FormProcess formProcess;

	private IContainer components;

	private GDEmuExportSettings gdEmuExportSettings;

	private Button btCancel;

	private Button btOk;

	private GDEmuConverter gdEmuConverter;

	public IDiscFileSystem InputDiscImage => gdEmuExportSettings.InputDiscImage;

	public FormGDEmuExportSettings()
	{
		InitializeComponent();
	}

	public FormGDEmuExportSettings(string InitialDirectory)
		: this()
	{
		gdEmuExportSettings.InitialDirectory = InitialDirectory;
	}

	public FormGDEmuExportSettings(IDiscFileSystem DiscFileSystem)
		: this()
	{
		SetLoadedDiscImage(DiscFileSystem);
	}

	private void SetLoadedDiscImage(IDiscFileSystem discFileSystem)
	{
		gdEmuExportSettings.SetLoadedDiscImage(discFileSystem);
	}

	private bool AreSettingsValid()
	{
		if (gdEmuExportSettings.InputDiscImage != null)
		{
			return !string.IsNullOrEmpty(gdEmuExportSettings.ExportOptions.OutputPath);
		}
		return false;
	}

	private void ShowIncompleteMessagBox()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		string text = ((gdEmuExportSettings.InputDiscImage != null) ? Strings.MsgBoxGDEmuSettingsOutputPathMissing : Strings.MsgBoxGDEmuSettingsImageMissing);
		logger.WarnFormat("无法开始转换:{0}", text);
		MessageBox.Show((IWin32Window)(object)this, text, ((Control)this).Text, (MessageBoxButtons)0, (MessageBoxIcon)48);
	}

	private void StartConversion()
	{
		Guid guid = Guid.NewGuid();
		formProcess = FormProcess.createForGDEmuConverter(gdEmuConverter, guid);
		gdEmuConverter.ConvertAsync(gdEmuExportSettings.InputDiscImage, gdEmuExportSettings.ExportOptions, guid);
	}

	private void btOk_Click(object sender, EventArgs e)
	{
		if (AreSettingsValid())
		{
			StartConversion();
		}
		else
		{
			ShowIncompleteMessagBox();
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
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected O, but got Unknown
		components = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(FormGDEmuExportSettings));
		btCancel = new Button();
		btOk = new Button();
		gdEmuExportSettings = new GDEmuExportSettings();
		gdEmuConverter = new GDEmuConverter(components);
		((Control)this).SuspendLayout();
		btCancel.DialogResult = (DialogResult)2;
		((ButtonBase)btCancel).FlatStyle = (FlatStyle)1;
		((Control)btCancel).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btCancel).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btCancel).Location = new Point(12, 174);
		((Control)btCancel).Name = "btCancel";
		((Control)btCancel).Size = new Size(127, 22);
		((Control)btCancel).TabIndex = 2;
		((Control)btCancel).Text = "关闭";
		((ButtonBase)btCancel).UseVisualStyleBackColor = false;
		((Control)btOk).CausesValidation = false;
		((ButtonBase)btOk).FlatStyle = (FlatStyle)1;
		((Control)btOk).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btOk).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btOk).Location = new Point(340, 174);
		((Control)btOk).Name = "btOk";
		((Control)btOk).Size = new Size(127, 22);
		((Control)btOk).TabIndex = 1;
		((Control)btOk).Text = "确定";
		((ButtonBase)btOk).UseVisualStyleBackColor = false;
		((Control)btOk).Click += btOk_Click;
		((Control)gdEmuExportSettings).AutoSize = true;
		((Control)gdEmuExportSettings).BackColor = SystemColors.Window;
		gdEmuExportSettings.InitialDirectory = "";
		((Control)gdEmuExportSettings).Location = new Point(0, 0);
		((Control)gdEmuExportSettings).Name = "gdEmuExportSettings";
		((Control)gdEmuExportSettings).Size = new Size(480, 157);
		((Control)gdEmuExportSettings).TabIndex = 0;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).CancelButton = (IButtonControl)(object)btCancel;
		((Control)this).CausesValidation = false;
		((Form)this).ClientSize = new Size(479, 208);
		((Control)this).Controls.Add((Control)(object)btCancel);
		((Control)this).Controls.Add((Control)(object)btOk);
		((Control)this).Controls.Add((Control)(object)gdEmuExportSettings);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormGDEmuExportSettings";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "为GDEMU导出GDI";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
