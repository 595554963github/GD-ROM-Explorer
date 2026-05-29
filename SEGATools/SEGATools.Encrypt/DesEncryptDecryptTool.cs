using System;
using System.ComponentModel;
using System.IO;
using System.Security.Cryptography;
using SEGATools.UserProcess;
using SEGATools.VirtualFile;

namespace SEGATools.Encrypt;

public class DesEncryptDecryptTool : UserProcessBase
{

	private const int BUFFER_SIZE = 65536;

	public event AsyncOperationProgressChangedEventHandler DecryptionProgressChanged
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

	public event AsyncOperationCompletedEventHandler DecryptionCompleted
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

	public void EncryptAsync(IVirtualFile inputFile, IVirtualFile outputFile, DESKey Key, object taskId)
	{
		AsyncOperation asyncOp = CreateAsyncOperation(taskId);
		var i = inputFile; var o = outputFile; var ct = Key.EncryptionCryptoTransform;
		System.Threading.Tasks.Task.Run(() => EncryptOrDecryptWorker(i, o, ct, asyncOp));
	}

	public void DecryptAsync(IVirtualFile inputFile, IVirtualFile outputFile, DESKey Key, object taskId)
	{
		AsyncOperation asyncOp = CreateAsyncOperation(taskId);
		var i = inputFile; var o = outputFile; var ct = Key.DecryptionCryptoTransform;
		System.Threading.Tasks.Task.Run(() => EncryptOrDecryptWorker(i, o, ct, asyncOp));
	}

	private void EncryptOrDecryptWorker(IVirtualFile inputFile, IVirtualFile outputFile, ICryptoTransform CryptoTransform, AsyncOperation asyncOp)
	{
		int num = 0;
		byte[] buffer = new byte[65536];
		Exception ex = null;
		UserProcessProgressChangedEventArgs userProcessProgressChangedEventArgs = null;
		try
		{
			using System.IO.Stream stream = inputFile.FileInputStream;
			using System.IO.Stream outputStream = outputFile.FileOutputStream;
			stream.Seek(0L, SeekOrigin.Begin);
			while (stream.Position < stream.Length && !TaskCanceled(asyncOp))
			{
				using (MemoryStream stream2 = new MemoryStream(buffer))
				{
					using CryptoStream cryptoStream = new CryptoStream(stream2, CryptoTransform, CryptoStreamMode.Write);
					EncryptOrDecryptBuffer(buffer, cryptoStream, stream, outputStream);
				}
				num = (int)((double)stream.Position / (double)stream.Length * 100.0);
				userProcessProgressChangedEventArgs = new UserProcessProgressChangedEventArgs(inputFile.OriginalFileName, outputFile.OriginalFileName, num, num, asyncOp.UserSuppliedState);
				ReportProgress(userProcessProgressChangedEventArgs, asyncOp);
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		if (TaskCanceled(asyncOp) || ex != null)
		{
			try
			{
				File.Delete(outputFile.OriginalFileName);
			}
			catch (Exception ex3)
			{
				UserProcessBase.logger.ErrorFormat("无法删除文件{0}: {1}", outputFile.OriginalFileName, ex3.Message);
			}
		}
		ReportCompletion(outputFile.OriginalFileName, ex, asyncOp);
	}

	private void EncryptOrDecryptBuffer(byte[] Buffer, CryptoStream CryptoStream, System.IO.Stream InputStream, System.IO.Stream OutputStream)
	{
		int num = 0;
		int num2 = 0;
		int num3 = Buffer.Length / 8;
		InputStream.Read(Buffer, 0, Buffer.Length);
		while (num < num3)
		{
			num2 = num++ * 8;
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse((Array)Buffer, num2, 8);
			}
			CryptoStream.Write(Buffer, num2, 8);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse((Array)Buffer, num2, 8);
			}
		}
		OutputStream.Write(Buffer, 0, Buffer.Length);
	}
}
