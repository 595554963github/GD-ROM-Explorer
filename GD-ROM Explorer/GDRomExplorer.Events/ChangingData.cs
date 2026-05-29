namespace GDRomExplorer.Events;

public class ChangingData<T>
{
	public T OldData { get; private set; }

	public T NewData { get; private set; }

	public ChangingData(T oldData, T newData)
	{
		OldData = oldData;
		NewData = newData;
	}
}
