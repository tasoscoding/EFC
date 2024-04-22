namespace EFC.Services;

public class Logger
{
	private static Logger? instance;

	private Logger() {}

	private static Logger Instance
	{
		get
		{
			instance ??= new Logger();
			return instance;
		}
	}

	public delegate void LoggingFunction(string message);
	private LoggingFunction? logging_func;

	public static void SetLoggingFunction(LoggingFunction logging_func)
	{
		Instance.logging_func = logging_func;
	}

	public static void Log(string message)
	{
		Instance.CallLoggingFunc(message);
	}

	private void CallLoggingFunc(string message)
	{
        logging_func?.Invoke(message);
    }
}
