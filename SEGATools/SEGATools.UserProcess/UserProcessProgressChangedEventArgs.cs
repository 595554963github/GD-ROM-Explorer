using System.ComponentModel;

namespace SEGATools.UserProcess;

public class UserProcessProgressChangedEventArgs : ProgressChangedEventArgs
{
	public int TotalProgressPercentage { get; private set; }

	public string Input { get; private set; }

	public string Output { get; private set; }

	public UserProcessProgressChangedEventArgs(string inputOrOutput, int progressPercentage, object userToken)
		: this(inputOrOutput, inputOrOutput, progressPercentage, progressPercentage, userToken)
	{
	}

	public UserProcessProgressChangedEventArgs(string input, string output, int progressPercentage, object userToken)
		: this(input, output, progressPercentage, progressPercentage, userToken)
	{
	}

	public UserProcessProgressChangedEventArgs(string input, string output, int progressPercentage, int totalProgressPercentage, object userToken)
		: base(progressPercentage, userToken)
	{
		Input = input;
		Output = output;
		TotalProgressPercentage = totalProgressPercentage;
	}
}
