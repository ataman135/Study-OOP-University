using System.Diagnostics;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask2;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask2.DtoModels;

namespace Study.LabWork2.Feature.Task1.SubTask2;

/// <summary>
/// Определяет реализацию для процессора наборов чисел
/// </summary>
public sealed class NumberSetProcessor : INumberSetProcessor
{
    private Semaphore _semaphore;
    private readonly Mutex _mutex = new Mutex();
    private readonly object _locker = new object();

    private readonly List<ResultEntryDto> _results = new List<ResultEntryDto>();
    private int _totalSum = 0;
    private List<int[]> _numberSets;
    private ProcessingResultDto _result;
    private bool _isProcessed = false;

    public NumberSetProcessor(int n = 3)
    {
        _numberSets = NumberSetLoader.Load();
        _semaphore = new Semaphore(n, n);
    }

    public ProcessingResultDto GetResult()
    {
        if (!_isProcessed)
        {
            Console.WriteLine("Результат не получен!");
            return null;
        }
        return _result;

    }

    public void Process()
    {
        _results.Clear();
        _totalSum = 0;

        var stopwatch = Stopwatch.StartNew();

        var threads = new List<Thread>();

        for (int i = 0; i < _numberSets.Count; i++)
        {
            int setNumber = i + 1;
            int[] numbers = _numberSets[i];

            var thread = new Thread(() => Work(setNumber, numbers));
            thread.Start();
            threads.Add(thread);
        }

        foreach (var thread in threads)
        {
            thread.Join();
        }

        stopwatch.Stop();

        _result = new ProcessingResultDto
        {
            Results = _results,
            TotalSum = _totalSum,
            ExecutionTime = stopwatch.Elapsed,
            ProcessedSetsCount = _numberSets.Count,
        };

        _isProcessed = true;
    }

    private void Work(int setNumber, int[] numbers)
    {
        _semaphore.WaitOne();

        try
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            int sum = numbers.Sum();
            lock (_locker)
            {
                _results.Add(new ResultEntryDto
                {
                    SetNumber = setNumber,
                    Sum = sum,
                    ThreadId = threadId
                });
            }

            _mutex.WaitOne();
            try
            {
                _totalSum += sum;
            }
            finally
            {
                _mutex.ReleaseMutex();
            }

            Console.WriteLine($"Поток {threadId}: обработал набор #{setNumber}, сумма = {sum}");
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
