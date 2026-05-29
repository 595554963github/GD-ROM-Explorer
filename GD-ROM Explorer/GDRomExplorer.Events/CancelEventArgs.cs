using System.ComponentModel;

namespace GDRomExplorer.Events;

public class CancelEventArgs<T> : CancelEventArgs, IEventArgs<T>
{
	public T Value { get; private set; }

	public CancelEventArgs(T value)
		: this(value, cancel: false)
	{
	}

	public CancelEventArgs(T value, bool cancel)
		: base(cancel)
	{
		Value = value;
	}
}
