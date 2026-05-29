using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ImageReader.DiscSectors;
using SEGATools.Formater;
using SEGATools.Properties;

namespace SEGATools.Security;

public class InitialProgramTocViewer : UserControl
{
	private IContainer components;

	private Label lbTocHint;

	private TableLayoutPanel tableLayoutPanel;

	private ListView listViewToc;

	public InitialProgramTocViewer()
	{
		InitializeComponent();
		InitializeHintText(0);
		InitializeListViewColumns();
	}

	public void LoadInitialProgram(InitialProgramExtended ip)
	{
		if (ip != null)
		{
			LoadToc(ip);
		}
	}

	private void InitializeHintText(int NumberOfTracks)
	{
		string arg = NumberOfTracks switch
		{
			0 => Resources.TocNoTrackFound, 
			1 => Resources.TocTrackNumberSingle, 
			_ => string.Format(Resources.TocTrackNumberPlurial, NumberOfTracks), 
		};
		((Control)lbTocHint).Text = string.Format(Resources.TocHint, arg);
	}

	private void InitializeListViewColumns()
	{
		listViewToc.Columns.Add(createColumn(Resources.TocColumnName, (HorizontalAlignment)2));
		listViewToc.Columns.Add(createColumn(Resources.TocColumnDataType, (HorizontalAlignment)2));
		listViewToc.Columns.Add(createColumn(Resources.TocColumnStart, (HorizontalAlignment)1));
		listViewToc.Columns.Add(createColumn(Resources.TocColumnEnd, (HorizontalAlignment)1));
		listViewToc.Columns.Add(createColumn(Resources.TocColumnSizeInSectors, (HorizontalAlignment)1));
		listViewToc.Columns.Add(createColumn(Resources.TocColumnSize, (HorizontalAlignment)1));
		listViewToc.Columns.Add(createColumn(Resources.TocColumnSizeInBytes, (HorizontalAlignment)1));
		ResizeListViewColumns();
	}

	private static ColumnHeader createColumn(string Name, HorizontalAlignment alignment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ColumnHeader val = new ColumnHeader();
		val.Text = Name;
		val.TextAlign = alignment;
		return val;
	}

	private void ResizeListViewColumns()
	{
		listViewToc.AutoResizeColumns((ColumnHeaderAutoResizeStyle)1);
	}

	private void LoadToc(InitialProgram ip)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		if (ip.TableOfContent == null)
		{
			InitializeHintText(0);
			ResizeListViewColumns();
			return;
		}
		foreach (InitialProgramTrackInfo track in ip.TableOfContent.Tracks)
		{
			long size = track.Size * DiscSectorCommon.RawSectorSize;
			ListViewItem val = new ListViewItem(new string[7]
			{
				$"{track.Index:00}",
				track.Ctrl.ToString().ToLower(),
				track.FrameAddress.ToString(),
				track.LastFrameAddress.ToString(),
				track.Size.ToString(),
				SizeFormater.ToHumanReadableSize(size),
				size.ToString()
			});
			listViewToc.Items.Add(val);
		}
		InitializeHintText(ip.TableOfContent.Tracks.Count);
		ResizeListViewColumns();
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
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		lbTocHint = new Label();
		tableLayoutPanel = new TableLayoutPanel();
		listViewToc = new ListView();
		((Control)tableLayoutPanel).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)lbTocHint).BackColor = Color.Transparent;
		((Control)lbTocHint).Dock = (DockStyle)5;
		((Control)lbTocHint).Location = new Point(3, 0);
		((Control)lbTocHint).Name = "lbTocHint";
		((Control)lbTocHint).Size = new Size(422, 24);
		((Control)lbTocHint).TabIndex = 0;
		((Control)lbTocHint).Text = "...";
		lbTocHint.TextAlign = (ContentAlignment)16;
		((Control)tableLayoutPanel).BackColor = Color.Transparent;
		tableLayoutPanel.ColumnCount = 1;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)2, 100f));
		tableLayoutPanel.Controls.Add((Control)(object)lbTocHint, 0, 0);
		tableLayoutPanel.Controls.Add((Control)(object)listViewToc, 0, 1);
		((Control)tableLayoutPanel).Dock = (DockStyle)5;
		((Control)tableLayoutPanel).Location = new Point(0, 0);
		((Control)tableLayoutPanel).Name = "tableLayoutPanel";
		tableLayoutPanel.RowCount = 2;
		tableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)1, 24f));
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		((Control)tableLayoutPanel).Size = new Size(428, 150);
		((Control)tableLayoutPanel).TabIndex = 1;
		((Control)listViewToc).BackColor = SystemColors.Window;
		((Control)listViewToc).CausesValidation = false;
		((Control)listViewToc).Dock = (DockStyle)5;
		listViewToc.FullRowSelect = true;
		listViewToc.HeaderStyle = (ColumnHeaderStyle)1;
		((Control)listViewToc).Location = new Point(0, 24);
		((Control)listViewToc).Margin = new Padding(0);
		((Control)listViewToc).Name = "listViewToc";
		listViewToc.ShowGroups = false;
		((Control)listViewToc).Size = new Size(428, 126);
		((Control)listViewToc).TabIndex = 1;
		listViewToc.UseCompatibleStateImageBehavior = false;
		listViewToc.View = (View)1;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = Color.Transparent;
		((Control)this).Controls.Add((Control)(object)tableLayoutPanel);
		((Control)this).Name = "InitialProgramTocViewer";
		((Control)this).Size = new Size(428, 150);
		((Control)tableLayoutPanel).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
