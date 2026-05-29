using System.Windows.Forms;

namespace GDRomExplorer.DiscView;

public interface IDiscViewSelection
{
	void HandleAfterSelect();

	void HandleDoubleLeftClicks();

	void HandleLeftClick();

	void HandleRightClick();

	void HandleMouseEvent(MouseEventArgs MouseEvent);
}
