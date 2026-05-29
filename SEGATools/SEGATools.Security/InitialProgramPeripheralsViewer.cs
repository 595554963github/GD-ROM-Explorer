using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SEGATools.Security;

public class InitialProgramPeripheralsViewer : UserControl
{
	private IContainer components;

	private GroupBox gbSupportedPeripherals;

	private FlowLayoutPanel fplSupportedPeripherals;

	private CheckBox cbMouse;

	private CheckBox cbKeyboard;

	private CheckBox cbGunController;

	private GroupBox gbSupportedExpandedPeripherals;

	private FlowLayoutPanel flpSupportedExpandedPeripherals;

	private CheckBox cbMemoryCard;

	private CheckBox cbVibrator;

	private CheckBox cbSoundInputPeripheral;

	private CheckBox cbOtherDevices;

	private GroupBox gbMinimalSet;

	private FlowLayoutPanel flpMinimalSet;

	private CheckBox cbStartABDirButtons;

	private CheckBox cbCButton;

	private CheckBox cbDButton;

	private CheckBox cbXButton;

	private CheckBox cbYButton;

	private CheckBox cbZButton;

	private CheckBox cbAnalogLTrigger;

	private CheckBox cbAnalogRTrigger;

	private CheckBox cbStandardAnalogX;

	private CheckBox cbStandardAnalogY;

	private CheckBox cbExpandedDirectionButtons;

	private CheckBox cbExpandedAnalogX;

	private CheckBox cbExpandedAnalogY;

	public InitialProgramPeripheralsViewer()
	{
		InitializeComponent();
	}

	public void LoadInitialProgram(InitialProgramExtended ip)
	{
		if (ip != null)
		{
			SetSupportedPeripherals(ip);
			SetSupportedExpandedPeripherals(ip);
			SetSupportedButtons(ip);
		}
	}

	private void SetSupportedPeripherals(InitialProgram ip)
	{
		cbGunController.Checked = ip.SupportGun;
		cbKeyboard.Checked = ip.SupportKeyboard;
		cbMouse.Checked = ip.SupportMouse;
	}

	private void SetSupportedExpandedPeripherals(InitialProgram ip)
	{
		cbMemoryCard.Checked = ip.SupportMemoryCard;
		cbVibrator.Checked = ip.SupportVibrator;
		cbSoundInputPeripheral.Checked = ip.SupportSoundInputPeripheral;
		cbOtherDevices.Checked = ip.SupportOtherDevices;
	}

