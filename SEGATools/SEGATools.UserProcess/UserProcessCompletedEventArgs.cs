using System;
using System.ComponentModel;

namespace SEGATools.UserProcess;

public class UserProcessCompletedEventArgs : AsyncCompletedEventArgs
{
	public string ResourceName { get; private set; }

	public UserProcessCompletedEventArgs(string resourceName, Exception e, bool canceled, object state)
		: base(e, canceled, state)
	{
		ResourceName = resourceName;
	}
}
