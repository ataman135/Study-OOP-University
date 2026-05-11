using System;
using System.Collections.Generic;
using System.Text;

namespace Study.LabWork1.Features.Task2
{
    public class FileLogger : Logger
    {
        private readonly string filePath;

        public FileLogger(string filePath) => this.filePath = filePath;

        public void Log(string message) => WriteToFile("INFO", message);
        public void LogWarning(string message) => WriteToFile("WARNING", message);
        public void LogError(string message) => WriteToFile("ERROR", message);

        private void WriteToFile(string level, string message)
        {
            File.AppendAllText(filePath, $"{level} | {message}\n");
        }
    }
}
