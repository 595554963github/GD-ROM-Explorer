using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GDRomExplorer.Others;
using GDRomExplorer.Resources;
using SEGATools.Audio;
using SEGATools.Disc;
using SEGATools.Encrypt;
using SEGATools.GDEmu;
using SEGATools.Scanner;
using SEGATools.UserProcess;

namespace GDRomExplorer.Forms;

public class FormProcess : Form
{
	internal class ProcessInfo
	{
		internal string ProcessTitle;

		internal string ProcessSubTitle;

		internal string ProcessTypeName;

		internal static ProcessInfo GetProcessInfoForDesEncryptor()
		{
			ProcessInfo processInfo = new ProcessInfo();
			processInfo.ProcessTitle = Strings.DESEncryptorTitle;
			processInfo.ProcessSubTitle = Strings.DESEncryptorSubTitle;
			processInfo.ProcessTypeName = Strings.DESEncryptorTypeName;
			return processInfo;
		}

		internal static ProcessInfo GetProcessInfoForDesDecryptor()
		{
			ProcessInfo processInfo = new ProcessInfo();
			processInfo.ProcessTitle = Strings.DESDecryptorTitle;
			processInfo.ProcessSubTitle = Strings.DESDecryptorSubTitle;
			processInfo.ProcessTypeName = Strings.DESDescriptorTypeName;
			return processInfo;
		}

		internal static ProcessInfo GetProcessInfoForFileScanner()
		{
			ProcessInfo processInfo = new ProcessInfo();
			processInfo.ProcessTitle = Strings.FileScannerTitle;
			processInfo.ProcessSubTitle = Strings.FileScannerSubTitle;
			processInfo.ProcessTypeName = Strings.FileScannerTypeName;
			return processInfo;
		}

		internal static ProcessInfo GetProcessInfoForDiscExtractor()
		{
			ProcessInfo processInfo = new ProcessInfo();
			processInfo.ProcessTitle = Strings.FileExtractorTitle;
			processInfo.ProcessSubTitle = Strings.FileExtractorSubTitle;
			processInfo.ProcessTypeName = Strings.FileExtractorTypeName;
			return processInfo;
		}

		internal static ProcessInfo GetProcessInfoForRawToWavConverter()
		{
			ProcessInfo processInfo = new ProcessInfo();
			processInfo.ProcessTitle = Strings.Raw2WavConverterTitle;
			processInfo.ProcessSubTitle = Strings.Raw2WavConverterSubTitle;
			processInfo.ProcessTypeName = Strings.Raw2WavConverterTypeName;
			return processInfo;
		}

		internal static ProcessInfo GetProcessInfoForGDEmuConverter()
		{
			ProcessInfo processInfo = new ProcessInfo();
			processInfo.ProcessTitle = Strings.GDEmuExporterTitle;
			processInfo.ProcessSubTitle = Strings.GDEmuExporterSubTitle;
			processInfo.ProcessTypeName = Strings.GDEmuExporterTypeName;
			return processInfo;
		}
	}

	private static readonly Logger.ILog logger = Logger.CreateLog();

	private UserProcessBase process;

	private ProcessInfo processInfo;

	private Guid currentConversionTaskId;

	private ProgressBar progressBarUnique;

	private Label progressBarLabelUnique;

	private Point progressBarLabelUniqueInitialLocation;

	private Size progressBarLabelUniqueInitialSize;

	private bool NotifyAppStatusEvent;

	private IContainer components;

	private GroupBox groupBoxProgress;

	private ProgressBar progressBarTotal;

	private ProgressBar progressBarCurrent;

	private Label lbOutputTitle;

	private Label lbInputTitle;

	private Button btCancel;

	private Label lbOutput;

	private Label lbInput;

	private Label lbTotalPercentage;

	private Label lbCurrentPercentage;

	public static FormProcess createForDiscExtractor(DiscExtractor discExtractor, Guid TaskId)
	{
		ProcessInfo processInfoForDiscExtractor = ProcessInfo.GetProcessInfoForDiscExtractor();
		return new FormProcess(discExtractor, processInfoForDiscExtractor, TaskId, NotifyAppStatusEvent: true);
	}

	public static FormProcess createForRawToWavConverter(Raw2WavConverter raw2WavConverter, Guid TaskId)
	{
		ProcessInfo processInfoForRawToWavConverter = ProcessInfo.GetProcessInfoForRawToWavConverter();
		return new FormProcess(raw2WavConverter, processInfoForRawToWavConverter, TaskId, NotifyAppStatusEvent: true);
	}

	public static FormProcess createForDesEncryptor(DesEncryptDecryptTool desDecryptor, Guid TaskId)
	{
		ProcessInfo processInfoForDesEncryptor = ProcessInfo.GetProcessInfoForDesEncryptor();
		return new FormProcess(desDecryptor, processInfoForDesEncryptor, TaskId, NotifyAppStatusEvent: true);
	}

