using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using SEGATools.Binary;
using SEGATools.DiscFileSystem;
using SEGATools.Scanner;
using SEGATools.UserProcess;
using SEGATools.VirtualFile;

namespace SEGATools.Disc;

public class DiscOpener : UserProcessBase
{

	private IDiscFileSystem disc;

	private bool computePathTable;

	public IDiscFileSystem DiscFileSystem => disc;

	public event AsyncOperationProgressChangedEventHandler FileOpenerProgressChanged
	{
		add
		{
			base.AsyncOperationProgressChanged += value;
		}
		remove
		{
			base.AsyncOperationProgressChanged -= value;
		}
	}

	public event AsyncOperationCompletedEventHandler FileOpenerCompleted
	{
		add
		{
			base.AsyncOperationCompleted += value;
		}
		remove
		{
			base.AsyncOperationCompleted -= value;
		}
	}

	public DiscOpener()
	{
	}

	public DiscOpener(IContainer container)
		: base(container)
	{
	}

	public void OpenImageAsync(string Filename, IDiscFileSystemConverter ImageFileConverter, bool ComputePathTable)
	{
		Guid guid = Guid.NewGuid();
		AsyncOperation asyncOp = CreateAsyncOperation(guid);
		computePathTable = ComputePathTable;
		string fn = Filename;
		IDiscFileSystemConverter converter = ImageFileConverter;
		System.Threading.Tasks.Task.Run(() => FileOpenerWorker(fn, converter, asyncOp));
	}

	public void OpenImage(string Filename, IDiscFileSystemConverter ImageFileConverter, bool ComputePathTable)
	{
		computePathTable = ComputePathTable;
		FileOpenerWorker(Filename, ImageFileConverter, null);
	}

	public void CloseImage()
	{
		if (disc != null)
		{
			disc.Close();
			disc = null;
		}
	}

	private void FileOpenerWorker(string Filename, IDiscFileSystemConverter ImageFileConverter, AsyncOperation asyncOp)
	{
		Exception ex = null;
		if (asyncOp != null)
		{
			UserProcessProgressChangedEventArgs e = new UserProcessProgressChangedEventArgs(Filename, 0, asyncOp.UserSuppliedState);
			ReportProgress(e, asyncOp);
		}
		if (disc != null)
		{
			disc.Close();
			disc = null;
		}
		try
		{
			disc = DiscFileSystemBuilder.ToDisc(Filename, ImageFileConverter, computePathTable);
			foreach (IDiscSession item in disc.Sessions.FindAll((IDiscSession session) => session.BootStrap != null))
			{
				using FileScanner fileScanner = new FileScanner();
				IVirtualFile<System.IO.Stream> file = VirtualFileFactory.createVirtualFile(item.BootStrap.Stream, disc.FileName);
				List<SEGALibrary> libraries = fileScanner.ScanFile(file, FileScannerPattern.aPatternForSEGALibraries(), new FileScannerResultConverterForSEGALibrary());
				disc.RegisterLibraries(item.BootStrap, libraries);
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
			disc = null;
			UserProcessBase.logger.DebugFormat("读取镜像文件时出错:{0}", ex2);
		}
		if ((TaskCanceled(asyncOp) || ex != null) && disc != null)
		{
			disc.Close();
			disc = null;
		}
		ReportCompletion(Filename, ex, asyncOp);
	}
}
