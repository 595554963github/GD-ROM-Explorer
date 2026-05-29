namespace SEGATools.UserProcess;

public class UserProcessWaitingForUserConsentFileConflictEventArgs : UserProcessWaitingForUserConsentEventArgs
{
	public UserProcessWaitingForUserConsentFileConflictEventArgs(string questionTitleResourceName, string questionContentResourceName, string[] questionContentArgs, object state)
		: base(questionTitleResourceName, questionContentResourceName, questionContentArgs, state)
	{
	}
}
