using System.Windows.Forms;

namespace GDRomExplorer.DiscView;

public class DiscViewSelection<Selection> : IDiscViewSelection
{
	public delegate void SelectionHandler<HandleType>(HandleType handle);

	private static readonly Logger.ILog logger = Logger.CreateLog();

	private SelectionHandler<Selection> AfterSelectHandler;

	private SelectionHandler<Selection> RightClickHandler;

	private SelectionHandler<Selection> LeftClickHandler;

	private SelectionHandler<Selection> DoubleLeftClickHandler;

	private Selection Handle;

	private DiscViewSelection(SelectionHandler<Selection> AfterSelectHandler, SelectionHandler<Selection> RightClickHandler, SelectionHandler<Selection> LeftClickHandler, SelectionHandler<Selection> DoubleLeftClickHandler, Selection Handle)
	{
		this.AfterSelectHandler = AfterSelectHandler;
		this.RightClickHandler = RightClickHandler;
		this.LeftClickHandler = LeftClickHandler;
		this.DoubleLeftClickHandler = DoubleLeftClickHandler;
		this.Handle = Handle;
	}

	public static DiscViewSelection<Selection> NoHandler(Selection Handle)
	{
		return new DiscViewSelection<Selection>(null, null, null, null, Handle);
	}

	public static DiscViewSelection<Selection> NewHandlersForTreeView(SelectionHandler<Selection> AfterSelectHandler, SelectionHandler<Selection> RightClickHandler, SelectionHandler<Selection> DoubleLeftClickHandler, Selection Handle)
	{
		return new DiscViewSelection<Selection>(AfterSelectHandler, RightClickHandler, null, DoubleLeftClickHandler, Handle);
	}

	public static DiscViewSelection<Selection> NewHandlersForListView(SelectionHandler<Selection> RightClickHandler, SelectionHandler<Selection> LeftClickHandler, SelectionHandler<Selection> DoubleLeftClickHandler, Selection Handle)
	{
		return new DiscViewSelection<Selection>(null, RightClickHandler, LeftClickHandler, DoubleLeftClickHandler, Handle);
	}

	public void HandleAfterSelect()
	{
		if (AfterSelectHandler != null)
		{
			AfterSelectHandler(Handle);
		}
	}

	public void HandleLeftClick()
	{
		if (LeftClickHandler != null)
		{
			LeftClickHandler(Handle);
		}
	}

	public void HandleDoubleLeftClicks()
	{
		if (DoubleLeftClickHandler != null)
		{
			DoubleLeftClickHandler(Handle);
		}
	}

	public void HandleRightClick()
	{
		if (RightClickHandler != null)
		{
			RightClickHandler(Handle);
		}
	}

	public void HandleMouseEvent(MouseEventArgs MouseEvent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		MouseButtons button = MouseEvent.Button;
		if ((int)button != 1048576)
		{
			if ((int)button == 2097152)
			{
				HandleRightClick();
				return;
			}
		}
		else
		{
			if (MouseEvent.Clicks == 1)
			{
				HandleLeftClick();
				return;
			}
			if (MouseEvent.Clicks == 2)
			{
				HandleDoubleLeftClicks();
				return;
			}
		}
		logger.DebugFormat("No handler for {0} with {1} click(s) mouse button(s) {2}", Handle, MouseEvent.Clicks, MouseEvent.Button);
	}
}
