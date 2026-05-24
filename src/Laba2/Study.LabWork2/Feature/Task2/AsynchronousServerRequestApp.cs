using System.Diagnostics;
using System.Text.Json;
using Study.LabWork2.Abstractions.Feature.Task2;
using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;

namespace Study.LabWork2.Feature.Task2;

/// <summary>
/// Асинхронная версия приложения (с использованием async/await)
/// </summary>
public sealed class AsynchronousServerRequestApp : IServerRequestApp
{
    private readonly IRequestService _requestService;

    public AsynchronousServerRequestApp()
    {
        _requestService = new HttpRequestService();
    }

    public AsynchronousServerRequestApp(IRequestService httpRequestService)
    {
        _requestService = httpRequestService;
    }

    public ExecutionResultDto<TResponse> ExecuteRequests<TResponse>(ServerConfigDto[] servers)
    {
        // Для асинхронной версии вызываем асинхронный метод
        return ExecuteRequestsAsync<TResponse>(servers).GetAwaiter().GetResult();
    }

    public string GetVersion() => "Asynchronous";

    /// <summary>
    /// Асинхронное выполнение запросов
    /// </summary>
    private async Task<ExecutionResultDto<TResponse>> ExecuteRequestsAsync<TResponse>(ServerConfigDto[] servers)
    {
        if (servers == null || servers.Length == 0)
        {
            throw new ArgumentException("The server list cannot be empty!");
        }

        var stopwatch = Stopwatch.StartNew();

        Console.WriteLine("Asynchronous server operation");
        var tasks = servers.Select(async s =>
        {
            try
            {
                if (!s.IsValid())
                {
                    throw new ArgumentException($"Server is not valid: {s.Name}");
                }

                var response = JsonSerializer.Deserialize<TResponse>(await _requestService.FetchDataAsync(s.Url));

                if (response != null)
                { 
                    return new { Success = true, Response = response, Url = s.Url };
                }
                return new { Success = false, Response = default(TResponse), Url = s.Url };
            }
            catch (Exception ex)
            {
                return new { Success = false, Response = default(TResponse), Url = s.Url };
            }
        }).ToArray();

        var results = await Task.WhenAll(tasks);

        stopwatch.Stop();

        var responses = new List<TResponse>();
        int successfull = 0;
        int failed = 0;

        foreach (var result in results)
        {
            if (result.Success && result.Response != null)
            {
                Console.WriteLine($"Request to {result.Url} was successfull\nAnswer:{result.Response}");
                responses.Add(result.Response);
                successfull++;
            }
            else
            {
                Console.WriteLine($"Request to {result.Url} was failed");
                failed++;
            }
        }

        stopwatch.Stop();
        return new ExecutionResultDto<TResponse>
        {
            Responses = responses,
            TotalExecutionTime = stopwatch.Elapsed,
            SuccessfulRequests = successfull,
            FailedRequests = failed,
            Version = GetVersion()
        };
    }
}
