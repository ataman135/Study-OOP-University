using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Study.LabWork1.Features.Task2
{
    public class LoggerFactory
    {
        public static Logger CreateLogger(LogType logType, string? filePath = "app.log", string? serverUrl = null)
        {
            return logType switch
            {
                LogType.Console => new ConsoleLogger(),

                LogType.File => new FileLogger(filePath),

                LogType.RemoteServer => new RemoteServerLogger(serverUrl),

                _ => throw new ArgumentException($"Неизвестный способ логирования: {logType}")
            };
        }
    }
}
