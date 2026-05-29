using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using log4net;
using log4net.Core;

namespace GDRomExplorer;

internal static class Logger
{
	internal interface ILog
	{
		bool IsDebugEnabled { get; }

		bool IsInfoEnabled { get; }

		bool IsWarnEnabled { get; }

		bool IsErrorEnabled { get; }

		bool IsFatalEnabled { get; }

		void Debug(object message);

		void Debug(object message, Exception exception);

		void DebugFormat(string format, params object[] args);

		void DebugFormat(string format, object arg0);

		void DebugFormat(string format, object arg0, object arg1);

		void DebugFormat(string format, object arg0, object arg1, object arg2);

		void DebugFormat(IFormatProvider provider, string format, params object[] args);

		void Info(object message);

		void Info(object message, Exception exception);

		void InfoFormat(string format, params object[] args);

		void InfoFormat(string format, object arg0);

		void InfoFormat(string format, object arg0, object arg1);

		void InfoFormat(string format, object arg0, object arg1, object arg2);

		void InfoFormat(IFormatProvider provider, string format, params object[] args);

		void Warn(object message);

		void Warn(object message, Exception exception);

		void WarnFormat(string format, params object[] args);

		void WarnFormat(string format, object arg0);

		void WarnFormat(string format, object arg0, object arg1);

		void WarnFormat(string format, object arg0, object arg1, object arg2);

		void WarnFormat(IFormatProvider provider, string format, params object[] args);

		void Error(object message);

		void Error(object message, Exception exception);

		void ErrorFormat(string format, params object[] args);

		void ErrorFormat(string format, object arg0);

		void ErrorFormat(string format, object arg0, object arg1);

		void ErrorFormat(string format, object arg0, object arg1, object arg2);

		void ErrorFormat(IFormatProvider provider, string format, params object[] args);

		void Fatal(object message);

		void Fatal(object message, Exception exception);

		void FatalFormat(string format, params object[] args);

		void FatalFormat(string format, object arg0);

		void FatalFormat(string format, object arg0, object arg1);

		void FatalFormat(string format, object arg0, object arg1, object arg2);

		void FatalFormat(IFormatProvider provider, string format, params object[] args);
	}

	private class NoLog : ILog
	{
		public bool IsDebugEnabled => false;

		public bool IsInfoEnabled => false;

		public bool IsWarnEnabled => false;

		public bool IsErrorEnabled => false;

		public bool IsFatalEnabled => false;

		public void Debug(object message)
		{
		}

		public void Debug(object message, Exception exception)
		{
		}

		public void DebugFormat(string format, params object[] args)
		{
		}

		public void DebugFormat(string format, object arg0)
		{
		}

		public void DebugFormat(string format, object arg0, object arg1)
		{
		}

		public void DebugFormat(string format, object arg0, object arg1, object arg2)
		{
		}

		public void DebugFormat(IFormatProvider provider, string format, params object[] args)
		{
		}

		public void Info(object message)
		{
		}

		public void Info(object message, Exception exception)
		{
		}

		public void InfoFormat(string format, params object[] args)
		{
		}

		public void InfoFormat(string format, object arg0)
		{
		}

		public void InfoFormat(string format, object arg0, object arg1)
		{
		}

		public void InfoFormat(string format, object arg0, object arg1, object arg2)
		{
		}

		public void InfoFormat(IFormatProvider provider, string format, params object[] args)
		{
		}

		public void Warn(object message)
		{
		}

		public void Warn(object message, Exception exception)
		{
		}

		public void WarnFormat(string format, params object[] args)
		{
		}

		public void WarnFormat(string format, object arg0)
		{
		}

		public void WarnFormat(string format, object arg0, object arg1)
		{
		}

		public void WarnFormat(string format, object arg0, object arg1, object arg2)
		{
		}

		public void WarnFormat(IFormatProvider provider, string format, params object[] args)
		{
		}

		public void Error(object message)
		{
		}

		public void Error(object message, Exception exception)
		{
		}

		public void ErrorFormat(string format, params object[] args)
		{
		}

		public void ErrorFormat(string format, object arg0)
		{
		}

		public void ErrorFormat(string format, object arg0, object arg1)
		{
		}

		public void ErrorFormat(string format, object arg0, object arg1, object arg2)
		{
		}

		public void ErrorFormat(IFormatProvider provider, string format, params object[] args)
		{
		}

		public void Fatal(object message)
		{
		}

		public void Fatal(object message, Exception exception)
		{
		}

		public void FatalFormat(string format, params object[] args)
		{
		}

		public void FatalFormat(string format, object arg0)
		{
		}

		public void FatalFormat(string format, object arg0, object arg1)
		{
		}

