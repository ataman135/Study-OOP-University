using Study.LabWork1.Features.Task3;
using Study.LabWork1.Features.Task2;
using Study.LabWork1.Features.Task1;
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
    public void RunTask1()
    {
        Console.WriteLine("Введите числитель: ");
        int numerator = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите знаменатель: ");
        int denomirator = int.Parse(Console.ReadLine());

        var rationalNumber = new RationalNumber(numerator, denomirator);
        Console.WriteLine($"Число: {rationalNumber}");
    }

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
    public void RunTask3()
    {
        TreeNode child1 = new TreeNode("B");
        TreeNode child2 = new TreeNode("C");
        TreeNode child3 = new TreeNode("D");

        TreeNode root = new TreeNode("A", new List<TreeNode>{child1, child2, child3});

        TreeNode grandchild1 = new TreeNode("AA");
        TreeNode grandchild12 = new TreeNode("AB");
        TreeNode grandchild2 = new TreeNode("BB");
        TreeNode grandchild3 = new TreeNode("CC");

        child1.AddChild(grandchild1);
        child1.AddChild(grandchild12);
        child2.AddChild(grandchild2);
        child3.AddChild(grandchild3);

        root.PrintSubtree();
    }
}
