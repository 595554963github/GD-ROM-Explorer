using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SEGATools.Graphics;
using SEGATools.Properties;

namespace SEGATools.Security;

public class InitialProgramImagesViewer : UserControl
{
	internal sealed class MRImageItem
	{
		public static string DisplayMember => "Name";

		public static string ValueMember => "Image";

		public string Name { get; set; }

		public MRImage Image { get; set; }

		public MRImageItem(string name, MRImage image)
		{
			Name = name;
			Image = image;
		}
	}

	private List<MRImageItem> mrImageItems = new List<MRImageItem>();

	private IContainer components;

	private ComboBox cbMRImages;

	private Label lbMRImage;

	private MRImageViewer mrImageViewer;

	public InitialProgramImagesViewer()
	{
		InitializeComponent();
		cbMRImages.SelectionChangeCommitted += cbMRImages_SelectionChangeCommitted;
	}

	public void LoadInitialProgram(InitialProgramExtended ip, string basePath)
	{
		mrImageViewer.BasePath = basePath;
		((Control)cbMRImages).Enabled = false;
		mrImageItems.Clear();
		addMRImage(ip.SegaLicenseImage, Resources.MRIpImageSegaLicense);
		addMRImage(ip.CustomBrandingImage, Resources.MRIpImageSegaCustomBranding);
		addMRImage(ip.SegaTradeMarkImage, Resources.MRIpImageSegaTM);
		cbMRImages.DataSource = mrImageItems;
		((ListControl)cbMRImages).DisplayMember = MRImageItem.DisplayMember;
		((ListControl)cbMRImages).ValueMember = MRImageItem.ValueMember;
		if (mrImageItems.Count > 0)
		{
			((Control)cbMRImages).Enabled = true;
			((ListControl)cbMRImages).SelectedIndex = 0;
			mrImageViewer.LoadMRImage(mrImageItems[0].Image, mrImageItems[0].Name);
		}
	}

	private void addMRImage(MRImage mrImage, string displayName)
	{
		if (mrImage != null)
		{
			mrImageItems.Add(new MRImageItem(displayName, mrImage));
		}
	}

	private void cbMRImages_SelectionChangeCommitted(object sender, EventArgs e)
	{
		if (cbMRImages.SelectedItem != null)
		{
			MRImageItem mRImageItem = (MRImageItem)cbMRImages.SelectedItem;
			mrImageViewer.LoadMRImage(mRImageItem.Image, mRImageItem.Name);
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		cbMRImages = new ComboBox();
		lbMRImage = new Label();
		mrImageViewer = new MRImageViewer();
		((Control)this).SuspendLayout();
		cbMRImages.DropDownStyle = (ComboBoxStyle)2;
		cbMRImages.FlatStyle = (FlatStyle)1;
		((ListControl)cbMRImages).FormattingEnabled = true;
		((Control)cbMRImages).Location = new Point(76, 9);
		((Control)cbMRImages).Name = "cbMRImages";
		((Control)cbMRImages).Size = new Size(380, 21);
		((Control)cbMRImages).TabIndex = 0;
		((Control)lbMRImage).AutoSize = true;
		((Control)lbMRImage).Location = new Point(11, 12);
		((Control)lbMRImage).Name = "lbMRImage";
		((Control)lbMRImage).Size = new Size(59, 13);
		((Control)lbMRImage).TabIndex = 0;
		((Control)lbMRImage).Text = "MR图像:";
		((Control)mrImageViewer).Anchor = (AnchorStyles)15;
		((Control)mrImageViewer).Location = new Point(2, 35);
		((Control)mrImageViewer).Name = "mrImageViewer";
		((Control)mrImageViewer).Size = new Size(460, 205);
		((Control)mrImageViewer).TabIndex = 0;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).Controls.Add((Control)(object)cbMRImages);
		((Control)this).Controls.Add((Control)(object)lbMRImage);
		((Control)this).Controls.Add((Control)(object)mrImageViewer);
		((Control)this).Name = "MRInitialProgramImagesViewer";
		((Control)this).Size = new Size(463, 240);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