		public void FatalFormat(string format, object arg0, object arg1, object arg2)
		{
		}

		public void FatalFormat(IFormatProvider provider, string format, params object[] args)
		{
		}
	}

	private class Log4NetLogger : ILog
	{
		private readonly log4net.ILog rootLogger;

		private readonly Type loggingType;

		private readonly log4net.Core.ILogger logger;

		public bool IsDebugEnabled => rootLogger.IsDebugEnabled;

		public bool IsInfoEnabled => rootLogger.IsInfoEnabled;

		public bool IsWarnEnabled => rootLogger.IsWarnEnabled;

		public bool IsErrorEnabled => rootLogger.IsFatalEnabled;

		public bool IsFatalEnabled => rootLogger.IsFatalEnabled;

		public Log4NetLogger(Type type)
		{
			loggingType = type;
			rootLogger = LogManager.GetLogger(loggingType);
			logger = ((log4net.Core.ILoggerWrapper)rootLogger).Logger;
		}

		public void Debug(object message)
		{
			if (IsDebugEnabled)
			{
				logger.Log(loggingType, Level.Debug, message, (Exception)null);
			}
		}

		public void Debug(object message, Exception exception)
		{
			if (IsDebugEnabled)
			{
				logger.Log(loggingType, Level.Debug, message, exception);
			}
		}

		public void DebugFormat(string format, params object[] args)
		{
			if (IsDebugEnabled)
			{
				logger.Log(loggingType, Level.Debug, (object)string.Format(CultureInfo.InvariantCulture, format, args), (Exception)null);
			}
		}

		public void DebugFormat(string format, object arg0)
		{
			if (IsDebugEnabled)
			{
				logger.Log(loggingType, Level.Debug, (object)string.Format(CultureInfo.InvariantCulture, format, new object[1] { arg0 }), (Exception)null);
			}
		}

		public void DebugFormat(string format, object arg0, object arg1)
		{
			if (IsDebugEnabled)
			{
				logger.Log(loggingType, Level.Debug, (object)string.Format(CultureInfo.InvariantCulture, format, new object[2] { arg0, arg1 }), (Exception)null);
			}
		}

		public void DebugFormat(string format, object arg0, object arg1, object arg2)
		{
			if (IsDebugEnabled)
			{
				logger.Log(loggingType, Level.Debug, (object)string.Format(CultureInfo.InvariantCulture, format, new object[3] { arg0, arg1, arg2 }), (Exception)null);
			}
		}

		public void DebugFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (IsDebugEnabled)
			{
				logger.Log(loggingType, Level.Debug, (object)string.Format(provider, format, args), (Exception)null);
			}
		}

		public void Info(object message)
		{
			if (IsInfoEnabled)
			{
				logger.Log(loggingType, Level.Info, message, (Exception)null);
			}
		}

		public void Info(object message, Exception exception)
		{
			if (IsInfoEnabled)
			{
				logger.Log(loggingType, Level.Info, message, exception);
			}
		}

		public void InfoFormat(string format, params object[] args)
		{
			if (IsInfoEnabled)
			{
				logger.Log(loggingType, Level.Info, (object)string.Format(CultureInfo.InvariantCulture, format, args), (Exception)null);
			}
		}

		public void InfoFormat(string format, object arg0)
		{
			if (IsInfoEnabled)
			{
				logger.Log(loggingType, Level.Info, (object)string.Format(CultureInfo.InvariantCulture, format, new object[1] { arg0 }), (Exception)null);
			}
		}

		public void InfoFormat(string format, object arg0, object arg1)
		{
			if (IsInfoEnabled)
			{
				logger.Log(loggingType, Level.Info, (object)string.Format(CultureInfo.InvariantCulture, format, new object[2] { arg0, arg1 }), (Exception)null);
			}
		}

		public void InfoFormat(string format, object arg0, object arg1, object arg2)
		{
			if (IsInfoEnabled)
			{
				logger.Log(loggingType, Level.Info, (object)string.Format(CultureInfo.InvariantCulture, format, new object[3] { arg0, arg1, arg2 }), (Exception)null);
			}
		}

