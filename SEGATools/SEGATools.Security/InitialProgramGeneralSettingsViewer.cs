using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SEGATools.Binary;

namespace SEGATools.Security;

public class InitialProgramGeneralSettingsViewer : UserControl
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private IContainer components;

	private ToolTip toolTip;

	private Label lbHardwareId;

	private Label lbMakerId;

	private Label lbCrc;

	private Label lbReleaseDate;

	private Label lbMedia;

	private Label lbProductId;

	private FlowLayoutPanel fplArea;

	private CheckBox cbAreaJapan;

	private CheckBox cbAreaUs;

	private CheckBox cbAreaEurope;

	private GroupBox gbSupportedAreas;

	private Label lbFirstReadFilename;

	private Label lbCompagnyName;

	private Label lbApplicationTitle;

	private TextBox tbHardwareId;

	private TextBox tbMakerId;

	private TextBox tbProductId;

	private TextBox tbProductVersion;

	private TextBox tbMedia;

	private TextBox tbCrc;

	private TextBox tbReleaseDate;

	private TextBox tbFirstFileName;

	private FlowLayoutPanel flpSegaLibrary;

	private GroupBox gbSegaAIPLibrary;

	private TextBox tbCompagnyName;

	private TextBox tbApplicationName;

	private FlowLayoutPanel flpMediaOptions;

	private CheckBox cbMediaOptionsVgaSupport;

	private CheckBox cbMediaOptionsUseWindowsCe;

	private GroupBox gbMediaOptions;

	private RadioButton rbSegaLibraryRoundZero;

	private RadioButton rbSegaLibraryRoundNearest;

	public InitialProgramGeneralSettingsViewer()
	{
		InitializeComponent();
	}

	public void LoadInitialProgram(InitialProgramExtended ip)
	{
		if (ip != null)
		{
			((Control)tbApplicationName).Text = ip.SoftwareName.Trim();
			((Control)tbHardwareId).Text = ip.HardwareID;
			((Control)tbMakerId).Text = ip.MakerID;
			((Control)tbFirstFileName).Text = ip.MainBinary.Trim();
			((Control)tbCompagnyName).Text = ip.CompanyName.Trim();
			((Control)tbProductId).Text = ip.ProductID.Trim();
			((Control)tbProductVersion).Text = ip.ProductVersion.Trim();
			((Control)tbReleaseDate).Text = ip.ReleaseDate.Date.ToString("yyyy/MM/dd");
			((Control)tbMedia).Text = ip.DeviceInformation.Trim();
			SetCRC(ip);
			SetAreaSymbols(ip);
			SetOther(ip);
			if (ip.Libraries != null)
			{
				SetAIPLibrary(ip);
			}
		}
	}

	private void SetCRC(InitialProgram ip)
	{
		((Control)tbCrc).Text = ip.CRC;
		((Control)tbCrc).ForeColor = Color.White;
		if (!ip.IsCRCValid)
		{
			((Control)tbCrc).BackColor = Color.Red;
			toolTip.SetToolTip((Control)(object)tbCrc, $"Incorrect CRC! Should be {ip.ComputedCRC}");
		}
		else
		{
			((Control)tbCrc).BackColor = Color.Green;
		}
	}

	private void SetAreaSymbols(InitialProgram ip)
	{
		cbAreaJapan.Checked = ip.SupportJapanArea;
		cbAreaUs.Checked = ip.SupportUsaArea;
		cbAreaEurope.Checked = ip.SupportEuropeArea;
	}

	private void SetOther(InitialProgram ip)
	{
		cbMediaOptionsVgaSupport.Checked = ip.SupportVga;
		cbMediaOptionsUseWindowsCe.Checked = ip.UseWindowsCE;
	}

	private void SetAIPLibrary(InitialProgramExtended ip)
	{
		RadioButton obj = rbSegaLibraryRoundZero;
		bool enabled = (((Control)rbSegaLibraryRoundNearest).Enabled = false);
		((Control)obj).Enabled = enabled;
		RadioButton obj2 = rbSegaLibraryRoundZero;
		bool @checked = (rbSegaLibraryRoundNearest.Checked = false);
		obj2.Checked = @checked;
		SEGALibrary sEGALibrary = ip.Libraries.Find((SEGALibrary library) => library.GetLibraryType() == SEGALibraryType.AIP);
		if (sEGALibrary != null)
		{
			SEGALibrary sEGALibrary2 = ip.Libraries.Find((SEGALibrary library) => library.GetLibraryType() == SEGALibraryType.FLASH_MEMORY_MANAGER);
			SEGALibraryVersion version = SEGALibrary.AIP_103.Version;
			if (sEGALibrary2 != null)
			{
				version = SEGALibrary.AIPf_105.Version;
			}
			RadioButton obj3 = rbSegaLibraryRoundZero;
			bool enabled2 = (((Control)rbSegaLibraryRoundNearest).Enabled = false);
			((Control)obj3).Enabled = enabled2;
			RadioButton obj4 = rbSegaLibraryRoundZero;
			bool checked2 = (rbSegaLibraryRoundNearest.Checked = false);
			obj4.Checked = checked2;
			if (sEGALibrary.Version.CompareTo(version) <= 0)
			{
				rbSegaLibraryRoundZero.Checked = true;
			}
			else
			{
				rbSegaLibraryRoundNearest.Checked = true;
			}
			if (!ip.UseWindowsCE)
			{
				RadioButton obj5 = rbSegaLibraryRoundZero;
				bool enabled3 = (((Control)rbSegaLibraryRoundNearest).Enabled = true);
				((Control)obj5).Enabled = enabled3;
			}
			((Control)gbSegaAIPLibrary).Text = "SEGA AIP Library: v" + sEGALibrary.Version;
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Expected O, but got Unknown
		//IL_0e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e85: Expected O, but got Unknown
		components = new Container();
		toolTip = new ToolTip(components);
		lbHardwareId = new Label();
		lbMakerId = new Label();
		lbCrc = new Label();
		lbReleaseDate = new Label();
		lbMedia = new Label();
		lbProductId = new Label();
		fplArea = new FlowLayoutPanel();
		cbAreaJapan = new CheckBox();
		cbAreaUs = new CheckBox();
		cbAreaEurope = new CheckBox();
		gbSupportedAreas = new GroupBox();
		lbFirstReadFilename = new Label();
		lbCompagnyName = new Label();
		lbApplicationTitle = new Label();
		tbHardwareId = new TextBox();
		tbMakerId = new TextBox();
		tbProductId = new TextBox();
		tbProductVersion = new TextBox();
		tbMedia = new TextBox();
		tbCrc = new TextBox();
		tbReleaseDate = new TextBox();
		tbFirstFileName = new TextBox();
		flpSegaLibrary = new FlowLayoutPanel();
		rbSegaLibraryRoundZero = new RadioButton();
		rbSegaLibraryRoundNearest = new RadioButton();
		gbSegaAIPLibrary = new GroupBox();
		tbCompagnyName = new TextBox();
		tbApplicationName = new TextBox();
		flpMediaOptions = new FlowLayoutPanel();
		cbMediaOptionsVgaSupport = new CheckBox();
		cbMediaOptionsUseWindowsCe = new CheckBox();
		gbMediaOptions = new GroupBox();
		((Control)fplArea).SuspendLayout();
		((Control)gbSupportedAreas).SuspendLayout();
		((Control)flpSegaLibrary).SuspendLayout();
		((Control)gbSegaAIPLibrary).SuspendLayout();
		((Control)flpMediaOptions).SuspendLayout();
		((Control)gbMediaOptions).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)lbHardwareId).AutoSize = true;
		((Control)lbHardwareId).Location = new Point(3, 55);
		((Control)lbHardwareId).Name = "lbHardwareId";
		((Control)lbHardwareId).Size = new Size(70, 13);
		((Control)lbHardwareId).TabIndex = 0;
		((Control)lbHardwareId).Text = "硬件ID:";
		((Control)lbMakerId).AutoSize = true;
		((Control)lbMakerId).Location = new Point(3, 94);
		((Control)lbMakerId).Name = "lbMakerId";
		((Control)lbMakerId).Size = new Size(54, 13);
		((Control)lbMakerId).TabIndex = 0;
		((Control)lbMakerId).Text = "制造商ID:";
		((Control)lbCrc).AutoSize = true;
		((Control)lbCrc).Location = new Point(340, 152);
		((Control)lbCrc).Name = "lbCrc";
		((Control)lbCrc).Size = new Size(32, 13);
		((Control)lbCrc).TabIndex = 0;
		((Control)lbCrc).Text = "CRC:";
		((Control)lbReleaseDate).AutoSize = true;
		((Control)lbReleaseDate).Location = new Point(155, 133);
		((Control)lbReleaseDate).Name = "lbReleaseDate";
		((Control)lbReleaseDate).Size = new Size(73, 13);
		((Control)lbReleaseDate).TabIndex = 0;
		((Control)lbReleaseDate).Text = "发布日期:";
		((Control)lbMedia).AutoSize = true;
		((Control)lbMedia).Location = new Point(245, 133);
		((Control)lbMedia).Name = "lbMedia";
		((Control)lbMedia).Size = new Size(39, 13);
		((Control)lbMedia).TabIndex = 0;
		((Control)lbMedia).Text = "介质:";
		((Control)lbProductId).AutoSize = true;
		((Control)lbProductId).Location = new Point(155, 94);
		((Control)lbProductId).Name = "lbProductId";
		((Control)lbProductId).Size = new Size(61, 13);
		((Control)lbProductId).TabIndex = 0;
		((Control)lbProductId).Text = "产品ID:";
		((Control)fplArea).AutoSize = true;
		((Control)fplArea).Controls.Add((Control)(object)cbAreaJapan);
		((Control)fplArea).Controls.Add((Control)(object)cbAreaUs);
		((Control)fplArea).Controls.Add((Control)(object)cbAreaEurope);
		((Control)fplArea).Dock = (DockStyle)5;
		fplArea.FlowDirection = (FlowDirection)1;
		((Control)fplArea).Location = new Point(3, 16);
		((Control)fplArea).Name = "fplArea";
		((Control)fplArea).Size = new Size(112, 69);
		((Control)fplArea).TabIndex = 0;
		cbAreaJapan.AutoCheck = false;
		((Control)cbAreaJapan).AutoSize = true;
		((Control)cbAreaJapan).Location = new Point(3, 3);
		((Control)cbAreaJapan).Name = "cbAreaJapan";
		((Control)cbAreaJapan).Size = new Size(55, 17);
		((Control)cbAreaJapan).TabIndex = 11;
		((Control)cbAreaJapan).Text = "日本";
		((ButtonBase)cbAreaJapan).UseVisualStyleBackColor = true;
		cbAreaUs.AutoCheck = false;
		((Control)cbAreaUs).AutoSize = true;
		((Control)cbAreaUs).Location = new Point(3, 26);
		((Control)cbAreaUs).Name = "cbAreaUs";
		((Control)cbAreaUs).Size = new Size(48, 17);
		((Control)cbAreaUs).TabIndex = 12;
		((Control)cbAreaUs).Text = "美国";
		((ButtonBase)cbAreaUs).UseVisualStyleBackColor = true;
		cbAreaEurope.AutoCheck = false;
		((Control)cbAreaEurope).AutoSize = true;
		((Control)cbAreaEurope).Location = new Point(3, 49);
		((Control)cbAreaEurope).Name = "cbAreaEurope";
		((Control)cbAreaEurope).Size = new Size(60, 17);
		((Control)cbAreaEurope).TabIndex = 13;
		((Control)cbAreaEurope).Text = "欧洲";
		((ButtonBase)cbAreaEurope).UseVisualStyleBackColor = true;
		((Control)gbSupportedAreas).AutoSize = true;
		((Control)gbSupportedAreas).Controls.Add((Control)(object)fplArea);
		((Control)gbSupportedAreas).Location = new Point(336, 58);
		((Control)gbSupportedAreas).Name = "gbSupportedAreas";
		((Control)gbSupportedAreas).Size = new Size(118, 88);
		((Control)gbSupportedAreas).TabIndex = 0;
		gbSupportedAreas.TabStop = false;
		((Control)gbSupportedAreas).Text = "支持区域:";
		((Control)lbFirstReadFilename).AutoSize = true;
		((Control)lbFirstReadFilename).Location = new Point(3, 133);
		((Control)lbFirstReadFilename).Name = "lbFirstReadFilename";
		((Control)lbFirstReadFilename).Size = new Size(95, 13);
		((Control)lbFirstReadFilename).TabIndex = 0;
		((Control)lbFirstReadFilename).Text = "首个读取文件名:";
		((Control)lbCompagnyName).AutoSize = true;
		((Control)lbCompagnyName).Location = new Point(155, 55);
		((Control)lbCompagnyName).Name = "lbCompagnyName";
		((Control)lbCompagnyName).Size = new Size(89, 13);
		((Control)lbCompagnyName).TabIndex = 0;
		((Control)lbCompagnyName).Text = "公司名称:";
		((Control)lbApplicationTitle).AutoSize = true;
		((Control)lbApplicationTitle).Location = new Point(3, 0);
		((Control)lbApplicationTitle).Name = "lbApplicationTitle";
		((Control)lbApplicationTitle).Size = new Size(81, 13);
		((Control)lbApplicationTitle).TabIndex = 0;
		((Control)lbApplicationTitle).Text = "应用程序标题:";
		((Control)tbHardwareId).BackColor = Color.White;
		((Control)tbHardwareId).Location = new Point(6, 71);
		((TextBoxBase)tbHardwareId).MaxLength = 15;
		((Control)tbHardwareId).Name = "tbHardwareId";
		((TextBoxBase)tbHardwareId).ReadOnly = true;
		((Control)tbHardwareId).Size = new Size(143, 20);
		((Control)tbHardwareId).TabIndex = 2;
		((Control)tbHardwareId).Text = "SEGA SEGAKATANA";
		tbHardwareId.TextAlign = (HorizontalAlignment)2;
		((Control)tbMakerId).BackColor = Color.White;
		((Control)tbMakerId).Location = new Point(6, 110);
		((Control)tbMakerId).Name = "tbMakerId";
		((TextBoxBase)tbMakerId).ReadOnly = true;
		((Control)tbMakerId).Size = new Size(143, 20);
		((Control)tbMakerId).TabIndex = 4;
		((Control)tbMakerId).Text = "SEGA企业";
		tbMakerId.TextAlign = (HorizontalAlignment)2;
		((Control)tbProductId).BackColor = Color.White;
		((Control)tbProductId).Location = new Point(158, 110);
		((Control)tbProductId).Name = "tbProductId";
		((TextBoxBase)tbProductId).ReadOnly = true;
		((Control)tbProductId).Size = new Size(81, 20);
		((Control)tbProductId).TabIndex = 5;
		tbProductId.TextAlign = (HorizontalAlignment)2;
		((Control)tbProductVersion).BackColor = Color.White;
		((Control)tbProductVersion).Location = new Point(248, 110);
		((Control)tbProductVersion).Name = "tbProductVersion";
		((TextBoxBase)tbProductVersion).ReadOnly = true;
		((Control)tbProductVersion).Size = new Size(81, 20);
		((Control)tbProductVersion).TabIndex = 6;
		tbProductVersion.TextAlign = (HorizontalAlignment)2;
		((Control)tbMedia).BackColor = Color.White;
		((Control)tbMedia).Location = new Point(248, 149);
		((Control)tbMedia).Name = "tbMedia";
		((TextBoxBase)tbMedia).ReadOnly = true;
		((Control)tbMedia).Size = new Size(81, 20);
		((Control)tbMedia).TabIndex = 9;
		tbMedia.TextAlign = (HorizontalAlignment)2;
		((Control)tbCrc).BackColor = Color.White;
		((Control)tbCrc).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tbCrc).ForeColor = Color.White;
		((Control)tbCrc).Location = new Point(378, 149);
		((Control)tbCrc).Name = "tbCrc";
		((TextBoxBase)tbCrc).ReadOnly = true;
		((Control)tbCrc).Size = new Size(76, 20);
		((Control)tbCrc).TabIndex = 10;
		((Control)tbCrc).Text = "FFFF";
		tbCrc.TextAlign = (HorizontalAlignment)2;
		((Control)tbReleaseDate).BackColor = Color.White;
		((Control)tbReleaseDate).Location = new Point(158, 149);
		((Control)tbReleaseDate).Name = "tbReleaseDate";
		((TextBoxBase)tbReleaseDate).ReadOnly = true;
		((Control)tbReleaseDate).Size = new Size(81, 20);
		((Control)tbReleaseDate).TabIndex = 8;
		tbReleaseDate.TextAlign = (HorizontalAlignment)2;
		((Control)tbFirstFileName).BackColor = Color.White;
		((Control)tbFirstFileName).Location = new Point(6, 149);
		((Control)tbFirstFileName).Name = "tbFirstFileName";
		((TextBoxBase)tbFirstFileName).ReadOnly = true;
		((Control)tbFirstFileName).Size = new Size(143, 20);
		((Control)tbFirstFileName).TabIndex = 7;
		tbFirstFileName.TextAlign = (HorizontalAlignment)2;
		((Control)flpSegaLibrary).AutoSize = true;
		((Control)flpSegaLibrary).Controls.Add((Control)(object)rbSegaLibraryRoundZero);
		((Control)flpSegaLibrary).Controls.Add((Control)(object)rbSegaLibraryRoundNearest);
		((Control)flpSegaLibrary).Dock = (DockStyle)5;
		flpSegaLibrary.FlowDirection = (FlowDirection)1;
		((Control)flpSegaLibrary).Location = new Point(3, 16);
		((Control)flpSegaLibrary).Name = "flpSegaLibrary";
		((Control)flpSegaLibrary).Size = new Size(227, 46);
		((Control)flpSegaLibrary).TabIndex = 0;
		rbSegaLibraryRoundZero.AutoCheck = false;
		((Control)rbSegaLibraryRoundZero).AutoSize = true;
		((Control)rbSegaLibraryRoundZero).Location = new Point(3, 3);
		((Control)rbSegaLibraryRoundZero).Name = "rbSegaLibraryRoundZero";
		((Control)rbSegaLibraryRoundZero).Size = new Size(152, 17);
		((Control)rbSegaLibraryRoundZero).TabIndex = 23;
		rbSegaLibraryRoundZero.TabStop = true;
		((Control)rbSegaLibraryRoundZero).Text = "浮点:零回合";
		((ButtonBase)rbSegaLibraryRoundZero).UseVisualStyleBackColor = true;
		rbSegaLibraryRoundNearest.AutoCheck = false;
		((Control)rbSegaLibraryRoundNearest).AutoSize = true;
		((Control)rbSegaLibraryRoundNearest).Location = new Point(3, 26);
		((Control)rbSegaLibraryRoundNearest).Name = "rbSegaLibraryRoundNearest";
		((Control)rbSegaLibraryRoundNearest).Size = new Size(167, 17);
		((Control)rbSegaLibraryRoundNearest).TabIndex = 24;
		rbSegaLibraryRoundNearest.TabStop = true;
		((Control)rbSegaLibraryRoundNearest).Text = "浮点:四舍五入";
		((ButtonBase)rbSegaLibraryRoundNearest).UseVisualStyleBackColor = true;
		((Control)gbSegaAIPLibrary).AutoSize = true;
		((Control)gbSegaAIPLibrary).Controls.Add((Control)(object)flpSegaLibrary);
		((Control)gbSegaAIPLibrary).Location = new Point(6, 175);
		((Control)gbSegaAIPLibrary).Name = "gbSegaAIPLibrary";
		((Control)gbSegaAIPLibrary).Size = new Size(233, 65);
		((Control)gbSegaAIPLibrary).TabIndex = 0;
		gbSegaAIPLibrary.TabStop = false;
		((Control)gbSegaAIPLibrary).Text = "世嘉AIP库:";
		((Control)tbCompagnyName).BackColor = Color.White;
		((Control)tbCompagnyName).Location = new Point(158, 71);
		((Control)tbCompagnyName).Name = "tbCompagnyName";
		((TextBoxBase)tbCompagnyName).ReadOnly = true;
		((Control)tbCompagnyName).Size = new Size(171, 20);
		((Control)tbCompagnyName).TabIndex = 3;
		tbCompagnyName.TextAlign = (HorizontalAlignment)2;
		((Control)tbApplicationName).BackColor = Color.White;
		((Control)tbApplicationName).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tbApplicationName).Location = new Point(6, 16);
		((TextBoxBase)tbApplicationName).Multiline = true;
		((Control)tbApplicationName).Name = "tbApplicationName";
		((TextBoxBase)tbApplicationName).ReadOnly = true;
		((Control)tbApplicationName).Size = new Size(448, 36);
		((Control)tbApplicationName).TabIndex = 1;
		((Control)tbApplicationName).Text = "这是仅供办公室使用的样盘/请勿出售/请勿带出办公室";
		tbApplicationName.TextAlign = (HorizontalAlignment)2;
		((Control)flpMediaOptions).AutoSize = true;
		((Control)flpMediaOptions).Controls.Add((Control)(object)cbMediaOptionsVgaSupport);
		((Control)flpMediaOptions).Controls.Add((Control)(object)cbMediaOptionsUseWindowsCe);
		((Control)flpMediaOptions).Dock = (DockStyle)5;
		flpMediaOptions.FlowDirection = (FlowDirection)1;
		((Control)flpMediaOptions).Location = new Point(3, 16);
		((Control)flpMediaOptions).Name = "flpMediaOptions";
		((Control)flpMediaOptions).Size = new Size(200, 46);
		((Control)flpMediaOptions).TabIndex = 22;
		cbMediaOptionsVgaSupport.AutoCheck = false;
		((Control)cbMediaOptionsVgaSupport).AutoSize = true;
		((Control)cbMediaOptionsVgaSupport).Location = new Point(3, 3);
		((Control)cbMediaOptionsVgaSupport).Name = "cbMediaOptionsVgaSupport";
		((Control)cbMediaOptionsVgaSupport).Size = new Size(118, 17);
		((Control)cbMediaOptionsVgaSupport).TabIndex = 16;
		((Control)cbMediaOptionsVgaSupport).Text = "支持VGA盒";
		((ButtonBase)cbMediaOptionsVgaSupport).UseVisualStyleBackColor = true;
		cbMediaOptionsUseWindowsCe.AutoCheck = false;
		((Control)cbMediaOptionsUseWindowsCe).AutoSize = true;
		((Control)cbMediaOptionsUseWindowsCe).Location = new Point(3, 26);
		((Control)cbMediaOptionsUseWindowsCe).Name = "cbMediaOptionsUseWindowsCe";
		((Control)cbMediaOptionsUseWindowsCe).Size = new Size(106, 17);
		((Control)cbMediaOptionsUseWindowsCe).TabIndex = 17;
		((Control)cbMediaOptionsUseWindowsCe).Text = "使用WindowsCE";
		((ButtonBase)cbMediaOptionsUseWindowsCe).UseVisualStyleBackColor = true;
		((Control)gbMediaOptions).AutoSize = true;
		((Control)gbMediaOptions).Controls.Add((Control)(object)flpMediaOptions);
		((Control)gbMediaOptions).Location = new Point(248, 175);
		((Control)gbMediaOptions).Name = "gbMediaOptions";
		((Control)gbMediaOptions).Size = new Size(206, 65);
		((Control)gbMediaOptions).TabIndex = 0;
		gbMediaOptions.TabStop = false;
		((Control)gbMediaOptions).Text = "其他:";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).Controls.Add((Control)(object)gbMediaOptions);
		((Control)this).Controls.Add((Control)(object)gbSegaAIPLibrary);
		((Control)this).Controls.Add((Control)(object)tbApplicationName);
		((Control)this).Controls.Add((Control)(object)tbCompagnyName);
		((Control)this).Controls.Add((Control)(object)tbFirstFileName);
		((Control)this).Controls.Add((Control)(object)tbReleaseDate);
		((Control)this).Controls.Add((Control)(object)tbCrc);
		((Control)this).Controls.Add((Control)(object)tbMedia);
		((Control)this).Controls.Add((Control)(object)tbProductVersion);
		((Control)this).Controls.Add((Control)(object)tbProductId);
		((Control)this).Controls.Add((Control)(object)tbMakerId);
		((Control)this).Controls.Add((Control)(object)tbHardwareId);
		((Control)this).Controls.Add((Control)(object)lbApplicationTitle);
		((Control)this).Controls.Add((Control)(object)lbCompagnyName);
		((Control)this).Controls.Add((Control)(object)lbFirstReadFilename);
		((Control)this).Controls.Add((Control)(object)gbSupportedAreas);
		((Control)this).Controls.Add((Control)(object)lbProductId);
		((Control)this).Controls.Add((Control)(object)lbMedia);
		((Control)this).Controls.Add((Control)(object)lbReleaseDate);
		((Control)this).Controls.Add((Control)(object)lbCrc);
		((Control)this).Controls.Add((Control)(object)lbMakerId);
		((Control)this).Controls.Add((Control)(object)lbHardwareId);
		((Control)this).Name = "InitialProgramGeneralSettingsViewer";
		((Control)this).Size = new Size(460, 246);
		((Control)fplArea).ResumeLayout(false);
		((Control)fplArea).PerformLayout();
		((Control)gbSupportedAreas).ResumeLayout(false);
		((Control)gbSupportedAreas).PerformLayout();
		((Control)flpSegaLibrary).ResumeLayout(false);
		((Control)flpSegaLibrary).PerformLayout();
		((Control)gbSegaAIPLibrary).ResumeLayout(false);
		((Control)gbSegaAIPLibrary).PerformLayout();
		((Control)flpMediaOptions).ResumeLayout(false);
		((Control)flpMediaOptions).PerformLayout();
		((Control)gbMediaOptions).ResumeLayout(false);
		((Control)gbMediaOptions).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
