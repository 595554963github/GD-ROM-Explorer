using System;

namespace GDRomExplorer.Events;

public class EventArgs<T> : EventArgs, IEventArgs<T>
{
	public T Value { get; private set; }

	public EventArgs(T value)
	{
		Value = value;
	}
}
