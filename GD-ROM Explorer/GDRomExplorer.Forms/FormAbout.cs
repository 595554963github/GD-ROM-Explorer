using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using GDRomExplorer.Properties;
using GDRomExplorer.Resources;

namespace GDRomExplorer.Forms;

internal class FormAbout : Form
{
	private IContainer components;

	private TableLayoutPanel tableLayoutPanel;

	private PictureBox logoPictureBox;

	private TextBox textBoxDescription;

	private TableLayoutPanel tableLayoutPanelButton;

	private Button okButton;

	private PictureBox pictureBoxPaypal;

	private Panel panel1;

	private LinkLabel llblog;

	public string AssemblyTitle
	{
		get
		{
			object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), inherit: false);
			if (customAttributes.Length > 0)
			{
				AssemblyTitleAttribute assemblyTitleAttribute = (AssemblyTitleAttribute)customAttributes[0];
				if (!string.IsNullOrEmpty(assemblyTitleAttribute.Title))
				{
					return assemblyTitleAttribute.Title;
				}
			}
			return Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().Location);
		}
	}

	public string AssemblyVersion
	{
		get
		{
			Version version = Assembly.GetExecutingAssembly().GetName().Version;
			return $"{version.Major}.{version.Minor}.{version.Build}";
		}
	}

	public string AssemblyBuildSHA1
	{
		get
		{
			try
			{
				return typeof(AssemblyGitBuildSHA1).Assembly.GetCustomAttributes(typeof(AssemblyGitBuildSHA1), inherit: false).Cast<AssemblyGitBuildSHA1>().First()
					.GitBuildSHA1;
			}
			catch (Exception)
			{
				return "unknown";
			}
		}
	}

	public string AssemblyBuildBranch
	{
		get
		{
			try
			{
				return typeof(AssemblyGitBuildBranch).Assembly.GetCustomAttributes(typeof(AssemblyGitBuildBranch), inherit: false).Cast<AssemblyGitBuildBranch>().First()
					.GitBuildBranch;
			}
			catch (Exception)
			{
				return "unknown";
			}
		}
	}

	public string AssemblyDescription
	{
		get
		{
			object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), inherit: false);
			if (customAttributes.Length == 0)
			{
				return "";
			}
			return ((AssemblyDescriptionAttribute)customAttributes[0]).Description;
		}
	}

	public string AssemblyProduct
	{
		get
		{
			object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), inherit: false);
			if (customAttributes.Length == 0)
			{
				return "";
			}
			return ((AssemblyProductAttribute)customAttributes[0]).Product;
		}
	}

	public string AssemblyCopyright
	{
		get
		{
			object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), inherit: false);
			if (customAttributes.Length == 0)
			{
				return "";
			}
			return ((AssemblyCopyrightAttribute)customAttributes[0]).Copyright;
		}
	}

	public string AssemblyCompany
	{
		get
		{
			object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), inherit: false);
			if (customAttributes.Length == 0)
			{
				return "";
			}
			return ((AssemblyCompanyAttribute)customAttributes[0]).Company;
		}
	}

	public FormAbout()
	{
		InitializeComponent();
		((Control)this).Text = $"关于{AssemblyTitle}";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"{AssemblyProduct}");
		stringBuilder.AppendLine($"版本{AssemblyVersion}生成{AssemblyBuildSHA1}");
		stringBuilder.Append($"由{AssemblyCompany} ({AssemblyCopyright})创建");
		((Control)textBoxDescription).Text = stringBuilder.ToString();
		((Control)llblog).Text = Strings.GoToBlogLinkTitle;
	}

	private void paypalDonatePictureBox_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start(Settings.Default.PayPalDonateUrl);
		}
		catch
		{
		}
	}

	private void llblog_LinkClicked(object sender, EventArgs e)
	{
		try
		{
			Process.Start(Settings.Default.BlogUrl);
		}
		catch
		{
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
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected O, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Expected O, but got Unknown
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected O, but got Unknown
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Expected O, but got Unknown
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Expected O, but got Unknown
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Expected O, but got Unknown
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Expected O, but got Unknown
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Expected O, but got Unknown
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(FormAbout));
		tableLayoutPanel = new TableLayoutPanel();
		logoPictureBox = new PictureBox();
		textBoxDescription = new TextBox();
		tableLayoutPanelButton = new TableLayoutPanel();
		pictureBoxPaypal = new PictureBox();
		panel1 = new Panel();
		llblog = new LinkLabel();
		okButton = new Button();
		((Control)tableLayoutPanel).SuspendLayout();
		((ISupportInitialize)logoPictureBox).BeginInit();
		((Control)tableLayoutPanelButton).SuspendLayout();
		((ISupportInitialize)pictureBoxPaypal).BeginInit();
		((Control)panel1).SuspendLayout();
		((Control)this).SuspendLayout();
		tableLayoutPanel.ColumnCount = 2;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)2, 33f));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)2, 67f));
		tableLayoutPanel.Controls.Add((Control)(object)logoPictureBox, 0, 0);
		tableLayoutPanel.Controls.Add((Control)(object)textBoxDescription, 1, 0);
		tableLayoutPanel.Controls.Add((Control)(object)tableLayoutPanelButton, 1, 1);
		((Control)tableLayoutPanel).Dock = (DockStyle)5;
		((Control)tableLayoutPanel).Location = new Point(9, 9);
		((Control)tableLayoutPanel).Name = "tableLayoutPanel";
		tableLayoutPanel.RowCount = 2;
		tableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 42.64706f));
		tableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 57.35294f));
		tableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)1, 20f));
		((Control)tableLayoutPanel).Size = new Size(417, 136);
		((Control)tableLayoutPanel).TabIndex = 0;
		((Control)logoPictureBox).Dock = (DockStyle)5;
		logoPictureBox.Image = (Image)componentResourceManager.GetObject("logoPictureBox.Image");
		((Control)logoPictureBox).Location = new Point(3, 3);
		((Control)logoPictureBox).Name = "logoPictureBox";
		tableLayoutPanel.SetRowSpan((Control)(object)logoPictureBox, 2);
		((Control)logoPictureBox).Size = new Size(131, 130);
		logoPictureBox.TabIndex = 12;
		logoPictureBox.TabStop = false;
		((Control)textBoxDescription).BackColor = SystemColors.Window;
		((TextBoxBase)textBoxDescription).BorderStyle = (BorderStyle)0;
		((Control)textBoxDescription).Dock = (DockStyle)5;
		((Control)textBoxDescription).Location = new Point(143, 3);
		((Control)textBoxDescription).Margin = new Padding(6, 3, 3, 3);
		((TextBoxBase)textBoxDescription).Multiline = true;
		((Control)textBoxDescription).Name = "textBoxDescription";
		((TextBoxBase)textBoxDescription).ReadOnly = true;
		((Control)textBoxDescription).Size = new Size(271, 52);
		((Control)textBoxDescription).TabIndex = 23;
		((Control)textBoxDescription).TabStop = false;
		((Control)textBoxDescription).Text = "描述";
		tableLayoutPanelButton.ColumnCount = 2;
		tableLayoutPanelButton.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		tableLayoutPanelButton.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		tableLayoutPanelButton.Controls.Add((Control)(object)pictureBoxPaypal, 1, 0);
		tableLayoutPanelButton.Controls.Add((Control)(object)panel1, 0, 0);
		tableLayoutPanelButton.Controls.Add((Control)(object)okButton, 1, 1);
		((Control)tableLayoutPanelButton).Dock = (DockStyle)5;
		((Control)tableLayoutPanelButton).Location = new Point(140, 61);
		((Control)tableLayoutPanelButton).Name = "tableLayoutPanelButton";
		tableLayoutPanelButton.RowCount = 2;
		tableLayoutPanelButton.RowStyles.Add(new RowStyle((SizeType)2, 100f));
		tableLayoutPanelButton.RowStyles.Add(new RowStyle((SizeType)1, 37f));
		tableLayoutPanelButton.RowStyles.Add(new RowStyle((SizeType)1, 20f));
		((Control)tableLayoutPanelButton).Size = new Size(274, 72);
		((Control)tableLayoutPanelButton).TabIndex = 27;
		pictureBoxPaypal.Image = (Image)(object)GDRomExplorer.Properties.Resources.paypal_donate;
		((Control)pictureBoxPaypal).Location = new Point(140, 3);
		((Control)pictureBoxPaypal).Name = "pictureBoxPaypal";
		((Control)pictureBoxPaypal).Size = new Size(131, 29);
		pictureBoxPaypal.SizeMode = (PictureBoxSizeMode)3;
		pictureBoxPaypal.TabIndex = 28;
		pictureBoxPaypal.TabStop = false;
		((Control)pictureBoxPaypal).Click += paypalDonatePictureBox_Click;
		((Control)panel1).Controls.Add((Control)(object)llblog);
		((Control)panel1).Dock = (DockStyle)5;
		((Control)panel1).Location = new Point(3, 3);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(131, 29);
		((Control)panel1).TabIndex = 33;
		llblog.ActiveLinkColor = Color.FromArgb(248, 48, 0);
		((Control)llblog).AutoSize = true;
		llblog.LinkBehavior = (LinkBehavior)2;
		llblog.LinkColor = Color.FromArgb(248, 48, 0);
		((Control)llblog).Location = new Point(25, 8);
		((Control)llblog).Name = "llblog";
		((Control)llblog).Size = new Size(40, 13);
		((Control)llblog).TabIndex = 24;
		((Label)llblog).TabStop = true;
		((Control)llblog).Text = "博客链接";
		((Label)llblog).TextAlign = (ContentAlignment)32;
		((Control)llblog).Click += llblog_LinkClicked;
		((Control)okButton).Anchor = (AnchorStyles)0;
		okButton.DialogResult = (DialogResult)1;
		((ButtonBase)okButton).FlatStyle = (FlatStyle)1;
		((Control)okButton).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)okButton).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)okButton).Location = new Point(151, 42);
		((Control)okButton).Name = "okButton";
		((Control)okButton).Size = new Size(108, 22);
		((Control)okButton).TabIndex = 31;
		((Control)okButton).Text = "&确定";
		((ButtonBase)okButton).UseVisualStyleBackColor = false;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).ClientSize = new Size(435, 154);
		((Control)this).Controls.Add((Control)(object)tableLayoutPanel);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormAbout";
		((Control)this).Padding = new Padding(9);
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "AboutBox";
		((Control)tableLayoutPanel).ResumeLayout(false);
		((Control)tableLayoutPanel).PerformLayout();
		((ISupportInitialize)logoPictureBox).EndInit();
		((Control)tableLayoutPanelButton).ResumeLayout(false);
		((ISupportInitialize)pictureBoxPaypal).EndInit();
		((Control)panel1).ResumeLayout(false);
		((Control)panel1).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
