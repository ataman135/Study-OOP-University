using Study.LabWork2.Abstractions.Feature.Task1.SubTask2;
using Study.LabWork2.Feature.Task1.SubTask2;

namespace Study.LabWork2;

public static class Program
{
    public static void Main()
    {
        // todo: какая-то обертка для вызова классов заданий

        INumberSetProcessor processor = new NumberSetProcessor(5);
        processor.Process();

        var result = processor.GetResult();

        foreach (var i in result.Results)
        {
            Console.WriteLine(i.ToString());
        }

        Console.WriteLine($"ОБЩИЙ ИТОГ ПО ВСЕМ {result.ProcessedSetsCount} НАБОРАМ: {result.TotalSum}");
        Console.WriteLine($"ВРЕМЯ ВЫПОЛНЕНИЯ: {result.ExecutionTime.TotalMilliseconds:F0} мс");
    }
}
