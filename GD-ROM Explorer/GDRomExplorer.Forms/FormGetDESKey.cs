using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GDRomExplorer.Resources;
using SEGATools.Encrypt;

namespace GDRomExplorer.Forms;

public class FormGetDESKey : Form
{
	private enum ButtonLabel : short
	{
		ExtractAndDecrypt,
		EncryptOnly,
		DecryptOnly
	}

	private IContainer components;

	private TextBox tbDESKey;

	private Label lbDESKey;

	private Button btProceed;

	private Button btCancel;

	public DESKey DESKey { get; private set; }

	public static FormGetDESKey aGetDESKeyFormWithDecryptLabel()
	{
		return new FormGetDESKey(ButtonLabel.DecryptOnly, null);
	}

	public static FormGetDESKey aGetDESKeyFormWithEncryptLabel()
	{
		return new FormGetDESKey(ButtonLabel.EncryptOnly, null);
	}

	public static FormGetDESKey aGetDESKeyFormWithExtractAndDecryptLabel(DESKey inputDESKey)
	{
		return new FormGetDESKey(ButtonLabel.ExtractAndDecrypt, inputDESKey);
	}

	private FormGetDESKey()
		: this(ButtonLabel.ExtractAndDecrypt, null)
	{
	}

	private FormGetDESKey(ButtonLabel buttonLabel, DESKey suggestedDESKey)
	{
		string extractButtonLabel = buttonLabel switch
		{
			ButtonLabel.ExtractAndDecrypt => Strings.DESKeyFormButtonLabelExtractAndDecrypt, 
			ButtonLabel.DecryptOnly => Strings.DESKeyFormButtonLabelDecrypt, 
			ButtonLabel.EncryptOnly => Strings.DESKeyFormButtonLabelEncrypt, 
			_ => Strings.DESKeyFormButtonLabelDecrypt, 
		};
		DESKey = suggestedDESKey;
		Initialize(extractButtonLabel);
	}

	private void Initialize(string extractButtonLabel)
	{
		InitializeComponent();
		((Form)this).Activated += FormGetDESKey_Activated;
		((Control)btProceed).Text = extractButtonLabel;
		tbDESKey.CharacterCasing = (CharacterCasing)1;
		((Control)tbDESKey).TextChanged += tbDESKey_TextChanged;
	}

	private void ValidateDESKey(string key)
	{
		string key2 = key.Trim();
		if (DESKey.TryParse(key2))
		{
			DESKey = DESKey.Parse(key2);
			((Control)btProceed).Enabled = true;
		}
		else
		{
			DESKey = null;
			((Control)btProceed).Enabled = false;
		}
	}

	private void FormGetDESKey_Load(object sender, EventArgs e)
	{
		((Control)btProceed).Enabled = false;
		((Control)tbDESKey).Text = ((DESKey != null) ? DESKey.KeyString : string.Empty);
		((Control)tbDESKey).Focus();
	}

	private void FormGetDESKey_Activated(object sender, EventArgs e)
	{
		if (Clipboard.ContainsText() && DESKey.TryParse(Clipboard.GetText().Trim()))
		{
			((Control)tbDESKey).Text = Clipboard.GetText().Trim();
		}
	}

	private void tbDESKey_TextChanged(object sender, EventArgs e)
	{
		ValidateDESKey(((Control)tbDESKey).Text);
	}

	private void btProceed_Click(object sender, EventArgs e)
	{
		ValidateDESKey(((Control)tbDESKey).Text);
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
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		tbDESKey = new TextBox();
		lbDESKey = new Label();
		btProceed = new Button();
		btCancel = new Button();
		((Control)this).SuspendLayout();
		((Control)tbDESKey).Location = new Point(71, 6);
		((TextBoxBase)tbDESKey).MaxLength = 16;
		((Control)tbDESKey).Name = "tbDESKey";
		((Control)tbDESKey).Size = new Size(210, 20);
		((Control)tbDESKey).TabIndex = 0;
		tbDESKey.TextAlign = (HorizontalAlignment)2;
		((Control)lbDESKey).AutoSize = true;
		((Control)lbDESKey).Location = new Point(12, 9);
		((Control)lbDESKey).Name = "lbDESKey";
		((Control)lbDESKey).Size = new Size(53, 13);
		((Control)lbDESKey).TabIndex = 2;
		((Control)lbDESKey).Text = "DES密钥:";
		btProceed.DialogResult = (DialogResult)1;
		((ButtonBase)btProceed).FlatStyle = (FlatStyle)1;
		((Control)btProceed).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btProceed).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btProceed).Location = new Point(154, 32);
		((Control)btProceed).Name = "btProceed";
		((Control)btProceed).Size = new Size(127, 22);
		((Control)btProceed).TabIndex = 1;
		((Control)btProceed).Text = "确定";
		((ButtonBase)btProceed).UseVisualStyleBackColor = false;
		((Control)btProceed).Click += btProceed_Click;
		btCancel.DialogResult = (DialogResult)2;
		((ButtonBase)btCancel).FlatStyle = (FlatStyle)1;
		((Control)btCancel).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btCancel).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btCancel).Location = new Point(15, 32);
		((Control)btCancel).Name = "btCancel";
		((Control)btCancel).Size = new Size(127, 22);
		((Control)btCancel).TabIndex = 2;
		((Control)btCancel).Text = "取消";
		((ButtonBase)btCancel).UseVisualStyleBackColor = false;
		((Control)btCancel).Click += btCancel_Click;
		((Form)this).AcceptButton = (IButtonControl)(object)btProceed;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).CancelButton = (IButtonControl)(object)btCancel;
		((Form)this).ClientSize = new Size(295, 65);
		((Control)this).Controls.Add((Control)(object)btCancel);
		((Control)this).Controls.Add((Control)(object)btProceed);
		((Control)this).Controls.Add((Control)(object)tbDESKey);
		((Control)this).Controls.Add((Control)(object)lbDESKey);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormGetDESKey";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "输入Naomi DES密钥";
		((Form)this).Load += FormGetDESKey_Load;
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
