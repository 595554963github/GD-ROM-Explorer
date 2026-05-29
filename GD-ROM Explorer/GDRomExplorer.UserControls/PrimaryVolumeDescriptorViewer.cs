using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GDRomExplorer.Resources;
using ImageReader.ISO9660.VolumeDescriptors;

namespace GDRomExplorer.UserControls;

public class PrimaryVolumeDescriptorViewer : UserControl
{
	private IContainer components;

	private TextBox tbVolumeSpaceSize;

	private Label lbVolumeSpaceSize;

	private TextBox tbVolumeNumber;

	private Label lbVolumeNumber;

	private TextBox tbVolumeSetId;

	private Label lbVolumeSetId;

	private TextBox tbVolumeCreationDate;

	private Label lbVloumeCreationDate;

	private TextBox tbVolumeModificationDate;

	private Label lbVolumeModificationDate;

	private TextBox tbVolumeExpirationDate;

	private Label lbVolumeExpirationDate;

	private TextBox tbVolumeEffectiveDate;

	private Label lbVolumeEffectiveDate;

	private TextBox tbSystemId;

	private TextBox tbVolumeId;

	private TextBox tbPublisherId;

	private TextBox tbPreparerId;

	private TextBox tbApplicationId;

	private TextBox tbCopyrightFileId;

	private TextBox tbAbstractFileId;

	private TextBox tbBibliographicFileId;

	private Label lbSystemId;

	private Label lbVolumeId;

	private Label nbPublisherId;

	private Label lbPreparerId;

	private Label lbApplicationId;

	private Label lbCopyrightFileId;

	private Label lbAbstractFileId;

	private Label lbBibliographicFileId;

	private TextBox tbLogicalBlockSize;

	private Label lbLogicalBlockSize;

	public PrimaryVolumeDescriptorViewer()
	{
		InitializeComponent();
	}

	public void LoadPrimaryVolumeDescriptor(PrimaryVolumeDescriptor PrimaryVolumeDescriptor)
	{
		if (PrimaryVolumeDescriptor != null)
		{
			((Control)tbSystemId).Text = PrimaryVolumeDescriptor.SystemIdentifier;
			((Control)tbVolumeId).Text = PrimaryVolumeDescriptor.Identifier;
			((Control)tbApplicationId).Text = PrimaryVolumeDescriptor.ApplicationIdentifier;
			((Control)tbPublisherId).Text = PrimaryVolumeDescriptor.PublisherIdentifier;
			((Control)tbPreparerId).Text = PrimaryVolumeDescriptor.PreparerIdentifier;
			((Control)tbVolumeSetId).Text = PrimaryVolumeDescriptor.SetIdentifier;
			((Control)tbVolumeSpaceSize).Text = $"{PrimaryVolumeDescriptor.SpaceSize} blocks";
			((Control)tbVolumeNumber).Text = $"{PrimaryVolumeDescriptor.SequenceNumber}/{PrimaryVolumeDescriptor.SetSize}";
			((Control)tbLogicalBlockSize).Text = $"{PrimaryVolumeDescriptor.LogicalBlockSize} bytes";
			UpdateDateTimeTextBox(tbVolumeCreationDate, PrimaryVolumeDescriptor.CreationDateTime);
			UpdateDateTimeTextBox(tbVolumeModificationDate, PrimaryVolumeDescriptor.ModificationDateTime);
			UpdateDateTimeTextBox(tbVolumeEffectiveDate, PrimaryVolumeDescriptor.EffectiveDateTime);
			UpdateDateTimeTextBox(tbVolumeExpirationDate, PrimaryVolumeDescriptor.ExpirationDateTime);
			((Control)tbAbstractFileId).Text = PrimaryVolumeDescriptor.AbstractFileIdentifier;
			((Control)tbCopyrightFileId).Text = PrimaryVolumeDescriptor.CopyrightFileIdentifier;
			((Control)tbBibliographicFileId).Text = PrimaryVolumeDescriptor.BibliographicFileIdentifier;
		}
	}

