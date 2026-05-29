using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SEGATools.Binary;
using SEGATools.Properties;

namespace SEGATools.Security;

public class InitialProgramLibraryReferences : UserControl
{
	private IContainer components;

	private TableLayoutPanel tableLayoutPanel;

	private Label lbLibraryHint;

	private ListView listViewLibRef;

	public InitialProgramLibraryReferences()
	{
		InitializeComponent();
		InitializeHintText(0);
		InitializeListViewColumns();
	}

	public void LoadInitialProgram(InitialProgramExtended ip)
	{
		if (ip != null)
		{
			LoadLibraryReferences(ip);
		}
	}

	private void InitializeHintText(int NumberOfLibraries)
	{
		string arg = NumberOfLibraries switch
		{
			0 => Resources.LibRefNoLibFound, 
			1 => Resources.LibRefNumberSingle, 
			_ => string.Format(Resources.LibRefNumberPlurial, NumberOfLibraries), 
		};
		((Control)lbLibraryHint).Text = string.Format(Resources.LibRefHint, arg);
	}

	private void InitializeListViewColumns()
	{
		listViewLibRef.Columns.Add(createColumn(Resources.LibRefColumnName, (HorizontalAlignment)0));
		listViewLibRef.Columns.Add(createColumn(Resources.LibRefColumnVersion, (HorizontalAlignment)1));
		listViewLibRef.Columns.Add(createColumn(Resources.LibRefColumnBuildDate, (HorizontalAlignment)1));
		ResizeListViewColumns();
	}

	private void LoadLibraryReferences(InitialProgramExtended ip)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		foreach (SEGALibrary item in ip.Libraries.OrderBy((SEGALibrary lib) => lib.Name))
		{
			ListViewItem val = new ListViewItem(new string[3]
			{
				item.Name,
				item.Version.ToString(),
				item.BuildDate.ToString()
			});
			listViewLibRef.Items.Add(val);
		}
		InitializeHintText(ip.Libraries.Count);
		ResizeListViewColumns();
	}

	private void ResizeListViewColumns()
	{
		listViewLibRef.AutoResizeColumns((ColumnHeaderAutoResizeStyle)1);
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
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		tableLayoutPanel = new TableLayoutPanel();
		lbLibraryHint = new Label();
		listViewLibRef = new ListView();
		((Control)tableLayoutPanel).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)tableLayoutPanel).BackColor = Color.Transparent;
		tableLayoutPanel.ColumnCount = 1;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)2, 100f));
		tableLayoutPanel.Controls.Add((Control)(object)lbLibraryHint, 0, 0);
		tableLayoutPanel.Controls.Add((Control)(object)listViewLibRef, 0, 1);
		((Control)tableLayoutPanel).Dock = (DockStyle)5;
		((Control)tableLayoutPanel).Location = new Point(0, 0);
		((Control)tableLayoutPanel).Name = "tableLayoutPanel";
		tableLayoutPanel.RowCount = 2;
		tableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)1, 24f));
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		((Control)tableLayoutPanel).Size = new Size(428, 150);
		((Control)tableLayoutPanel).TabIndex = 0;
		((Control)lbLibraryHint).BackColor = Color.Transparent;
		((Control)lbLibraryHint).Dock = (DockStyle)5;
		((Control)lbLibraryHint).Location = new Point(3, 0);
		((Control)lbLibraryHint).Name = "lbLibraryHint";
		((Control)lbLibraryHint).Size = new Size(422, 24);
		((Control)lbLibraryHint).TabIndex = 0;
		((Control)lbLibraryHint).Text = "...";
		lbLibraryHint.TextAlign = (ContentAlignment)16;
		((Control)listViewLibRef).BackColor = SystemColors.Window;
		((Control)listViewLibRef).Dock = (DockStyle)5;
		listViewLibRef.FullRowSelect = true;
		listViewLibRef.HeaderStyle = (ColumnHeaderStyle)1;
		((Control)listViewLibRef).Location = new Point(0, 24);
		((Control)listViewLibRef).Margin = new Padding(0);
		listViewLibRef.MultiSelect = false;
		((Control)listViewLibRef).Name = "listViewLibRef";
		listViewLibRef.ShowGroups = false;
		((Control)listViewLibRef).Size = new Size(428, 126);
		((Control)listViewLibRef).TabIndex = 1;
		listViewLibRef.UseCompatibleStateImageBehavior = false;
		listViewLibRef.View = (View)1;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Control;
		((Control)this).Controls.Add((Control)(object)tableLayoutPanel);
		((Control)this).Name = "InitialProgramLibraryReferences";
		((Control)this).Size = new Size(428, 150);
		((Control)tableLayoutPanel).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
