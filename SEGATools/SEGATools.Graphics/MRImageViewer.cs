using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SEGATools.Formater;
using SEGATools.Properties;

namespace SEGATools.Graphics;

public class MRImageViewer : UserControl
{
	private MRImageExporter mrImageExporter;

	private string basePath;

	private IContainer components;

	private PictureBox pictureBox;

	private GroupBox gbMRImageInfo;

	private Label lbColors;

	private Label lbImageSize;

	private Label lbNumberOfColorsValue;

	private Label lbImageSizeValue;

	private Label lbFileSizeValue;

	private Label lbFileSize;

	private Label lbCompressedSizeValue;

	private Label lbSize;

	private Label lbUncompressedSizeValue;

	private Label lbUncompressedSize;

	private Label lbCompressionRatioValue;

	private Label lbCompressionRatio;

	private Button btExportMRImage;

	private SaveFileDialog saveFileDialog;

	private Label lbNoMrImage;

	public MRImage MRImage { get; private set; }

	public string BasePath
	{
		get
		{
			return basePath;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				basePath = value;
				((FileDialog)saveFileDialog).InitialDirectory = basePath;
			}
		}
	}

	private bool DisplayNoImageMessage => true;

	public MRImageViewer()
	{
		InitializeComponent();
		((Control)pictureBox).Resize += pictureBox_Resize;
		mrImageExporter = new MRImageExporter();
		((FileDialog)saveFileDialog).Title = Resources.SfdMRImageTitle;
		((FileDialog)saveFileDialog).Filter = mrImageExporter.CreateSaveFileDialogFilter();
		((Control)lbNoMrImage).Text = Resources.MRImageNoImageMessage;
		CenterImageInDisplayArea((Control)(object)lbNoMrImage);
		UpdateViewAndDisplayNoImage();
	}

	public void LoadMRImage(MRImage mrImage, string imageName)
	{
		MRImage = mrImage;
		((FileDialog)saveFileDialog).FileName = imageName;
		SetImageProperties(MRImage);
		UpdateViewAndDisplayImages();
	}

	private void SetImageProperties(MRImage mrImage)
	{
		((Control)lbImageSizeValue).Text = $"{mrImage.ImageSize.Width}x{mrImage.ImageSize.Height}";
		((Control)lbNumberOfColorsValue).Text = $"{mrImage.ColorPalette.Length}";
		((Control)lbFileSizeValue).Text = $"{SizeFormater.ToHumanReadableSize(mrImage.FileSize)} ({mrImage.FileSize} bytes)";
		((Control)lbCompressedSizeValue).Text = $"{mrImage.CompressedSize} bytes";
		((Control)lbUncompressedSizeValue).Text = $"{mrImage.UncompressedSize} bytes";
		((Control)lbCompressionRatioValue).Text = $"{mrImage.CompressionRatio:0.0}:1";
		pictureBox.Image = (Image)(object)mrImage.ToBitmap();
	}

	private void CenterImageInDisplayArea(Control control)
	{
		int x = (((Control)this).Width - control.Size.Width) / 2;
		int y = (((Control)gbMRImageInfo).Location.Y - control.Size.Height) / 2;
		control.Location = new Point(x, y);
	}

	private void OpenFileDialogAndExportImage(Image image)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)((CommonDialog)saveFileDialog).ShowDialog((IWin32Window)(object)this) == 1)
		{
			MRImageExporter.MRImageFormat mRImageFormatFromFilterIndex = mrImageExporter.GetMRImageFormatFromFilterIndex(((FileDialog)saveFileDialog).FilterIndex);
			mrImageExporter.Save(MRImage, ((FileDialog)saveFileDialog).FileName, mRImageFormatFromFilterIndex);
			((FileDialog)saveFileDialog).InitialDirectory = Path.GetDirectoryName(((FileDialog)saveFileDialog).FileName);
			((FileDialog)saveFileDialog).FileName = Path.GetFileName(((FileDialog)saveFileDialog).FileName);
		}
	}

	private void UpdateViewAndDisplayNoImage()
	{
		((Control)lbNoMrImage).Visible = DisplayNoImageMessage;
		((Control)gbMRImageInfo).Visible = false;
		((Control)btExportMRImage).Visible = false;
		((Control)pictureBox).Visible = false;
	}

	private void UpdateViewAndDisplayImages()
	{
		((Control)lbNoMrImage).Visible = false;
		((Control)gbMRImageInfo).Visible = true;
		((Control)btExportMRImage).Visible = true;
		((Control)pictureBox).Visible = true;
	}

	private void pictureBox_Resize(object sender, EventArgs e)
	{
		CenterImageInDisplayArea((Control)(object)pictureBox);
	}

	private void btExportMRImage_Click(object sender, EventArgs e)
	{
		OpenFileDialogAndExportImage(pictureBox.Image);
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
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Expected O, but got Unknown
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Expected O, but got Unknown
		pictureBox = new PictureBox();
		gbMRImageInfo = new GroupBox();
		lbCompressionRatioValue = new Label();
		lbCompressionRatio = new Label();
		lbUncompressedSizeValue = new Label();
		lbUncompressedSize = new Label();
		lbCompressedSizeValue = new Label();
		lbSize = new Label();
		lbFileSizeValue = new Label();
		lbFileSize = new Label();
		lbNumberOfColorsValue = new Label();
		lbImageSizeValue = new Label();
		lbColors = new Label();
		lbImageSize = new Label();
		btExportMRImage = new Button();
		saveFileDialog = new SaveFileDialog();
		lbNoMrImage = new Label();
		((ISupportInitialize)pictureBox).BeginInit();
		((Control)gbMRImageInfo).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)pictureBox).Anchor = (AnchorStyles)3;
		pictureBox.BorderStyle = (BorderStyle)1;
		((Control)pictureBox).Location = new Point(6, 3);
		((Control)pictureBox).Name = "pictureBox";
		((Control)pictureBox).Size = new Size(448, 90);
		pictureBox.SizeMode = (PictureBoxSizeMode)2;
		pictureBox.TabIndex = 0;
		pictureBox.TabStop = false;
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbCompressionRatioValue);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbCompressionRatio);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbUncompressedSizeValue);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbUncompressedSize);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbCompressedSizeValue);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbSize);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbFileSizeValue);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbFileSize);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbNumberOfColorsValue);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbImageSizeValue);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbColors);
		((Control)gbMRImageInfo).Controls.Add((Control)(object)lbImageSize);
		((Control)gbMRImageInfo).Location = new Point(6, 99);
		((Control)gbMRImageInfo).Name = "gbMRImageInfo";
		((Control)gbMRImageInfo).Size = new Size(448, 75);
		((Control)gbMRImageInfo).TabIndex = 0;
		gbMRImageInfo.TabStop = false;
		((Control)gbMRImageInfo).Text = "Properties:";
		((Control)lbCompressionRatioValue).AutoSize = true;
		((Control)lbCompressionRatioValue).Location = new Point(345, 54);
		((Control)lbCompressionRatioValue).Name = "lbCompressionRatioValue";
		((Control)lbCompressionRatioValue).Size = new Size(89, 13);
		((Control)lbCompressionRatioValue).TabIndex = 0;
		((Control)lbCompressionRatioValue).Text = "compression ratio";
		((Control)lbCompressionRatio).AutoSize = true;
		((Control)lbCompressionRatio).Location = new Point(235, 54);
		((Control)lbCompressionRatio).Name = "lbCompressionRatio";
		((Control)lbCompressionRatio).Size = new Size(98, 13);
		((Control)lbCompressionRatio).TabIndex = 0;
		((Control)lbCompressionRatio).Text = "Compression Ratio:";
		((Control)lbUncompressedSizeValue).AutoSize = true;
		((Control)lbUncompressedSizeValue).Location = new Point(345, 37);
		((Control)lbUncompressedSizeValue).Name = "lbUncompressedSizeValue";
		((Control)lbUncompressedSizeValue).Size = new Size(97, 13);
		((Control)lbUncompressedSizeValue).TabIndex = 0;
		((Control)lbUncompressedSizeValue).Text = "uncompressed size";
		((Control)lbUncompressedSize).AutoSize = true;
		((Control)lbUncompressedSize).Location = new Point(234, 37);
		((Control)lbUncompressedSize).Name = "lbUncompressedSize";
		((Control)lbUncompressedSize).Size = new Size(104, 13);
		((Control)lbUncompressedSize).TabIndex = 0;
		((Control)lbUncompressedSize).Text = "Uncompressed Size:";
		((Control)lbCompressedSizeValue).AutoSize = true;
		((Control)lbCompressedSizeValue).Location = new Point(345, 20);
		((Control)lbCompressedSizeValue).Name = "lbCompressedSizeValue";
		((Control)lbCompressedSizeValue).Size = new Size(85, 13);
		((Control)lbCompressedSizeValue).TabIndex = 0;
		((Control)lbCompressedSizeValue).Text = "compressed size";
		((Control)lbSize).AutoSize = true;
		((Control)lbSize).Location = new Point(235, 20);
		((Control)lbSize).Name = "lbSize";
		((Control)lbSize).Size = new Size(91, 13);
		((Control)lbSize).TabIndex = 0;
		((Control)lbSize).Text = "Compressed Size:";
		((Control)lbFileSizeValue).AutoSize = true;
		((Control)lbFileSizeValue).Location = new Point(106, 54);
		((Control)lbFileSizeValue).Name = "lbFileSizeValue";
		((Control)lbFileSizeValue).Size = new Size(64, 13);
		((Control)lbFileSizeValue).TabIndex = 0;
		((Control)lbFileSizeValue).Text = "size in bytes";
		((Control)lbFileSize).AutoSize = true;
		((Control)lbFileSize).Location = new Point(7, 54);
		((Control)lbFileSize).Name = "lbFileSize";
		((Control)lbFileSize).Size = new Size(49, 13);
		((Control)lbFileSize).TabIndex = 0;
		((Control)lbFileSize).Text = "File Size:";
		((Control)lbNumberOfColorsValue).AutoSize = true;
		((Control)lbNumberOfColorsValue).Location = new Point(103, 37);
		((Control)lbNumberOfColorsValue).Name = "lbNumberOfColorsValue";
		((Control)lbNumberOfColorsValue).Size = new Size(13, 13);
		((Control)lbNumberOfColorsValue).TabIndex = 0;
		((Control)lbNumberOfColorsValue).Text = "0";
		((Control)lbImageSizeValue).AutoSize = true;
		((Control)lbImageSizeValue).Location = new Point(103, 20);
		((Control)lbImageSizeValue).Name = "lbImageSizeValue";
		((Control)lbImageSizeValue).Size = new Size(54, 13);
		((Control)lbImageSizeValue).TabIndex = 0;
		((Control)lbImageSizeValue).Text = "XXXxYYY";
		((Control)lbColors).AutoSize = true;
		((Control)lbColors).Location = new Point(7, 37);
		((Control)lbColors).Name = "lbColors";
		((Control)lbColors).Size = new Size(90, 13);
		((Control)lbColors).TabIndex = 0;
		((Control)lbColors).Text = "Number of colors:";
		((Control)lbImageSize).AutoSize = true;
		((Control)lbImageSize).Location = new Point(7, 20);
		((Control)lbImageSize).Name = "lbImageSize";
		((Control)lbImageSize).Size = new Size(62, 13);
		((Control)lbImageSize).TabIndex = 0;
		((Control)lbImageSize).Text = "Image Size:";
		((Control)btExportMRImage).CausesValidation = false;
		((ButtonBase)btExportMRImage).FlatStyle = (FlatStyle)1;
		((Control)btExportMRImage).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btExportMRImage).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btExportMRImage).Location = new Point(6, 180);
		((Control)btExportMRImage).Name = "btExportMRImage";
		((Control)btExportMRImage).Size = new Size(108, 22);
		((Control)btExportMRImage).TabIndex = 1;
		((Control)btExportMRImage).Text = "Export Image...";
		((ButtonBase)btExportMRImage).UseVisualStyleBackColor = false;
		((Control)btExportMRImage).Click += btExportMRImage_Click;
		((Control)lbNoMrImage).AutoSize = true;
		((Control)lbNoMrImage).Font = new Font("Microsoft Sans Serif", 15.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)lbNoMrImage).Location = new Point(117, 35);
		((Control)lbNoMrImage).Name = "lbNoMrImage";
		((Control)lbNoMrImage).Size = new Size(226, 25);
		((Control)lbNoMrImage).TabIndex = 2;
		((Control)lbNoMrImage).Text = "No MR Image found!";
		lbNoMrImage.TextAlign = (ContentAlignment)32;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).Controls.Add((Control)(object)lbNoMrImage);
		((Control)this).Controls.Add((Control)(object)btExportMRImage);
		((Control)this).Controls.Add((Control)(object)gbMRImageInfo);
		((Control)this).Controls.Add((Control)(object)pictureBox);
		((Control)this).Name = "MRImageViewer";
		((Control)this).Size = new Size(460, 209);
		((ISupportInitialize)pictureBox).EndInit();
		((Control)gbMRImageInfo).ResumeLayout(false);
		((Control)gbMRImageInfo).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
