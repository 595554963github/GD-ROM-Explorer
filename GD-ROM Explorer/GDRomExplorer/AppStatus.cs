namespace GDRomExplorer;

public class AppStatus
{
	public delegate void AppStatusUpdateEventHandler(string message);

	public static event AppStatusUpdateEventHandler OnAppStatusUpdate;

	public static void NotifyNewAppStatus(string message)
	{
		if (AppStatus.OnAppStatusUpdate != null)
		{
			AppStatus.OnAppStatusUpdate(message);
		}
	}
}
