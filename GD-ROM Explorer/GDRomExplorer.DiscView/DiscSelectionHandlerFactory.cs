using GDRomExplorer.UserControls;

namespace GDRomExplorer.DiscView;

public interface DiscSelectionHandlerFactory
{
	IDiscViewSelection newSelectionHandlers(object Handle);
}
public abstract class DiscSelectionHandlerFactory<T> : DiscSelectionHandlerFactory
{
	protected DiscViewExplorer Context;

	private T Control;

	public DiscSelectionHandlerFactory(DiscViewExplorer Context, T Control)
	{
		this.Context = Context;
		this.Control = Control;
	}

	public abstract IDiscViewSelection newSelectionHandlers(object Handle);
}
