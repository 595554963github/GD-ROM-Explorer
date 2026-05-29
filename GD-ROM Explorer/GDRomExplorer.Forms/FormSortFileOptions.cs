using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GDRomExplorer.Resources;

namespace GDRomExplorer.Forms;

public class FormSortFileOptions : Form
{
	protected static string DEFAULT_PREFIX = "data\\";

	protected static int DEFAULT_LOWEST_FILE_WEIGHT = 0;

	private IContainer components;

	private TextBox tbPathPrefix;

	private Label lbDESKey;

	private Button btGenerateSortFile;

	private Button btCancel;

	private Label lbLowestFileWeight;

	private Label lbInfoSortFile;

	private NumericUpDown nudFileWeight;

	public string PathPrefix { get; private set; }

	public int LowestFileWeight { get; private set; }

	public FormSortFileOptions()
	{
		InitializeComponent();
		PathPrefix = DEFAULT_PREFIX;
		LowestFileWeight = DEFAULT_LOWEST_FILE_WEIGHT;
	}

	private void btCancel_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void FormGetSortTxtPrefix_Load(object sender, EventArgs e)
	{
		((Control)lbInfoSortFile).Text = Strings.SortFileOptionsHint;
		nudFileWeight.Value = LowestFileWeight;
		((Control)tbPathPrefix).Text = PathPrefix;
		((Control)tbPathPrefix).Focus();
	}

	private void btGenerateSortFile_Click(object sender, EventArgs e)
	{
		PathPrefix = ((Control)tbPathPrefix).Text;
		LowestFileWeight = Convert.ToInt32(nudFileWeight.Value);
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
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected O, but got Unknown
		tbPathPrefix = new TextBox();
		lbDESKey = new Label();
		btGenerateSortFile = new Button();
		btCancel = new Button();
		lbLowestFileWeight = new Label();
		lbInfoSortFile = new Label();
		nudFileWeight = new NumericUpDown();
		((ISupportInitialize)nudFileWeight).BeginInit();
		((Control)this).SuspendLayout();
		((Control)tbPathPrefix).Location = new Point(78, 6);
		((TextBoxBase)tbPathPrefix).MaxLength = 0;
		((Control)tbPathPrefix).Name = "tbPathPrefix";
		((Control)tbPathPrefix).Size = new Size(130, 20);
		((Control)tbPathPrefix).TabIndex = 0;
		((Control)tbPathPrefix).Text = "data\\";
		((Control)lbDESKey).AutoSize = true;
		((Control)lbDESKey).Location = new Point(12, 9);
		((Control)lbDESKey).Name = "lbDESKey";
		((Control)lbDESKey).Size = new Size(60, 13);
		((Control)lbDESKey).TabIndex = 2;
		((Control)lbDESKey).Text = "路径前缀:";
		btGenerateSortFile.DialogResult = (DialogResult)1;
		((ButtonBase)btGenerateSortFile).FlatStyle = (FlatStyle)1;
		((Control)btGenerateSortFile).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btGenerateSortFile).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btGenerateSortFile).Location = new Point(250, 102);
		((Control)btGenerateSortFile).Name = "btGenerateSortFile";
		((Control)btGenerateSortFile).Size = new Size(127, 22);
		((Control)btGenerateSortFile).TabIndex = 1;
		((Control)btGenerateSortFile).Text = "生成排序文件";
		((ButtonBase)btGenerateSortFile).UseVisualStyleBackColor = false;
		((Control)btGenerateSortFile).Click += btGenerateSortFile_Click;
		btCancel.DialogResult = (DialogResult)2;
		((ButtonBase)btCancel).FlatStyle = (FlatStyle)1;
		((Control)btCancel).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btCancel).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btCancel).Location = new Point(15, 102);
		((Control)btCancel).Name = "btCancel";
		((Control)btCancel).Size = new Size(127, 22);
		((Control)btCancel).TabIndex = 2;
		((Control)btCancel).Text = "取消";
		((ButtonBase)btCancel).UseVisualStyleBackColor = false;
		((Control)btCancel).Click += btCancel_Click;
		((Control)lbLowestFileWeight).AutoSize = true;
		((Control)lbLowestFileWeight).Location = new Point(214, 9);
		((Control)lbLowestFileWeight).Name = "lbLowestFileWeight";
		((Control)lbLowestFileWeight).Size = new Size(94, 13);
		((Control)lbLowestFileWeight).TabIndex = 3;
		((Control)lbLowestFileWeight).Text = "最低文件大小:";
		((Control)lbInfoSortFile).Location = new Point(12, 35);
		((Control)lbInfoSortFile).Name = "lbInfoSortFile";
		((Control)lbInfoSortFile).Size = new Size(364, 64);
		((Control)lbInfoSortFile).TabIndex = 0;
		((Control)lbInfoSortFile).Text = "排序文件信息";
		((Control)nudFileWeight).Location = new Point(316, 7);
		nudFileWeight.Maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		((Control)nudFileWeight).Name = "nudFileWeight";
		((Control)nudFileWeight).Size = new Size(60, 20);
		((Control)nudFileWeight).TabIndex = 1;
		((UpDownBase)nudFileWeight).TextAlign = (HorizontalAlignment)2;
		nudFileWeight.ThousandsSeparator = true;
		((Form)this).AcceptButton = (IButtonControl)(object)btGenerateSortFile;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).CancelButton = (IButtonControl)(object)btCancel;
		((Form)this).ClientSize = new Size(389, 136);
		((Control)this).Controls.Add((Control)(object)nudFileWeight);
		((Control)this).Controls.Add((Control)(object)lbInfoSortFile);
		((Control)this).Controls.Add((Control)(object)lbLowestFileWeight);
		((Control)this).Controls.Add((Control)(object)btCancel);
		((Control)this).Controls.Add((Control)(object)btGenerateSortFile);
		((Control)this).Controls.Add((Control)(object)tbPathPrefix);
		((Control)this).Controls.Add((Control)(object)lbDESKey);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormSortFileOptions";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "排序文件选项:";
		((Form)this).Load += FormGetSortTxtPrefix_Load;
		((ISupportInitialize)nudFileWeight).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
