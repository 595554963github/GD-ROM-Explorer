using System.Collections.Generic;
using System.Windows.Forms;
using GDRomExplorer.UserControls;
using ImageReader.ISO9660.DirectoryRecords;

namespace GDRomExplorer.DiscView;

public class DiscListViewSelectionHandlerFactory : DiscSelectionHandlerFactory<ListView>
{
	public DiscListViewSelectionHandlerFactory(DiscViewExplorer Context, ListView Control)
		: base(Context, Control)
	{
	}

	private DiscViewSelection<IList<DirectoryRecord>> newSelectionHandlers(IList<DirectoryRecord> DirectoryRecords)
	{
		return DiscViewSelection<IList<DirectoryRecord>>.NewHandlersForListView(Context.DirectoryRecords_MouseRightClickHandler, Context.DirectoryRecords_MouseLeftClickHandler, Context.DirectoryRecords_MouseDoubleLeftClicksHandler, DirectoryRecords);
	}

	public override IDiscViewSelection newSelectionHandlers(object Handle)
	{
		if (Handle is IList<DirectoryRecord>)
		{
			IList<DirectoryRecord> directoryRecords = Handle as IList<DirectoryRecord>;
			return newSelectionHandlers(directoryRecords);
		}
		return null;
	}
}