	public static FormProcess createForDesDecryptor(DesEncryptDecryptTool desDecryptor, Guid TaskId)
	{
		ProcessInfo processInfoForDesDecryptor = ProcessInfo.GetProcessInfoForDesDecryptor();
		return new FormProcess(desDecryptor, processInfoForDesDecryptor, TaskId, NotifyAppStatusEvent: true);
	}

	public static FormProcess createForFileScanner(FileScanner fileScanner, Guid TaskId)
	{
		ProcessInfo processInfoForFileScanner = ProcessInfo.GetProcessInfoForFileScanner();
		return new FormProcess(fileScanner, processInfoForFileScanner, TaskId, NotifyAppStatusEvent: true);
	}

	public static FormProcess createForGDEmuConverter(GDEmuConverter gdEmuConverter, Guid TaskId)
	{
		ProcessInfo processInfoForGDEmuConverter = ProcessInfo.GetProcessInfoForGDEmuConverter();
		return new FormProcess(gdEmuConverter, processInfoForGDEmuConverter, TaskId, NotifyAppStatusEvent: false);
	}

	private FormProcess(UserProcessBase Process, ProcessInfo ProcessInfo, Guid TaskId, bool NotifyAppStatusEvent)
	{
		InitializeComponent();
		process = Process;
		processInfo = ProcessInfo;
		((Control)this).Text = processInfo.ProcessTitle;
		((Control)groupBoxProgress).Text = processInfo.ProcessSubTitle + ":";
		currentConversionTaskId = TaskId;
		progressBarUnique = progressBarCurrent;
		progressBarLabelUnique = lbCurrentPercentage;
		progressBarLabelUniqueInitialLocation = ((Control)progressBarLabelUnique).Location;
		progressBarLabelUniqueInitialSize = ((Control)progressBarUnique).Size;
		this.NotifyAppStatusEvent = NotifyAppStatusEvent;
		AddEventListeners();
	}

	private void AddEventListeners()
	{
		process.AsyncOperationProgressChanged += ProgressChanged;
		process.AsyncOperationCompleted += ProcessCompleted;
		process.AsyncOperationWaitForUserConsent += ProcessWaitForUserConsent;
		process.AsyncOperationUpdateUIView += ProcessUpdateUIView;
	}

	private void RemoveEventListeners()
	{
		process.AsyncOperationProgressChanged -= ProgressChanged;
		process.AsyncOperationCompleted -= ProcessCompleted;
		process.AsyncOperationWaitForUserConsent -= ProcessWaitForUserConsent;
		process.AsyncOperationUpdateUIView -= ProcessUpdateUIView;
	}

	private void UpdateProgressBar(ProgressBar ProgressBar, Label ProgressPercentage, int Percentage)
	{
		if (Percentage != ProgressBar.Value)
		{
			ProgressBar.Value = ((Percentage >= 100) ? 100 : Percentage);
			((Control)ProgressPercentage).Text = ProgressBar.Value + "%";
		}
	}

	private void NotifyNewAppStatus(string message)
	{
		if (NotifyAppStatusEvent)
		{
			AppStatus.NotifyNewAppStatus(message);
		}
	}

	private void UpdateProgressBarsWithInitialValues()
	{
		((Control)progressBarUnique).Size = progressBarLabelUniqueInitialSize;
		((Control)progressBarLabelUnique).Location = progressBarLabelUniqueInitialLocation;
	}

	private void ResizeForOneProgressBarWithPercentage()
	{
		((Control)progressBarUnique).Height = ((Control)progressBarTotal).Location.Y + ((Control)progressBarTotal).Height - ((Control)progressBarCurrent).Location.Y;
		((Control)progressBarLabelUnique).Location = new Point(((Control)lbCurrentPercentage).Location.X, ((Control)progressBarCurrent).Location.Y + (((Control)progressBarCurrent).Height - ((Control)lbCurrentPercentage).Height) / 2);
	}

	private void ResizeForOneProgressBarWithoutPercentage()
	{
		ResizeForOneProgressBarWithPercentage();
		((Control)progressBarUnique).Width = ((Control)lbTotalPercentage).Location.X + ((Control)lbTotalPercentage).Width - ((Control)progressBarTotal).Location.X;
	}

	private void UpdateInputTitleAndText(string newTitle, bool showText)
	{
		((Control)lbInputTitle).Text = newTitle;
		((Control)lbInput).Visible = showText;
	}

	private void ProgressChanged(UserProcessProgressChangedEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (!((Control)this).Visible)
		{
			((Form)this).ShowDialog();
		}
		UpdateProgressBar(progressBarCurrent, lbCurrentPercentage, e.ProgressPercentage);
		UpdateProgressBar(progressBarTotal, lbTotalPercentage, e.TotalProgressPercentage);
		((Control)lbInput).Text = e.Input;
		((Control)lbOutput).Text = e.Output;
		((Control)this).Update();
	}

