namespace GDRomExplorer.Events;

public interface IEventArgs<T>
{
	T Value { get; }
}
