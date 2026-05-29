using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GDRomExplorer.Forms;

public class FormLoading : Form
{
	private IContainer components;

	private Label lbLoadingMessage;

	private ProgressBar progressBar;

	public FormLoading(string Title, string Message)
	{
		InitializeComponent();
		((Control)this).Text = Title;
		((Control)lbLoadingMessage).Text = Message;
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
		lbLoadingMessage = new Label();
		progressBar = new ProgressBar();
		((Control)this).SuspendLayout();
		((Control)lbLoadingMessage).Anchor = (AnchorStyles)0;
		lbLoadingMessage.ImageAlign = (ContentAlignment)2;
		((Control)lbLoadingMessage).Location = new Point(12, 9);
		((Control)lbLoadingMessage).Name = "lbLoadingMessage";
		((Control)lbLoadingMessage).Size = new Size(320, 20);
		((Control)lbLoadingMessage).TabIndex = 5;
		((Control)lbLoadingMessage).Text = "消息";
		lbLoadingMessage.TextAlign = (ContentAlignment)16;
		((Control)progressBar).Location = new Point(12, 32);
		progressBar.MarqueeAnimationSpeed = 30;
		((Control)progressBar).Name = "progressBar";
		((Control)progressBar).Size = new Size(320, 23);
		progressBar.Style = (ProgressBarStyle)2;
		((Control)progressBar).TabIndex = 6;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).ClientSize = new Size(344, 62);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)progressBar);
		((Control)this).Controls.Add((Control)(object)lbLoadingMessage);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormLoading";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "标题";
		((Control)this).ResumeLayout(false);
	}
}
