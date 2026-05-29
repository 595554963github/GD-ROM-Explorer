using System.Windows.Forms;

namespace GDRomExplorer.DiscView;

public class ContextMenuManager
{
	private MenuItemFactory Context;

	private ContextMenuStrip LastDisplayedContextMenu;

	public ContextMenuManager(MenuItemFactory Context)
	{
		this.Context = Context;
	}

	public ContextMenuStrip CreateContextMenu(ToolStripItem[] MenuItems)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ContextMenuStrip val = new ContextMenuStrip();
		((ToolStrip)val).Items.AddRange(MenuItems);
		return val;
	}

	public ContextMenuStrip CreateAndShowContextMenu(ToolStripItem[] MenuItems)
	{
		CloseContextMenuIfAny();
		LastDisplayedContextMenu = CreateContextMenu(MenuItems);
		((ToolStripDropDown)LastDisplayedContextMenu).Show(Cursor.Position);
		return LastDisplayedContextMenu;
	}

	public void CloseContextMenuIfAny()
	{
		if (LastDisplayedContextMenu != null)
		{
			((ToolStripDropDown)LastDisplayedContextMenu).Close();
		}
	}
}
