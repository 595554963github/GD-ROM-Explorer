using System;
using System.Threading;

namespace SEGATools.UserProcess;

public abstract class UserProcessWaitingForUserConsentEventArgs : EventArgs
{
	public string QuestionTitleResourceName { get; private set; }

	public string QuestionContentResourceName { get; private set; }

	public string[] QuestionContentArgs { get; private set; }

	public bool HasStringArguments
	{
		get
		{
			if (QuestionContentArgs != null)
			{
				return QuestionContentArgs.Length > 0;
			}
			return false;
		}
	}

	public object UserState { get; private set; }

	public ManualResetEvent ResetEvent { get; private set; }

	public UserProcessWaitingForUserConsentEventArgs(string questionTitleResourceName, string questionContentResourceName, string[] questionContentArgs, object state)
	{
		QuestionTitleResourceName = questionTitleResourceName;
		QuestionContentResourceName = questionContentResourceName;
		QuestionContentArgs = questionContentArgs;
		UserState = state;
		ResetEvent = new ManualResetEvent(initialState: false);
	}
}
