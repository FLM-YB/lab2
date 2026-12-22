using System;
using System.IO;

namespace _2laaaabaaa.patterns
{
    public interface ILogFormatter { string Format(string message); }
    public class PlainTextFormatter : ILogFormatter { public string Format(string m) => m; }
    public class JsonFormatter : ILogFormatter { public string Format(string m) => $"{{ \"level\": \"INFO\", \"message\": \"{m}\" }}"; }

    public abstract class Logger
    {
        protected ILogFormatter _formatter;
        protected Logger(ILogFormatter formatter) => _formatter = formatter;
        public abstract string Log(string message);
    }

    public class ConsoleLogger : Logger
    {
        public ConsoleLogger(ILogFormatter f) : base(f) { }
        public override string Log(string message) => $"[Консоль] {_formatter.Format(message)}";
    }

    public class FileLogger : Logger
    {
        public FileLogger(ILogFormatter f) : base(f) { }
        public override string Log(string message)
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "lab_log.txt");
            string formatted = _formatter.Format(message);
            File.AppendAllText(path, formatted + Environment.NewLine);
            return $"[Файл] Записано в {path}:\n{formatted}";
        }
    }
}