		public void InfoFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (IsInfoEnabled)
			{
				logger.Log(loggingType, Level.Info, (object)string.Format(provider, format, args), (Exception)null);
			}
		}

		public void Warn(object message)
		{
			if (IsWarnEnabled)
			{
				logger.Log(loggingType, Level.Warn, message, (Exception)null);
			}
		}

		public void Warn(object message, Exception exception)
		{
			if (IsWarnEnabled)
			{
				logger.Log(loggingType, Level.Warn, message, exception);
			}
		}

		public void WarnFormat(string format, params object[] args)
		{
			if (IsWarnEnabled)
			{
				logger.Log(loggingType, Level.Warn, (object)string.Format(CultureInfo.InvariantCulture, format, args), (Exception)null);
			}
		}

		public void WarnFormat(string format, object arg0)
		{
			if (IsWarnEnabled)
			{
				logger.Log(loggingType, Level.Warn, (object)string.Format(CultureInfo.InvariantCulture, format, new object[1] { arg0 }), (Exception)null);
			}
		}

		public void WarnFormat(string format, object arg0, object arg1)
		{
			if (IsWarnEnabled)
			{
				logger.Log(loggingType, Level.Warn, (object)string.Format(CultureInfo.InvariantCulture, format, new object[2] { arg0, arg1 }), (Exception)null);
			}
		}

		public void WarnFormat(string format, object arg0, object arg1, object arg2)
		{
			if (IsWarnEnabled)
			{
				logger.Log(loggingType, Level.Warn, (object)string.Format(CultureInfo.InvariantCulture, format, new object[3] { arg0, arg1, arg2 }), (Exception)null);
			}
		}

		public void WarnFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (IsWarnEnabled)
			{
				logger.Log(loggingType, Level.Warn, (object)string.Format(provider, format, args), (Exception)null);
			}
		}

		public void Error(object message)
		{
			logger.Log(loggingType, Level.Error, message, (Exception)null);
		}

		public void Error(object message, Exception exception)
		{
			logger.Log(loggingType, Level.Error, message, exception);
		}

		public void ErrorFormat(string format, params object[] args)
		{
			logger.Log(loggingType, Level.Error, (object)string.Format(CultureInfo.InvariantCulture, format, args), (Exception)null);
		}

		public void ErrorFormat(string format, object arg0)
		{
			logger.Log(loggingType, Level.Error, (object)string.Format(CultureInfo.InvariantCulture, format, new object[1] { arg0 }), (Exception)null);
		}

		public void ErrorFormat(string format, object arg0, object arg1)
		{
			logger.Log(loggingType, Level.Error, (object)string.Format(CultureInfo.InvariantCulture, format, new object[2] { arg0, arg1 }), (Exception)null);
		}

		public void ErrorFormat(string format, object arg0, object arg1, object arg2)
		{
			logger.Log(loggingType, Level.Error, (object)string.Format(CultureInfo.InvariantCulture, format, new object[3] { arg0, arg1, arg2 }), (Exception)null);
		}

		public void ErrorFormat(IFormatProvider provider, string format, params object[] args)
		{
			logger.Log(loggingType, Level.Error, (object)string.Format(provider, format, args), (Exception)null);
		}

		public void Fatal(object message)
		{
			logger.Log(loggingType, Level.Fatal, message, (Exception)null);
		}

		public void Fatal(object message, Exception exception)
		{
			logger.Log(loggingType, Level.Fatal, message, exception);
		}

		public void FatalFormat(string format, params object[] args)
		{
			logger.Log(loggingType, Level.Fatal, (object)string.Format(CultureInfo.InvariantCulture, format, args), (Exception)null);
		}

		public void FatalFormat(string format, object arg0)
		{
			logger.Log(loggingType, Level.Fatal, (object)string.Format(CultureInfo.InvariantCulture, format, new object[1] { arg0 }), (Exception)null);
		}

		public void FatalFormat(string format, object arg0, object arg1)
		{
			logger.Log(loggingType, Level.Fatal, (object)string.Format(CultureInfo.InvariantCulture, format, new object[2] { arg0, arg1 }), (Exception)null);
		}

		public void FatalFormat(string format, object arg0, object arg1, object arg2)
		{
			logger.Log(loggingType, Level.Fatal, (object)string.Format(CultureInfo.InvariantCulture, format, new object[3] { arg0, arg1, arg2 }), (Exception)null);
		}

		public void FatalFormat(IFormatProvider provider, string format, params object[] args)
		{
			logger.Log(loggingType, Level.Fatal, (object)string.Format(provider, format, args), (Exception)null);
		}
	}

	private static readonly bool loggingIsOff;

	static Logger()
	{
		loggingIsOff = true;
		try
		{
			Assembly assembly = Assembly.Load("log4net");
			MethodInfo method = assembly.GetType("log4net.Config.XmlConfigurator").GetMethod("Configure", new Type[0]);
			method.Invoke(null, null);
			loggingIsOff = false;
		}
		catch
		{
		}
	}

	public static ILog CreateLog()
	{
		StackFrame stackFrame = new StackFrame(1, needFileInfo: false);
		Type declaringType = stackFrame.GetMethod().DeclaringType;
		if (!loggingIsOff)
		{
			return new Log4NetLogger(declaringType);
		}
		return new NoLog();
	}
}
