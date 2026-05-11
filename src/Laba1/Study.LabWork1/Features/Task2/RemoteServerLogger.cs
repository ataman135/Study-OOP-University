using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text;

namespace Study.LabWork1.Features.Task2
{
    public class RemoteServerLogger : Logger
    {
        private readonly string serverUrl;

        public RemoteServerLogger(string serverUrl) => this.serverUrl = serverUrl;

        public void Log(string message) => SendMessage("INFO", message);
        public void LogWarning(string message) => SendMessage("WARNING", message);
        public void LogError(string message) => SendMessage("ERROR", message);

        private async Task SendMessage(string level, string message)
        {
            // Типо отправка на сервер
            Console.WriteLine($"[Сервер] - {level} | {message}");
        }
    }
}
