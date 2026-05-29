using System;
using System.Resources;
using System.Text;
using SEGATools.UserProcess;

namespace GDRomExplorer.Others;

public class UserProcessEventArgsConverter
{
	private static class DefaultWaitForUserConsentEventArgs
	{
		public static string ToFormatedString(UserProcessWaitingForUserConsentEventArgs eventArgs, ResourceManager resourceManager)
		{
			string text = resourceManager.GetString(eventArgs.QuestionContentResourceName);
			if (eventArgs.HasStringArguments)
			{
				text = string.Format(text, eventArgs.QuestionContentArgs);
			}
			return text;
		}
	}

	private static class FileConflictEventArgs
	{
		public static string ToFormatedString(UserProcessWaitingForUserConsentEventArgs eventArgs, ResourceManager resourceManager)
		{
			string @string = resourceManager.GetString(eventArgs.QuestionContentResourceName);
			return string.Format(@string, CreateFileList(eventArgs.QuestionContentArgs, MaximumNumberOfLinesToDisplay));
		}

		private static string CreateFileList(string[] files, int MaximumNumberOfFilesToDisplay)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = Math.Min(MaximumNumberOfFilesToDisplay, files.Length);
			for (int i = 0; i < num; i++)
			{
				string value = files[i];
				stringBuilder.Append("- ").Append(value).Append("\n");
			}
			if (num < files.Length)
			{
				stringBuilder.Append("- etc.").Append("\n");
			}
			return stringBuilder.ToString();
		}
	}

	public static int MaximumNumberOfLinesToDisplay = 10;

	public static string ToFormatedString(UserProcessWaitingForUserConsentEventArgs eventArgs, ResourceManager resourceManager)
	{
		if (eventArgs is UserProcessWaitingForUserConsentFileConflictEventArgs)
		{
			return FileConflictEventArgs.ToFormatedString(eventArgs, resourceManager);
		}
		return DefaultWaitForUserConsentEventArgs.ToFormatedString(eventArgs, resourceManager);
	}
}
