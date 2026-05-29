using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SEGATools.Audio;

public class AudioConversionSettingsViewer : UserControl
{
	internal sealed class SamplingRateItem
	{
		public static string DisplayMember => "Name";

		public static string ValueMember => "Value";

		public int Value { get; set; }

		public string Name { get; set; }

		public SamplingRateItem(int SamplingRate)
		{
			Name = SamplingRate + "Hz";
			Value = SamplingRate;
		}
	}

	private List<SamplingRateItem> samplingRates = new List<SamplingRateItem>();

	private IContainer components;

	private FlowLayoutPanel flowLayoutPanel;

	private Label lbSamplingRate;

	private ComboBox cbSamplingRate;

	private CheckBox cbRemovePause;

	[RefreshProperties(RefreshProperties.Repaint)]
	[NotifyParentProperty(true)]
	[Category("Appearance")]
	[Description("指定删除暂停复选框是否可见.")]
	[DefaultValue(typeof(bool), "true")]
	public bool ShowRemovePause
	{
		get
		{
			return ((Control)cbRemovePause).Visible;
		}
		set
		{
			((Control)cbRemovePause).Visible = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool RemovePause => cbRemovePause.Checked;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public int SamplingRate => int.Parse(cbSamplingRate.SelectedItem.ToString());

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public AudioConversionSettings AudioConversionSettings
	{
		get
		{
			return AudioConversionSettings.newStereoPCMSettings((int)((ListControl)cbSamplingRate).SelectedValue, cbRemovePause.Checked);
		}
		set
		{
			cbSamplingRate.SelectedItem = samplingRates.Find((SamplingRateItem samplingRate) => samplingRate.Value == value.SamplingRate);
			cbRemovePause.Checked = value.RemovePause;
		}
	}

	public AudioConversionSettingsViewer()
	{
		InitializeComponent();
		samplingRates.Add(new SamplingRateItem(16000));
		samplingRates.Add(new SamplingRateItem(44100));
		samplingRates.Add(new SamplingRateItem(48000));
		cbSamplingRate.DataSource = samplingRates;
		((ListControl)cbSamplingRate).DisplayMember = SamplingRateItem.DisplayMember;
		((ListControl)cbSamplingRate).ValueMember = SamplingRateItem.ValueMember;
		cbSamplingRate.SelectedItem = samplingRates.Find((SamplingRateItem samplingRate) => samplingRate.Value == 44100);
		((Control)cbSamplingRate).Enabled = false;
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
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		flowLayoutPanel = new FlowLayoutPanel();
		lbSamplingRate = new Label();
		cbSamplingRate = new ComboBox();
		cbRemovePause = new CheckBox();
		((Control)flowLayoutPanel).SuspendLayout();
		((Control)this).SuspendLayout();
		((ScrollableControl)flowLayoutPanel).AutoScroll = true;
		((Control)flowLayoutPanel).AutoSize = true;
		((Control)flowLayoutPanel).BackColor = Color.Transparent;
		((Control)flowLayoutPanel).Controls.Add((Control)(object)lbSamplingRate);
		((Control)flowLayoutPanel).Controls.Add((Control)(object)cbSamplingRate);
		((Control)flowLayoutPanel).Controls.Add((Control)(object)cbRemovePause);
		((Control)flowLayoutPanel).Dock = (DockStyle)5;
		((Control)flowLayoutPanel).Location = new Point(0, 0);
		((Control)flowLayoutPanel).Name = "flowLayoutPanel";
		((Control)flowLayoutPanel).Size = new Size(325, 28);
		((Control)flowLayoutPanel).TabIndex = 0;
		((Control)lbSamplingRate).AutoSize = true;
		((Control)lbSamplingRate).Location = new Point(3, 3);
		((Control)lbSamplingRate).Margin = new Padding(3);
		((Control)lbSamplingRate).Name = "lbSamplingRate";
		((Control)lbSamplingRate).Size = new Size(79, 13);
		((Control)lbSamplingRate).TabIndex = 9;
		((Control)lbSamplingRate).Text = "采样率:";
		lbSamplingRate.TextAlign = (ContentAlignment)256;
		((ListControl)cbSamplingRate).FormattingEnabled = true;
		cbSamplingRate.Items.AddRange(new object[2] { "44100", "48000" });
		((Control)cbSamplingRate).Location = new Point(85, 0);
		((Control)cbSamplingRate).Margin = new Padding(0);
		((Control)cbSamplingRate).Name = "cbSamplingRate";
		((Control)cbSamplingRate).Size = new Size(75, 21);
		((Control)cbSamplingRate).TabIndex = 10;
		((Control)cbRemovePause).AutoSize = true;
		cbRemovePause.CheckAlign = (ContentAlignment)64;
		((Control)cbRemovePause).Enabled = false;
		((Control)cbRemovePause).Location = new Point(163, 3);
		((Control)cbRemovePause).Name = "cbRemovePause";
		((Control)cbRemovePause).Size = new Size(150, 17);
		((Control)cbRemovePause).TabIndex = 11;
		((Control)cbRemovePause).Text = "移除2秒暂停";
		((ButtonBase)cbRemovePause).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = Color.Transparent;
		((Control)this).Controls.Add((Control)(object)flowLayoutPanel);
		((Control)this).Name = "AudioConversionSettingsViewer";
		((Control)this).Size = new Size(325, 28);
		((Control)flowLayoutPanel).ResumeLayout(false);
		((Control)flowLayoutPanel).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
