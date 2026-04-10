using System;
using System.Collections.Generic;
using System.Text;

namespace Study.LabWork1.Features.Task2
{
    public interface Logger
    {
        void Log(string message);
        void LogWarning(string message);
        void LogError(string message);
    }
}