	private void ProcessCompleted(object sender, UserProcessCompletedEventArgs e)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (e.Error != null)
		{
			string text = $"{processInfo.ProcessTypeName} error with \"{e.ResourceName}\":\n{e.Error.Message}";
			logger.Error(text);
			MessageBox.Show((IWin32Window)(object)this, text, processInfo.ProcessTitle, (MessageBoxButtons)0, (MessageBoxIcon)16);
			NotifyNewAppStatus(text);
		}
		else if (e.Cancelled)
		{
			string text = $"{processInfo.ProcessTypeName} canceled!";
			logger.Info(text);
			NotifyNewAppStatus(text);
		}
		else
		{
			UpdateProgressBar(progressBarCurrent, lbCurrentPercentage, 100);
			UpdateProgressBar(progressBarTotal, lbTotalPercentage, 100);
			string text = $"{processInfo.ProcessTypeName} successfully completed!";
			logger.Info(text);
			NotifyNewAppStatus(text);
		}
		RemoveEventListeners();
		((Form)this).Close();
	}

	private void ProcessWaitForUserConsent(UserProcessWaitingForUserConsentEventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		string @string = Strings.ResourceManager.GetString(e.QuestionTitleResourceName);
		string text = UserProcessEventArgsConverter.ToFormatedString(e, Strings.ResourceManager);
		DialogResult val = MessageBox.Show((IWin32Window)(object)this, text, @string, (MessageBoxButtons)4, (MessageBoxIcon)48);
		if ((int)val != 6)
		{
			process.CancelAsync(currentConversionTaskId);
		}
		e.ResetEvent.Set();
	}

	private void ProcessUpdateUIView(UserProcessUpdateUIViewEventArgs e)
	{
		UpdateProgressBarsWithInitialValues();
		switch (e.UIStyle)
		{
		case UserProcessUpdateUIViewEventArgs.UserProgressUIStyle.OneProgressBarWithoutPercentage:
			((Control)progressBarTotal).Visible = false;
			((Control)lbTotalPercentage).Visible = false;
			((Control)progressBarCurrent).Visible = true;
			((Control)lbCurrentPercentage).Visible = false;
			progressBarCurrent.Style = (ProgressBarStyle)2;
			ResizeForOneProgressBarWithoutPercentage();
			break;
		case UserProcessUpdateUIViewEventArgs.UserProgressUIStyle.OneProgressBarWithPercentage:
			((Control)progressBarTotal).Visible = false;
			((Control)lbTotalPercentage).Visible = false;
			((Control)progressBarCurrent).Visible = true;
			((Control)lbCurrentPercentage).Visible = true;
			progressBarCurrent.Style = (ProgressBarStyle)1;
			ResizeForOneProgressBarWithPercentage();
			break;
		case UserProcessUpdateUIViewEventArgs.UserProgressUIStyle.TwoProgressBarsWithPercentage:
			((Control)progressBarTotal).Visible = true;
			((Control)lbTotalPercentage).Visible = true;
			((Control)progressBarCurrent).Visible = true;
			((Control)lbCurrentPercentage).Visible = true;
			progressBarTotal.Style = (ProgressBarStyle)1;
			progressBarCurrent.Style = (ProgressBarStyle)1;
			break;
		}
		if (e.UpdateInputTitle)
		{
			string @string = Strings.ResourceManager.GetString(e.InputTitleResourceName);
			UpdateInputTitleAndText(@string, e.ShowInputText);
		}
	}

	private void btCancel_Click(object sender, EventArgs e)
	{
		process.CancelAsync(currentConversionTaskId);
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
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected O, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Expected O, but got Unknown
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(FormProcess));
		groupBoxProgress = new GroupBox();
		lbCurrentPercentage = new Label();
		lbTotalPercentage = new Label();
		lbOutput = new Label();
		lbInput = new Label();
		btCancel = new Button();
		progressBarTotal = new ProgressBar();
		progressBarCurrent = new ProgressBar();
		lbOutputTitle = new Label();
		lbInputTitle = new Label();
		((Control)groupBoxProgress).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)groupBoxProgress).Controls.Add((Control)(object)lbOutputTitle);
		((Control)groupBoxProgress).Controls.Add((Control)(object)lbInputTitle);
		((Control)groupBoxProgress).Controls.Add((Control)(object)lbCurrentPercentage);
		((Control)groupBoxProgress).Controls.Add((Control)(object)lbTotalPercentage);
		((Control)groupBoxProgress).Controls.Add((Control)(object)lbOutput);
		((Control)groupBoxProgress).Controls.Add((Control)(object)lbInput);
		((Control)groupBoxProgress).Controls.Add((Control)(object)btCancel);
		((Control)groupBoxProgress).Controls.Add((Control)(object)progressBarTotal);
		((Control)groupBoxProgress).Controls.Add((Control)(object)progressBarCurrent);
		((Control)groupBoxProgress).Location = new Point(12, 12);
		((Control)groupBoxProgress).Name = "groupBoxProgress";
		((Control)groupBoxProgress).Size = new Size(421, 137);
		((Control)groupBoxProgress).TabIndex = 9;
		groupBoxProgress.TabStop = false;
		((Control)groupBoxProgress).Text = "ProgressSubTitle";
		((Control)lbCurrentPercentage).AutoSize = true;
		((Control)lbCurrentPercentage).BackColor = Color.Transparent;
		((Control)lbCurrentPercentage).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		lbCurrentPercentage.ImageAlign = (ContentAlignment)64;
		((Control)lbCurrentPercentage).Location = new Point(370, 66);
		((Control)lbCurrentPercentage).Name = "lbCurrentPercentage";
		((Control)lbCurrentPercentage).Size = new Size(45, 16);
		((Control)lbCurrentPercentage).TabIndex = 9;
		((Control)lbCurrentPercentage).Text = "100%";
		lbCurrentPercentage.TextAlign = (ContentAlignment)64;
		((Control)lbTotalPercentage).AutoSize = true;
		((Control)lbTotalPercentage).BackColor = Color.Transparent;
		((Control)lbTotalPercentage).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		lbTotalPercentage.ImageAlign = (ContentAlignment)64;
		((Control)lbTotalPercentage).Location = new Point(370, 87);
		((Control)lbTotalPercentage).Name = "lbTotalPercentage";
		((Control)lbTotalPercentage).Size = new Size(45, 16);
		((Control)lbTotalPercentage).TabIndex = 10;
		((Control)lbTotalPercentage).Text = "100%";
		lbTotalPercentage.TextAlign = (ContentAlignment)64;
		lbOutput.AutoEllipsis = true;
		((Control)lbOutput).Location = new Point(51, 43);
		((Control)lbOutput).Name = "lbOutput";
		((Control)lbOutput).Size = new Size(358, 14);
		((Control)lbOutput).TabIndex = 8;
		lbInput.AutoEllipsis = true;
		((Control)lbInput).Location = new Point(51, 20);
		((Control)lbInput).Name = "lbInput";
		((Control)lbInput).Size = new Size(358, 14);
		((Control)lbInput).TabIndex = 7;
		btCancel.DialogResult = (DialogResult)2;
		((ButtonBase)btCancel).FlatStyle = (FlatStyle)1;
		((Control)btCancel).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btCancel).ForeColor = Color.FromArgb(248, 48, 0);
		((Control)btCancel).Location = new Point(156, 108);
		((Control)btCancel).Name = "btCancel";
		((Control)btCancel).Size = new Size(108, 22);
		((Control)btCancel).TabIndex = 6;
		((Control)btCancel).Text = "取消";
		((ButtonBase)btCancel).UseVisualStyleBackColor = false;
		((Control)btCancel).Click += btCancel_Click;
		((Control)progressBarTotal).Location = new Point(8, 87);
		((Control)progressBarTotal).Name = "progressBarTotal";
		((Control)progressBarTotal).Size = new Size(356, 15);
		((Control)progressBarTotal).TabIndex = 4;
		((Control)progressBarCurrent).Location = new Point(8, 66);
		((Control)progressBarCurrent).Name = "progressBarCurrent";
		((Control)progressBarCurrent).Size = new Size(356, 15);
		((Control)progressBarCurrent).TabIndex = 3;
		((Control)lbOutputTitle).AutoSize = true;
		((Control)lbOutputTitle).Location = new Point(6, 43);
		((Control)lbOutputTitle).Name = "lbOutputTitle";
		((Control)lbOutputTitle).Size = new Size(42, 13);
		((Control)lbOutputTitle).TabIndex = 1;
		((Control)lbOutputTitle).Text = "输出:";
		((Control)lbInputTitle).AutoSize = true;
		((Control)lbInputTitle).Location = new Point(6, 20);
		((Control)lbInputTitle).Name = "lbInputTitle";
		((Control)lbInputTitle).Size = new Size(34, 13);
		((Control)lbInputTitle).TabIndex = 0;
		((Control)lbInputTitle).Text = "输入:";
		lbInputTitle.TextAlign = (ContentAlignment)16;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.Window;
		((Form)this).CancelButton = (IButtonControl)(object)btCancel;
		((Form)this).ClientSize = new Size(445, 161);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)groupBoxProgress);
		this.DoubleBuffered = true;
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormProcess";
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).Text = "进程标题";
		((Control)groupBoxProgress).ResumeLayout(false);
		((Control)groupBoxProgress).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
