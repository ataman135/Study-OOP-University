using Study.LabWork1.Features.Task2;
using Study.LabWork1.Shared.Abstractions;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1() => throw new NotImplementedException();

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2()
    {
        Logger logger1 = LoggerFactory.CreateLogger(LogType.Console);
        logger1.Log("Всё хорошо");
        logger1.LogWarning("Не всё хорошо, но пока живем");
        logger1.LogError("АААААА СМЭРТЬ!!!!");

        Logger logger2 = LoggerFactory.CreateLogger(LogType.File);
        logger2.Log("Всё хорошо - FILE");
        logger2.LogWarning("Не всё хорошо, но пока живем - FILE");
        logger2.LogError("АААААА СМЭРТЬ!!!! - FILE");

        Logger logger3 = LoggerFactory.CreateLogger(LogType.RemoteServer);
        logger3.Log("Всё хорошо - SERVER");
        logger3.LogWarning("Не всё хорошо, но пока живем - SERVER");
        logger3.LogError("АААААА СМЭРТЬ!!!! - SERVER");


    }

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3() => throw new NotImplementedException();
}
