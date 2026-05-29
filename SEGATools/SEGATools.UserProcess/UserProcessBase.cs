using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Threading;

namespace SEGATools.UserProcess;

public class UserProcessBase : Component
{
	protected static readonly Logger.ILog logger = Logger.CreateLog();

	private HybridDictionary userStateToLifetime = new HybridDictionary();

	private Container components;

	private SendOrPostCallback onProgressReportDelegate;

	private SendOrPostCallback onCompletedDelegate;

	private SendOrPostCallback onProgressWaitingForUserConsentDelegate;

	private SendOrPostCallback onUpdateUIViewDelegate;

	public event AsyncOperationProgressChangedEventHandler AsyncOperationProgressChanged;

	public event AsyncOperationCompletedEventHandler AsyncOperationCompleted;

	public event AsyncOperationProgressWaitingForUserConsentEventHandler AsyncOperationWaitForUserConsent;

	public event AsyncOperationProgressUpdateUIEventHandler AsyncOperationUpdateUIView;

	public UserProcessBase(IContainer container)
		: this()
	{
		container.Add(this);
	}

	public UserProcessBase()
	{
		InitializeComponent();
		InitializeDelegates();
	}

	private void InitializeComponent()
	{
		components = new Container();
	}

	protected void InitializeDelegates()
	{
		onProgressReportDelegate = ProgressReport;
		onCompletedDelegate = ProcessCompleted;
		onProgressWaitingForUserConsentDelegate = ProcessWaitingForUserConsent;
		onUpdateUIViewDelegate = ProcessUpdateUIView;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	public void CancelAsync(object taskId)
	{
		if (userStateToLifetime[taskId] is AsyncOperation)
		{
			lock (userStateToLifetime.SyncRoot)
			{
				userStateToLifetime.Remove(taskId);
			}
		}
	}

	protected AsyncOperation CreateAsyncOperation(object taskId)
	{
		AsyncOperation asyncOperation = AsyncOperationManager.CreateOperation(taskId);
		lock (userStateToLifetime.SyncRoot)
		{
			if (userStateToLifetime.Contains(taskId))
			{
				throw new ArgumentException("任务ID参数必须是唯一的", "taskId");
			}
			userStateToLifetime[taskId] = asyncOperation;
			return asyncOperation;
		}
	}

	protected bool TaskCanceled(AsyncOperation asyncOp)
	{
		if (asyncOp == null)
		{
			return false;
		}
		return userStateToLifetime[asyncOp.UserSuppliedState] == null;
	}

	protected void ReportProgress(UserProcessProgressChangedEventArgs e, AsyncOperation asyncOp)
	{
		asyncOp.Post(onProgressReportDelegate, e);
		Thread.Sleep(0);
	}

	protected void ReportCompletion(string Filename, Exception exception, AsyncOperation asyncOp)
	{
		if (asyncOp != null)
		{
			bool canceled = RemoveTask(asyncOp);
			UserProcessCompletedEventArgs sendOrPostCallbackArg = new UserProcessCompletedEventArgs(Filename, exception, canceled, asyncOp.UserSuppliedState);
			EndTask(asyncOp, sendOrPostCallbackArg);
		}
	}

	protected bool AskForUserConsent(UserProcessWaitingForUserConsentEventArgs e, AsyncOperation asyncOp)
	{
		asyncOp.Post(onProgressWaitingForUserConsentDelegate, e);
		e.ResetEvent.WaitOne(-1, exitContext: true);
		return TaskCanceled(asyncOp);
	}

	protected void UpdateUIView(UserProcessUpdateUIViewEventArgs e, AsyncOperation asyncOp)
	{
		asyncOp?.Post(onUpdateUIViewDelegate, e);
	}

	private bool RemoveTask(AsyncOperation asyncOp)
	{
		bool flag = TaskCanceled(asyncOp);
		if (!flag)
		{
			lock (userStateToLifetime.SyncRoot)
			{
				userStateToLifetime.Remove(asyncOp.UserSuppliedState);
			}
		}
		return flag;
	}

	private void EndTask(AsyncOperation asyncOp, object SendOrPostCallbackArg)
	{
		asyncOp.PostOperationCompleted(onCompletedDelegate, SendOrPostCallbackArg);
	}

	private void ProgressReport(object operationState)
	{
		UserProcessProgressChangedEventArgs e = operationState as UserProcessProgressChangedEventArgs;
		OnProgressChanged(e);
	}

	private void ProcessCompleted(object operationState)
	{
		UserProcessCompletedEventArgs e = operationState as UserProcessCompletedEventArgs;
		OnProgressCompleted(e);
	}

	private void ProcessWaitingForUserConsent(object operationState)
	{
		UserProcessWaitingForUserConsentEventArgs e = operationState as UserProcessWaitingForUserConsentEventArgs;
		OnProgressWaitingForUserConsent(e);
	}

	private void ProcessUpdateUIView(object operationState)
	{
		UserProcessUpdateUIViewEventArgs e = operationState as UserProcessUpdateUIViewEventArgs;
		OnProgressUpdateUIView(e);
	}

	private void OnProgressChanged(UserProcessProgressChangedEventArgs e)
	{
		if (this.AsyncOperationProgressChanged != null)
		{
			this.AsyncOperationProgressChanged(e);
		}
	}

	private void OnProgressCompleted(UserProcessCompletedEventArgs e)
	{
		if (this.AsyncOperationCompleted != null)
		{
			this.AsyncOperationCompleted(this, e);
		}
	}

	private void OnProgressWaitingForUserConsent(UserProcessWaitingForUserConsentEventArgs e)
	{
		if (this.AsyncOperationWaitForUserConsent != null)
		{
			this.AsyncOperationWaitForUserConsent(e);
		}
	}

	private void OnProgressUpdateUIView(UserProcessUpdateUIViewEventArgs e)
	{
		if (this.AsyncOperationUpdateUIView != null)
		{
			this.AsyncOperationUpdateUIView(e);
		}
	}
}
