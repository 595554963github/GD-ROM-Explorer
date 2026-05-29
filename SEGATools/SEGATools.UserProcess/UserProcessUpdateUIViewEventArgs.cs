using System;

namespace SEGATools.UserProcess;

public class UserProcessUpdateUIViewEventArgs : EventArgs
{
	public enum UserProgressUIStyle
	{
		OneProgressBarWithPercentage,
		OneProgressBarWithoutPercentage,
		TwoProgressBarsWithPercentage
	}

	public UserProgressUIStyle UIStyle { get; private set; }

	public string InputTitleResourceName { get; private set; }

	public bool UpdateInputTitle { get; private set; }

	public bool ShowInputText { get; private set; }

	public UserProcessUpdateUIViewEventArgs(UserProgressUIStyle userProgressUIStyle, bool showInputText)
	{
		UIStyle = userProgressUIStyle;
		UpdateInputTitle = false;
		ShowInputText = showInputText;
	}

	public UserProcessUpdateUIViewEventArgs(UserProgressUIStyle userProgressUIStyle, string newInputTitleResourceName, bool showInputText)
	{
		UIStyle = userProgressUIStyle;
		InputTitleResourceName = newInputTitleResourceName;
		UpdateInputTitle = true;
		ShowInputText = showInputText;
	}

	public static UserProcessUpdateUIViewEventArgs OneProgressBarWithoutPercentage(string newInputTitleResourceName, bool showInputText)
	{
		return new UserProcessUpdateUIViewEventArgs(UserProgressUIStyle.OneProgressBarWithoutPercentage, newInputTitleResourceName, showInputText);
	}
}
