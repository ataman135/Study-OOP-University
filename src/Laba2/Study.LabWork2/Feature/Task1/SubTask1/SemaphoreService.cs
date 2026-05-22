using System.Diagnostics;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;

namespace Study.LabWork2.Feature.Task1.SubTask1;

/// <summary>
/// Версия 3. Использует Semaphore для синхронизации
/// </summary>
public sealed class SemaphoreService : IPrimeCounter
{
    private readonly Semaphore _semaphore = new Semaphore(4, 4);
    private int _primeCount = 0;
    private List<int> _foundPrimes;


    public PrimeCountResultDto CountPrimes(int start, int end, int threadCount)
    {
        _primeCount = 0;
        _foundPrimes = new List<int>();

        var stopWatch = Stopwatch.StartNew();

        var ranges = PrimeNumberHandler.SplitRange(start, end, threadCount);
        var threads = new List<Thread>();

        for (int i = 0; i < threadCount; i++)
        {
            int threadNumber = i + 1;
            var range = ranges[i];
            var thread = new Thread(() => Work(threadNumber, range.start, range.end));

            thread.Start();
            threads.Add(thread);
        }

        foreach (var t in threads) t.Join();

        stopWatch.Stop();

        return new PrimeCountResultDto
        {
            PrimeCount = _primeCount,
            ExecutionTime = stopWatch.Elapsed,
            ThreadCount = threadCount,
            SynchronizationType = GetVersionName(),
            FoundPrimes = _foundPrimes,
        };
    }

    private void Work(int threadNumber, int start, int end)
    {
        for (int num = start; num < end; num++)
        {
            _semaphore.WaitOne();
            try
            {
                Console.WriteLine($"Поток {threadNumber}: обрабатывает число {num}");
            }
            finally {
            _semaphore.Release();
            }

            if (PrimeNumberHandler.IsPrime(num))
            {
                _semaphore.WaitOne();
                try
                {
                    _primeCount++;
                    _foundPrimes.Add(num);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Поток {threadNumber}: Нашел простое число {num}");
                    Console.ResetColor();
                }
                finally
                {
                    _semaphore.Release();
                }
            }
        }
    }
    public string GetVersionName() => "Semaphore Service";
}