	private void UpdateDateTimeTextBox(TextBox dateTimeTextBox, DateTime? dateTime)
	{
		if (dateTime.HasValue)
		{
			((Control)dateTimeTextBox).Text = dateTime.Value.ToString();
		}
		else
		{
			((Control)dateTimeTextBox).Text = Strings.InvalidDateTimeText;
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
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_105b: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1182: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b2: Unknown result type (might be due to invalid IL or missing references)
		tbVolumeSpaceSize = new TextBox();
		lbVolumeSpaceSize = new Label();
		tbVolumeNumber = new TextBox();
		lbVolumeNumber = new Label();
		tbVolumeSetId = new TextBox();
		lbVolumeSetId = new Label();
		tbVolumeCreationDate = new TextBox();
		lbVloumeCreationDate = new Label();
		tbVolumeModificationDate = new TextBox();
		lbVolumeModificationDate = new Label();
		tbVolumeExpirationDate = new TextBox();
		lbVolumeExpirationDate = new Label();
		tbVolumeEffectiveDate = new TextBox();
		lbVolumeEffectiveDate = new Label();
		tbSystemId = new TextBox();
		tbVolumeId = new TextBox();
		tbPublisherId = new TextBox();
		tbPreparerId = new TextBox();
		tbApplicationId = new TextBox();
		tbCopyrightFileId = new TextBox();
		tbAbstractFileId = new TextBox();
		tbBibliographicFileId = new TextBox();
		lbSystemId = new Label();
		lbVolumeId = new Label();
		nbPublisherId = new Label();
		lbPreparerId = new Label();
		lbApplicationId = new Label();
		lbCopyrightFileId = new Label();
		lbAbstractFileId = new Label();
		lbBibliographicFileId = new Label();
		tbLogicalBlockSize = new TextBox();
		lbLogicalBlockSize = new Label();
		((Control)this).SuspendLayout();
		((Control)tbVolumeSpaceSize).BackColor = SystemColors.Window;
		((Control)tbVolumeSpaceSize).Location = new Point(414, 48);
		((Control)tbVolumeSpaceSize).Margin = new Padding(2);
		((Control)tbVolumeSpaceSize).Name = "tbVolumeSpaceSize";
		((TextBoxBase)tbVolumeSpaceSize).ReadOnly = true;
		((Control)tbVolumeSpaceSize).Size = new Size(155, 20);
		((Control)tbVolumeSpaceSize).TabIndex = 9;
		tbVolumeSpaceSize.TextAlign = (HorizontalAlignment)2;
		((Control)lbVolumeSpaceSize).Location = new Point(277, 50);
		((Control)lbVolumeSpaceSize).Margin = new Padding(2, 0, 2, 0);
		((Control)lbVolumeSpaceSize).MinimumSize = new Size(130, 13);
		((Control)lbVolumeSpaceSize).Name = "lbVolumeSpaceSize";
		((Control)lbVolumeSpaceSize).Size = new Size(133, 13);
		((Control)lbVolumeSpaceSize).TabIndex = 8;
		((Control)lbVolumeSpaceSize).Text = "卷空间大小:";
		lbVolumeSpaceSize.TextAlign = (ContentAlignment)4;
		((Control)tbVolumeNumber).BackColor = SystemColors.Window;
		((Control)tbVolumeNumber).Location = new Point(414, 26);
		((Control)tbVolumeNumber).Margin = new Padding(2);
		((Control)tbVolumeNumber).Name = "tbVolumeNumber";
		((TextBoxBase)tbVolumeNumber).ReadOnly = true;
		((Control)tbVolumeNumber).Size = new Size(155, 20);
		((Control)tbVolumeNumber).TabIndex = 11;
		tbVolumeNumber.TextAlign = (HorizontalAlignment)2;
		((Control)lbVolumeNumber).Location = new Point(277, 28);
		((Control)lbVolumeNumber).Margin = new Padding(2, 0, 2, 0);
		((Control)lbVolumeNumber).MinimumSize = new Size(130, 13);
		((Control)lbVolumeNumber).Name = "lbVolumeNumber";
		((Control)lbVolumeNumber).Size = new Size(133, 13);
		((Control)lbVolumeNumber).TabIndex = 10;
		((Control)lbVolumeNumber).Text = "卷号:";
		lbVolumeNumber.TextAlign = (ContentAlignment)4;
		((Control)tbVolumeSetId).BackColor = SystemColors.Window;
		((Control)tbVolumeSetId).Location = new Point(414, 4);
		((Control)tbVolumeSetId).Margin = new Padding(2);
		((Control)tbVolumeSetId).Name = "tbVolumeSetId";
		((TextBoxBase)tbVolumeSetId).ReadOnly = true;
		((Control)tbVolumeSetId).Size = new Size(155, 20);
		((Control)tbVolumeSetId).TabIndex = 23;
		tbVolumeSetId.TextAlign = (HorizontalAlignment)2;
		((Control)lbVolumeSetId).Location = new Point(277, 6);
		((Control)lbVolumeSetId).Margin = new Padding(2, 0, 2, 0);
		((Control)lbVolumeSetId).MinimumSize = new Size(130, 13);
		((Control)lbVolumeSetId).Name = "lbVolumeSetId";
		((Control)lbVolumeSetId).Size = new Size(133, 13);
		((Control)lbVolumeSetId).TabIndex = 22;
		((Control)lbVolumeSetId).Text = "卷集ID:";
		lbVolumeSetId.TextAlign = (ContentAlignment)4;
		((Control)tbVolumeCreationDate).BackColor = SystemColors.Window;
		((Control)tbVolumeCreationDate).Location = new Point(414, 114);
		((Control)tbVolumeCreationDate).Margin = new Padding(2);
		((Control)tbVolumeCreationDate).Name = "tbVolumeCreationDate";
		((TextBoxBase)tbVolumeCreationDate).ReadOnly = true;
		((Control)tbVolumeCreationDate).Size = new Size(155, 20);
		((Control)tbVolumeCreationDate).TabIndex = 37;
		tbVolumeCreationDate.TextAlign = (HorizontalAlignment)2;
		((Control)lbVloumeCreationDate).Location = new Point(277, 116);
		((Control)lbVloumeCreationDate).Margin = new Padding(2, 0, 2, 0);
		((Control)lbVloumeCreationDate).MinimumSize = new Size(130, 13);
		((Control)lbVloumeCreationDate).Name = "lbVloumeCreationDate";
		((Control)lbVloumeCreationDate).Size = new Size(133, 13);
		((Control)lbVloumeCreationDate).TabIndex = 36;
		((Control)lbVloumeCreationDate).Text = "卷创建日期:";
		lbVloumeCreationDate.TextAlign = (ContentAlignment)4;
		((Control)tbVolumeModificationDate).BackColor = SystemColors.Window;
		((Control)tbVolumeModificationDate).Location = new Point(414, 136);
		((Control)tbVolumeModificationDate).Margin = new Padding(2);
		((Control)tbVolumeModificationDate).Name = "tbVolumeModificationDate";
		((TextBoxBase)tbVolumeModificationDate).ReadOnly = true;
		((Control)tbVolumeModificationDate).Size = new Size(155, 20);
		((Control)tbVolumeModificationDate).TabIndex = 39;
		tbVolumeModificationDate.TextAlign = (HorizontalAlignment)2;
		((Control)lbVolumeModificationDate).Location = new Point(277, 138);
		((Control)lbVolumeModificationDate).Margin = new Padding(2, 0, 2, 0);
		((Control)lbVolumeModificationDate).MinimumSize = new Size(130, 13);
		((Control)lbVolumeModificationDate).Name = "lbVolumeModificationDate";
		((Control)lbVolumeModificationDate).Size = new Size(133, 13);
		((Control)lbVolumeModificationDate).TabIndex = 38;
		((Control)lbVolumeModificationDate).Text = "卷修改日期:";
		lbVolumeModificationDate.TextAlign = (ContentAlignment)4;
		((Control)tbVolumeExpirationDate).BackColor = SystemColors.Window;
		((Control)tbVolumeExpirationDate).Location = new Point(414, 70);
		((Control)tbVolumeExpirationDate).Margin = new Padding(2);
		((Control)tbVolumeExpirationDate).Name = "tbVolumeExpirationDate";
		((TextBoxBase)tbVolumeExpirationDate).ReadOnly = true;
		((Control)tbVolumeExpirationDate).Size = new Size(155, 20);
		((Control)tbVolumeExpirationDate).TabIndex = 41;
		tbVolumeExpirationDate.TextAlign = (HorizontalAlignment)2;
		((Control)lbVolumeExpirationDate).Location = new Point(277, 72);
		((Control)lbVolumeExpirationDate).Margin = new Padding(2, 0, 2, 0);
		((Control)lbVolumeExpirationDate).MinimumSize = new Size(130, 13);
		((Control)lbVolumeExpirationDate).Name = "lbVolumeExpirationDate";
		((Control)lbVolumeExpirationDate).Size = new Size(133, 13);
		((Control)lbVolumeExpirationDate).TabIndex = 40;
		((Control)lbVolumeExpirationDate).Text = "卷过期日期:";
		lbVolumeExpirationDate.TextAlign = (ContentAlignment)4;
		((Control)tbVolumeEffectiveDate).BackColor = SystemColors.Window;
		((Control)tbVolumeEffectiveDate).Location = new Point(414, 92);
		((Control)tbVolumeEffectiveDate).Margin = new Padding(2);
		((Control)tbVolumeEffectiveDate).Name = "tbVolumeEffectiveDate";
		((TextBoxBase)tbVolumeEffectiveDate).ReadOnly = true;
		((Control)tbVolumeEffectiveDate).Size = new Size(155, 20);
		((Control)tbVolumeEffectiveDate).TabIndex = 43;
		tbVolumeEffectiveDate.TextAlign = (HorizontalAlignment)2;
		((Control)lbVolumeEffectiveDate).Location = new Point(277, 94);
		((Control)lbVolumeEffectiveDate).Margin = new Padding(2, 0, 2, 0);
		((Control)lbVolumeEffectiveDate).MinimumSize = new Size(130, 13);
		((Control)lbVolumeEffectiveDate).Name = "lbVolumeEffectiveDate";
		((Control)lbVolumeEffectiveDate).Size = new Size(133, 13);
		((Control)lbVolumeEffectiveDate).TabIndex = 42;
		((Control)lbVolumeEffectiveDate).Text = "卷生效日期:";
		lbVolumeEffectiveDate.TextAlign = (ContentAlignment)4;
		((Control)tbSystemId).BackColor = SystemColors.Window;
		((Control)tbSystemId).Location = new Point(113, 4);
		((Control)tbSystemId).Margin = new Padding(2);
		((Control)tbSystemId).Name = "tbSystemId";
		((TextBoxBase)tbSystemId).ReadOnly = true;
		((Control)tbSystemId).Size = new Size(155, 20);
		((Control)tbSystemId).TabIndex = 5;
		tbSystemId.TextAlign = (HorizontalAlignment)2;
		((Control)tbVolumeId).BackColor = SystemColors.Window;
		((Control)tbVolumeId).Location = new Point(113, 26);
		((Control)tbVolumeId).Margin = new Padding(2);
		((Control)tbVolumeId).Name = "tbVolumeId";
		((TextBoxBase)tbVolumeId).ReadOnly = true;
		((Control)tbVolumeId).Size = new Size(155, 20);
		((Control)tbVolumeId).TabIndex = 7;
		tbVolumeId.TextAlign = (HorizontalAlignment)2;
		((Control)tbPublisherId).BackColor = SystemColors.Window;
		((Control)tbPublisherId).Location = new Point(113, 70);
		((Control)tbPublisherId).Margin = new Padding(2);
		((Control)tbPublisherId).Name = "tbPublisherId";
		((TextBoxBase)tbPublisherId).ReadOnly = true;
		((Control)tbPublisherId).Size = new Size(155, 20);
		((Control)tbPublisherId).TabIndex = 25;
		tbPublisherId.TextAlign = (HorizontalAlignment)2;
		((Control)tbPreparerId).BackColor = SystemColors.Window;
		((Control)tbPreparerId).Location = new Point(113, 92);
		((Control)tbPreparerId).Margin = new Padding(2);
		((Control)tbPreparerId).Name = "tbPreparerId";
		((TextBoxBase)tbPreparerId).ReadOnly = true;
		((Control)tbPreparerId).Size = new Size(155, 20);
		((Control)tbPreparerId).TabIndex = 27;
		tbPreparerId.TextAlign = (HorizontalAlignment)2;
		((Control)tbApplicationId).BackColor = SystemColors.Window;
		((Control)tbApplicationId).Location = new Point(113, 48);
		((Control)tbApplicationId).Margin = new Padding(2);
		((Control)tbApplicationId).Name = "tbApplicationId";
		((TextBoxBase)tbApplicationId).ReadOnly = true;
		((Control)tbApplicationId).Size = new Size(155, 20);
		((Control)tbApplicationId).TabIndex = 29;
		tbApplicationId.TextAlign = (HorizontalAlignment)2;
		((Control)tbCopyrightFileId).BackColor = SystemColors.Window;
		((Control)tbCopyrightFileId).Location = new Point(113, 114);
		((Control)tbCopyrightFileId).Margin = new Padding(2);
		((Control)tbCopyrightFileId).Name = "tbCopyrightFileId";
		((TextBoxBase)tbCopyrightFileId).ReadOnly = true;
		((Control)tbCopyrightFileId).Size = new Size(155, 20);
		((Control)tbCopyrightFileId).TabIndex = 31;
		tbCopyrightFileId.TextAlign = (HorizontalAlignment)2;
		((Control)tbAbstractFileId).BackColor = SystemColors.Window;
		((Control)tbAbstractFileId).Location = new Point(113, 136);
		((Control)tbAbstractFileId).Margin = new Padding(2);
		((Control)tbAbstractFileId).Name = "tbAbstractFileId";
		((TextBoxBase)tbAbstractFileId).ReadOnly = true;
		((Control)tbAbstractFileId).Size = new Size(155, 20);
		((Control)tbAbstractFileId).TabIndex = 33;
		tbAbstractFileId.TextAlign = (HorizontalAlignment)2;
		((Control)tbBibliographicFileId).BackColor = SystemColors.Window;
		((Control)tbBibliographicFileId).Location = new Point(113, 159);
		((Control)tbBibliographicFileId).Margin = new Padding(2);
		((Control)tbBibliographicFileId).Name = "tbBibliographicFileId";
		((TextBoxBase)tbBibliographicFileId).ReadOnly = true;
		((Control)tbBibliographicFileId).Size = new Size(155, 20);
		((Control)tbBibliographicFileId).TabIndex = 35;
		tbBibliographicFileId.TextAlign = (HorizontalAlignment)2;
		((Control)lbSystemId).Location = new Point(2, 6);
		((Control)lbSystemId).Margin = new Padding(2, 0, 2, 0);
		((Control)lbSystemId).MinimumSize = new Size(107, 13);
		((Control)lbSystemId).Name = "lbSystemId";
		((Control)lbSystemId).Size = new Size(107, 13);
		((Control)lbSystemId).TabIndex = 4;
		((Control)lbSystemId).Text = "系统ID:";
		lbSystemId.TextAlign = (ContentAlignment)4;
		((Control)lbVolumeId).Location = new Point(2, 28);
		((Control)lbVolumeId).Margin = new Padding(2, 0, 2, 0);
		((Control)lbVolumeId).MinimumSize = new Size(107, 13);
		((Control)lbVolumeId).Name = "lbVolumeId";
		((Control)lbVolumeId).Size = new Size(107, 13);
		((Control)lbVolumeId).TabIndex = 6;
		((Control)lbVolumeId).Text = "卷ID:";
		lbVolumeId.TextAlign = (ContentAlignment)4;
		((Control)nbPublisherId).Location = new Point(2, 72);
		((Control)nbPublisherId).Margin = new Padding(2, 0, 2, 0);
		((Control)nbPublisherId).MinimumSize = new Size(107, 13);
		((Control)nbPublisherId).Name = "nbPublisherId";
		((Control)nbPublisherId).Size = new Size(107, 13);
		((Control)nbPublisherId).TabIndex = 24;
		((Control)nbPublisherId).Text = "发布者ID:";
		nbPublisherId.TextAlign = (ContentAlignment)4;
		((Control)lbPreparerId).Location = new Point(2, 94);
		((Control)lbPreparerId).Margin = new Padding(2, 0, 2, 0);
		((Control)lbPreparerId).MinimumSize = new Size(107, 13);
		((Control)lbPreparerId).Name = "lbPreparerId";
		((Control)lbPreparerId).Size = new Size(107, 13);
		((Control)lbPreparerId).TabIndex = 26;
		((Control)lbPreparerId).Text = "编制者ID:";
		lbPreparerId.TextAlign = (ContentAlignment)4;
		((Control)lbApplicationId).Location = new Point(2, 50);
		((Control)lbApplicationId).Margin = new Padding(2, 0, 2, 0);
		((Control)lbApplicationId).MinimumSize = new Size(107, 13);
		((Control)lbApplicationId).Name = "lbApplicationId";
		((Control)lbApplicationId).Size = new Size(107, 13);
		((Control)lbApplicationId).TabIndex = 28;
		((Control)lbApplicationId).Text = "应用程序ID:";
		lbApplicationId.TextAlign = (ContentAlignment)4;
		((Control)lbCopyrightFileId).Location = new Point(2, 116);
		((Control)lbCopyrightFileId).Margin = new Padding(2, 0, 2, 0);
		((Control)lbCopyrightFileId).MinimumSize = new Size(107, 13);
		((Control)lbCopyrightFileId).Name = "lbCopyrightFileId";
		((Control)lbCopyrightFileId).Size = new Size(107, 13);
		((Control)lbCopyrightFileId).TabIndex = 30;
		((Control)lbCopyrightFileId).Text = "版权文件ID:";
		lbCopyrightFileId.TextAlign = (ContentAlignment)4;
		((Control)lbAbstractFileId).Location = new Point(2, 138);
		((Control)lbAbstractFileId).Margin = new Padding(2, 0, 2, 0);
		((Control)lbAbstractFileId).MinimumSize = new Size(107, 13);
		((Control)lbAbstractFileId).Name = "lbAbstractFileId";
		((Control)lbAbstractFileId).Size = new Size(107, 13);
		((Control)lbAbstractFileId).TabIndex = 32;
		((Control)lbAbstractFileId).Text = "摘要文件ID:";
		lbAbstractFileId.TextAlign = (ContentAlignment)4;
		((Control)lbBibliographicFileId).Location = new Point(2, 161);
		((Control)lbBibliographicFileId).Margin = new Padding(2, 0, 2, 0);
		((Control)lbBibliographicFileId).MinimumSize = new Size(107, 13);
		((Control)lbBibliographicFileId).Name = "lbBibliographicFileId";
		((Control)lbBibliographicFileId).Size = new Size(107, 13);
		((Control)lbBibliographicFileId).TabIndex = 34;
		((Control)lbBibliographicFileId).Text = "书目文件ID:";
		lbBibliographicFileId.TextAlign = (ContentAlignment)4;
		((Control)tbLogicalBlockSize).BackColor = SystemColors.Window;
		((Control)tbLogicalBlockSize).Location = new Point(414, 159);
		((Control)tbLogicalBlockSize).Margin = new Padding(2);
		((Control)tbLogicalBlockSize).Name = "tbLogicalBlockSize";
		((TextBoxBase)tbLogicalBlockSize).ReadOnly = true;
		((Control)tbLogicalBlockSize).Size = new Size(155, 20);
		((Control)tbLogicalBlockSize).TabIndex = 45;
		tbLogicalBlockSize.TextAlign = (HorizontalAlignment)2;
		((Control)lbLogicalBlockSize).Location = new Point(277, 161);
		((Control)lbLogicalBlockSize).Margin = new Padding(2, 0, 2, 0);
		((Control)lbLogicalBlockSize).MinimumSize = new Size(130, 13);
		((Control)lbLogicalBlockSize).Name = "lbLogicalBlockSize";
		((Control)lbLogicalBlockSize).Size = new Size(133, 13);
		((Control)lbLogicalBlockSize).TabIndex = 44;
		((Control)lbLogicalBlockSize).Text = "逻辑块大小:";
		lbLogicalBlockSize.TextAlign = (ContentAlignment)4;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).AutoSize = true;
		((Control)this).Controls.Add((Control)(object)tbLogicalBlockSize);
		((Control)this).Controls.Add((Control)(object)lbLogicalBlockSize);
		((Control)this).Controls.Add((Control)(object)tbVolumeEffectiveDate);
		((Control)this).Controls.Add((Control)(object)lbVolumeEffectiveDate);
		((Control)this).Controls.Add((Control)(object)tbVolumeExpirationDate);
		((Control)this).Controls.Add((Control)(object)lbVolumeExpirationDate);
		((Control)this).Controls.Add((Control)(object)tbVolumeModificationDate);
		((Control)this).Controls.Add((Control)(object)lbVolumeModificationDate);
		((Control)this).Controls.Add((Control)(object)tbVolumeCreationDate);
		((Control)this).Controls.Add((Control)(object)lbVloumeCreationDate);
		((Control)this).Controls.Add((Control)(object)tbBibliographicFileId);
		((Control)this).Controls.Add((Control)(object)lbBibliographicFileId);
		((Control)this).Controls.Add((Control)(object)tbAbstractFileId);
		((Control)this).Controls.Add((Control)(object)lbAbstractFileId);
		((Control)this).Controls.Add((Control)(object)tbCopyrightFileId);
		((Control)this).Controls.Add((Control)(object)lbCopyrightFileId);
		((Control)this).Controls.Add((Control)(object)tbApplicationId);
		((Control)this).Controls.Add((Control)(object)lbApplicationId);
		((Control)this).Controls.Add((Control)(object)tbPreparerId);
		((Control)this).Controls.Add((Control)(object)lbPreparerId);
		((Control)this).Controls.Add((Control)(object)tbPublisherId);
		((Control)this).Controls.Add((Control)(object)nbPublisherId);
		((Control)this).Controls.Add((Control)(object)tbVolumeSetId);
		((Control)this).Controls.Add((Control)(object)lbVolumeSetId);
		((Control)this).Controls.Add((Control)(object)tbVolumeNumber);
		((Control)this).Controls.Add((Control)(object)lbVolumeNumber);
		((Control)this).Controls.Add((Control)(object)tbVolumeSpaceSize);
		((Control)this).Controls.Add((Control)(object)lbVolumeSpaceSize);
		((Control)this).Controls.Add((Control)(object)tbVolumeId);
		((Control)this).Controls.Add((Control)(object)lbVolumeId);
		((Control)this).Controls.Add((Control)(object)tbSystemId);
		((Control)this).Controls.Add((Control)(object)lbSystemId);
		((Control)this).Margin = new Padding(2);
		((Control)this).Name = "PrimaryVolumeDescriptorViewer";
		((Control)this).Size = new Size(575, 181);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
