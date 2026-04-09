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
        var rationalNumber1 = new RationalNumber(7, 3);
        var rationalNumber2 = new RationalNumber(7, 14);
        var rationalNumber3 = new RationalNumber(-10, 5);
        var rationalNumber4 = new RationalNumber(1, 2);

        Console.WriteLine(rationalNumber1);
        Console.WriteLine(rationalNumber2);
        Console.WriteLine(rationalNumber3);
        Console.WriteLine(rationalNumber2 == rationalNumber4);
    }

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2() => throw new NotImplementedException();

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3() => throw new NotImplementedException();
}
