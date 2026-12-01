using System;

namespace SingletonLib
{
    public sealed class Logger
    {
        private static Logger _instance;
        private static readonly object _sync = new object();

        private readonly DocumentSaver _saver;   // посилання на клас, який використовується
        public const string LogFileName = "actions.log";

        public event Action<string> LineLogged;

        private Logger()
        {
            _saver = DocumentSaver.GetInstance();
        }

        public static Logger GetInstance()
        {
            if (_instance == null)
            {
                lock (_sync)
                {
                    if (_instance == null)
                        _instance = new Logger();
                }
            }
            return _instance;
        }

        public void Log(string source, string message)
        {
            string line = string.Format("{0:yyyy-MM-dd HH:mm:ss} | {1,-12} | {2}",
                DateTime.Now, source, message);
            _saver.AppendLine(LogFileName, line);
            LineLogged?.Invoke(line);
        }

        public string ReadLog()
        {
            return _saver.LoadDocument(LogFileName);
        }

        public void Clear()
        {
            _saver.SaveDocument(LogFileName, string.Empty);
        }
    }
}