	private void SetSupportedButtons(InitialProgram ip)
	{
		cbStartABDirButtons.Checked = ip.SupportStartABDirections;
		cbCButton.Checked = ip.SupportCButton;
		cbDButton.Checked = ip.SupportDButton;
		cbXButton.Checked = ip.SupportXButton;
		cbYButton.Checked = ip.SupportYButton;
		cbZButton.Checked = ip.SupportZButton;
		cbExpandedDirectionButtons.Checked = ip.SupportExpandedDirectionButtons;
		cbAnalogLTrigger.Checked = ip.SupportAnalogLTrigger;
		cbAnalogRTrigger.Checked = ip.SupportAnalogRTrigger;
		cbStandardAnalogX.Checked = ip.SupportAnalogHorizontalController;
		cbStandardAnalogY.Checked = ip.SupportAnalogVerticalController;
		cbExpandedAnalogX.Checked = ip.SupportExpandedAnalogHorizontal;
		cbExpandedAnalogY.Checked = ip.SupportExpandedAnalogVertical;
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
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		gbSupportedPeripherals = new GroupBox();
		fplSupportedPeripherals = new FlowLayoutPanel();
		cbMouse = new CheckBox();
		cbKeyboard = new CheckBox();
		cbGunController = new CheckBox();
		gbSupportedExpandedPeripherals = new GroupBox();
		flpSupportedExpandedPeripherals = new FlowLayoutPanel();
		cbMemoryCard = new CheckBox();
		cbVibrator = new CheckBox();
		cbSoundInputPeripheral = new CheckBox();
		cbOtherDevices = new CheckBox();
		gbMinimalSet = new GroupBox();
		flpMinimalSet = new FlowLayoutPanel();
		cbStartABDirButtons = new CheckBox();
		cbCButton = new CheckBox();
		cbDButton = new CheckBox();
		cbXButton = new CheckBox();
		cbYButton = new CheckBox();
		cbZButton = new CheckBox();
		cbAnalogLTrigger = new CheckBox();
		cbAnalogRTrigger = new CheckBox();
		cbStandardAnalogX = new CheckBox();
		cbStandardAnalogY = new CheckBox();
		cbExpandedDirectionButtons = new CheckBox();
		cbExpandedAnalogX = new CheckBox();
		cbExpandedAnalogY = new CheckBox();
		((Control)gbSupportedPeripherals).SuspendLayout();
		((Control)fplSupportedPeripherals).SuspendLayout();
		((Control)gbSupportedExpandedPeripherals).SuspendLayout();
		((Control)flpSupportedExpandedPeripherals).SuspendLayout();
		((Control)gbMinimalSet).SuspendLayout();
		((Control)flpMinimalSet).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)gbSupportedPeripherals).Controls.Add((Control)(object)fplSupportedPeripherals);
		((Control)gbSupportedPeripherals).Location = new Point(6, 148);
		((Control)gbSupportedPeripherals).Name = "gbSupportedPeripherals";
		((Control)gbSupportedPeripherals).Size = new Size(147, 91);
		((Control)gbSupportedPeripherals).TabIndex = 0;
		gbSupportedPeripherals.TabStop = false;
		((Control)gbSupportedPeripherals).Text = "支持的外设:";
		((Control)fplSupportedPeripherals).AutoSize = true;
		((Control)fplSupportedPeripherals).Controls.Add((Control)(object)cbMouse);
		((Control)fplSupportedPeripherals).Controls.Add((Control)(object)cbKeyboard);
		((Control)fplSupportedPeripherals).Controls.Add((Control)(object)cbGunController);
		((Control)fplSupportedPeripherals).Dock = (DockStyle)5;
		fplSupportedPeripherals.FlowDirection = (FlowDirection)1;
		((Control)fplSupportedPeripherals).Location = new Point(3, 16);
		((Control)fplSupportedPeripherals).Name = "fplSupportedPeripherals";
		((Control)fplSupportedPeripherals).Size = new Size(141, 72);
		((Control)fplSupportedPeripherals).TabIndex = 0;
		cbMouse.AutoCheck = false;
		((Control)cbMouse).AutoSize = true;
		((Control)cbMouse).Location = new Point(3, 3);
		((Control)cbMouse).Name = "cbMouse";
		((Control)cbMouse).Size = new Size(58, 17);
		((Control)cbMouse).TabIndex = 14;
		((Control)cbMouse).Text = "鼠标";
		((ButtonBase)cbMouse).UseVisualStyleBackColor = true;
		cbKeyboard.AutoCheck = false;
		((Control)cbKeyboard).AutoSize = true;
		((Control)cbKeyboard).Location = new Point(3, 26);
		((Control)cbKeyboard).Name = "cbKeyboard";
		((Control)cbKeyboard).Size = new Size(71, 17);
		((Control)cbKeyboard).TabIndex = 15;
		((Control)cbKeyboard).Text = "键盘";
		((ButtonBase)cbKeyboard).UseVisualStyleBackColor = true;
		cbGunController.AutoCheck = false;
		((Control)cbGunController).AutoSize = true;
		((Control)cbGunController).Location = new Point(3, 49);
		((Control)cbGunController).Name = "cbGunController";
		((Control)cbGunController).Size = new Size(93, 17);
		((Control)cbGunController).TabIndex = 16;
		((Control)cbGunController).Text = "枪控制器";
		((ButtonBase)cbGunController).UseVisualStyleBackColor = true;
		((Control)gbSupportedExpandedPeripherals).Controls.Add((Control)(object)flpSupportedExpandedPeripherals);
		((Control)gbSupportedExpandedPeripherals).Location = new Point(163, 148);
		((Control)gbSupportedExpandedPeripherals).Name = "gbSupportedExpandedPeripherals";
		((Control)gbSupportedExpandedPeripherals).Size = new Size(292, 91);
		((Control)gbSupportedExpandedPeripherals).TabIndex = 0;
		gbSupportedExpandedPeripherals.TabStop = false;
		((Control)gbSupportedExpandedPeripherals).Text = "支持的扩展外设:";
		((Control)flpSupportedExpandedPeripherals).Controls.Add((Control)(object)cbMemoryCard);
		((Control)flpSupportedExpandedPeripherals).Controls.Add((Control)(object)cbVibrator);
		((Control)flpSupportedExpandedPeripherals).Controls.Add((Control)(object)cbSoundInputPeripheral);
		((Control)flpSupportedExpandedPeripherals).Controls.Add((Control)(object)cbOtherDevices);
		((Control)flpSupportedExpandedPeripherals).Dock = (DockStyle)5;
		flpSupportedExpandedPeripherals.FlowDirection = (FlowDirection)1;
		((Control)flpSupportedExpandedPeripherals).Location = new Point(3, 16);
		((Control)flpSupportedExpandedPeripherals).Name = "flpSupportedExpandedPeripherals";
		((Control)flpSupportedExpandedPeripherals).Size = new Size(286, 72);
		((Control)flpSupportedExpandedPeripherals).TabIndex = 0;
		cbMemoryCard.AutoCheck = false;
		((Control)cbMemoryCard).AutoSize = true;
		((Control)cbMemoryCard).Location = new Point(3, 3);
		((Control)cbMemoryCard).Name = "cbMemoryCard";
		((Control)cbMemoryCard).Size = new Size(88, 17);
		((Control)cbMemoryCard).TabIndex = 17;
		((Control)cbMemoryCard).Text = "记忆卡";
		((ButtonBase)cbMemoryCard).UseVisualStyleBackColor = true;
		cbVibrator.AutoCheck = false;
		((Control)cbVibrator).AutoSize = true;
		((Control)cbVibrator).Location = new Point(3, 26);
		((Control)cbVibrator).Name = "cbVibrator";
		((Control)cbVibrator).Size = new Size(62, 17);
		((Control)cbVibrator).TabIndex = 18;
		((Control)cbVibrator).Text = "振动器";
		((ButtonBase)cbVibrator).UseVisualStyleBackColor = true;
		cbSoundInputPeripheral.AutoCheck = false;
		((Control)cbSoundInputPeripheral).AutoSize = true;
		((Control)cbSoundInputPeripheral).Location = new Point(3, 49);
		((Control)cbSoundInputPeripheral).Name = "cbSoundInputPeripheral";
		((Control)cbSoundInputPeripheral).Size = new Size(134, 17);
		((Control)cbSoundInputPeripheral).TabIndex = 19;
		((Control)cbSoundInputPeripheral).Text = "声音输入外设";
		((ButtonBase)cbSoundInputPeripheral).UseVisualStyleBackColor = true;
		cbOtherDevices.AutoCheck = false;
		((Control)cbOtherDevices).AutoSize = true;
		((Control)cbOtherDevices).Location = new Point(143, 3);
		((Control)cbOtherDevices).Name = "cbOtherDevices";
		((Control)cbOtherDevices).Size = new Size(94, 17);
		((Control)cbOtherDevices).TabIndex = 20;
		((Control)cbOtherDevices).Text = "其他设备";
		((ButtonBase)cbOtherDevices).UseVisualStyleBackColor = true;
		((Control)gbMinimalSet).AutoSize = true;
		((Control)gbMinimalSet).BackColor = Color.Transparent;
		((Control)gbMinimalSet).Controls.Add((Control)(object)flpMinimalSet);
		((Control)gbMinimalSet).Location = new Point(6, 3);
		((Control)gbMinimalSet).Name = "gbMinimalSet";
		((Control)gbMinimalSet).Size = new Size(449, 139);
		((Control)gbMinimalSet).TabIndex = 0;
		gbMinimalSet.TabStop = false;
		((Control)gbMinimalSet).Text = "应用程序所需的最小按钮集:";
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbStartABDirButtons);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbCButton);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbDButton);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbXButton);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbYButton);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbZButton);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbAnalogLTrigger);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbAnalogRTrigger);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbStandardAnalogX);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbStandardAnalogY);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbExpandedDirectionButtons);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbExpandedAnalogX);
		((Control)flpMinimalSet).Controls.Add((Control)(object)cbExpandedAnalogY);
		((Control)flpMinimalSet).Dock = (DockStyle)5;
		flpMinimalSet.FlowDirection = (FlowDirection)1;
		((Control)flpMinimalSet).Location = new Point(3, 16);
		((Control)flpMinimalSet).Name = "flpMinimalSet";
		((Control)flpMinimalSet).Size = new Size(443, 120);
		((Control)flpMinimalSet).TabIndex = 0;
		cbStartABDirButtons.AutoCheck = false;
		((Control)cbStartABDirButtons).AutoSize = true;
		((Control)cbStartABDirButtons).Location = new Point(3, 3);
		((Control)cbStartABDirButtons).Name = "cbStartABDirButtons";
		((Control)cbStartABDirButtons).Size = new Size(161, 17);
		((Control)cbStartABDirButtons).TabIndex = 1;
		((Control)cbStartABDirButtons).Text = "开始,A,B,方向按钮";
		((ButtonBase)cbStartABDirButtons).UseVisualStyleBackColor = true;
		cbCButton.AutoCheck = false;
		((Control)cbCButton).AutoSize = true;
		((Control)cbCButton).Location = new Point(3, 26);
		((Control)cbCButton).Name = "cbCButton";
		((Control)cbCButton).Size = new Size(67, 17);
		((Control)cbCButton).TabIndex = 2;
		((Control)cbCButton).Text = "C按钮";
		((ButtonBase)cbCButton).UseVisualStyleBackColor = true;
		cbDButton.AutoCheck = false;
		((Control)cbDButton).AutoSize = true;
		((Control)cbDButton).Location = new Point(3, 49);
		((Control)cbDButton).Name = "cbDButton";
		((Control)cbDButton).Size = new Size(68, 17);
		((Control)cbDButton).TabIndex = 3;
		((Control)cbDButton).Text = "D按钮";
		((ButtonBase)cbDButton).UseVisualStyleBackColor = true;
		cbXButton.AutoCheck = false;
		((Control)cbXButton).AutoSize = true;
		((Control)cbXButton).Location = new Point(3, 72);
		((Control)cbXButton).Name = "cbXButton";
		((Control)cbXButton).Size = new Size(67, 17);
		((Control)cbXButton).TabIndex = 4;
		((Control)cbXButton).Text = "X按钮";
		((ButtonBase)cbXButton).UseVisualStyleBackColor = true;
		cbYButton.AutoCheck = false;
		((Control)cbYButton).AutoSize = true;
		((Control)cbYButton).Location = new Point(3, 95);
		((Control)cbYButton).Name = "cbYButton";
		((Control)cbYButton).Size = new Size(67, 17);
		((Control)cbYButton).TabIndex = 5;
		((Control)cbYButton).Text = "Y按钮";
		((ButtonBase)cbYButton).UseVisualStyleBackColor = true;
		cbZButton.AutoCheck = false;
		((Control)cbZButton).AutoSize = true;
		((Control)cbZButton).Location = new Point(170, 3);
		((Control)cbZButton).Name = "cbZButton";
		((Control)cbZButton).Size = new Size(67, 17);
		((Control)cbZButton).TabIndex = 6;
		((Control)cbZButton).Text = "Z按钮";
		((ButtonBase)cbZButton).UseVisualStyleBackColor = true;
		cbAnalogLTrigger.AutoCheck = false;
		((Control)cbAnalogLTrigger).AutoSize = true;
		((Control)cbAnalogLTrigger).Location = new Point(170, 26);
		((Control)cbAnalogLTrigger).Name = "cbAnalogLTrigger";
		((Control)cbAnalogLTrigger).Size = new Size(104, 17);
		((Control)cbAnalogLTrigger).TabIndex = 7;
		((Control)cbAnalogLTrigger).Text = "模拟L触发器";
		((ButtonBase)cbAnalogLTrigger).UseVisualStyleBackColor = true;
		cbAnalogRTrigger.AutoCheck = false;
		((Control)cbAnalogRTrigger).AutoSize = true;
		((Control)cbAnalogRTrigger).Location = new Point(170, 49);
		((Control)cbAnalogRTrigger).Name = "cbAnalogRTrigger";
		((Control)cbAnalogRTrigger).Size = new Size(106, 17);
		((Control)cbAnalogRTrigger).TabIndex = 8;
		((Control)cbAnalogRTrigger).Text = "模拟R触发器";
		((ButtonBase)cbAnalogRTrigger).UseVisualStyleBackColor = true;
		cbStandardAnalogX.AutoCheck = false;
		((Control)cbStandardAnalogX).AutoSize = true;
		((Control)cbStandardAnalogX).Location = new Point(170, 72);
		((Control)cbStandardAnalogX).Name = "cbStandardAnalogX";
		((Control)cbStandardAnalogX).Size = new Size(115, 17);
		((Control)cbStandardAnalogX).TabIndex = 9;
		((Control)cbStandardAnalogX).Text = "标准模拟X";
		((ButtonBase)cbStandardAnalogX).UseVisualStyleBackColor = true;
		cbStandardAnalogY.AutoCheck = false;
		((Control)cbStandardAnalogY).AutoSize = true;
		((Control)cbStandardAnalogY).Location = new Point(170, 95);
		((Control)cbStandardAnalogY).Name = "cbStandardAnalogY";
		((Control)cbStandardAnalogY).Size = new Size(115, 17);
		((Control)cbStandardAnalogY).TabIndex = 10;
		((Control)cbStandardAnalogY).Text = "标准模拟X";
		((ButtonBase)cbStandardAnalogY).UseVisualStyleBackColor = true;
		cbExpandedDirectionButtons.AutoCheck = false;
		((Control)cbExpandedDirectionButtons).AutoSize = true;
		((Control)cbExpandedDirectionButtons).Location = new Point(291, 3);
		((Control)cbExpandedDirectionButtons).Name = "cbExpandedDirectionButtons";
		((Control)cbExpandedDirectionButtons).Size = new Size(158, 17);
		((Control)cbExpandedDirectionButtons).TabIndex = 11;
		((Control)cbExpandedDirectionButtons).Text = "扩展方向按钮";
		((ButtonBase)cbExpandedDirectionButtons).UseVisualStyleBackColor = true;
		cbExpandedAnalogX.AutoCheck = false;
		((Control)cbExpandedAnalogX).AutoSize = true;
		((Control)cbExpandedAnalogX).Location = new Point(291, 26);
		((Control)cbExpandedAnalogX).Name = "cbExpandedAnalogX";
		((Control)cbExpandedAnalogX).Size = new Size(120, 17);
		((Control)cbExpandedAnalogX).TabIndex = 12;
		((Control)cbExpandedAnalogX).Text = "扩展模拟X";
		((ButtonBase)cbExpandedAnalogX).UseVisualStyleBackColor = true;
		cbExpandedAnalogY.AutoCheck = false;
		((Control)cbExpandedAnalogY).AutoSize = true;
		((Control)cbExpandedAnalogY).Location = new Point(291, 49);
		((Control)cbExpandedAnalogY).Name = "cbExpandedAnalogY";
		((Control)cbExpandedAnalogY).Size = new Size(120, 17);
		((Control)cbExpandedAnalogY).TabIndex = 13;
		((Control)cbExpandedAnalogY).Text = "扩展模拟Y";
		((ButtonBase)cbExpandedAnalogY).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).AutoSize = true;
		((Control)this).BackColor = Color.Transparent;
		((Control)this).Controls.Add((Control)(object)gbSupportedPeripherals);
		((Control)this).Controls.Add((Control)(object)gbSupportedExpandedPeripherals);
		((Control)this).Controls.Add((Control)(object)gbMinimalSet);
		((Control)this).Name = "InitialProgramPeripheralsViewer";
		((Control)this).Size = new Size(460, 246);
		((Control)gbSupportedPeripherals).ResumeLayout(false);
		((Control)gbSupportedPeripherals).PerformLayout();
		((Control)fplSupportedPeripherals).ResumeLayout(false);
		((Control)fplSupportedPeripherals).PerformLayout();
		((Control)gbSupportedExpandedPeripherals).ResumeLayout(false);
		((Control)flpSupportedExpandedPeripherals).ResumeLayout(false);
		((Control)flpSupportedExpandedPeripherals).PerformLayout();
		((Control)gbMinimalSet).ResumeLayout(false);
		((Control)flpMinimalSet).ResumeLayout(false);
		((Control)flpMinimalSet).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
