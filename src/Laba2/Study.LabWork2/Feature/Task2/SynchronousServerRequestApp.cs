using System.Diagnostics;
using System.Text.Json;
using Study.LabWork2.Abstractions.Feature.Task2;
using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;

namespace Study.LabWork2.Feature.Task2;

/// <summary>
/// Синхронная версия приложения (без использования async/await)
/// </summary>
public sealed class SynchronousServerRequestApp : IServerRequestApp
{
    private readonly IRequestService _requestService;

    public SynchronousServerRequestApp()
    {
        _requestService = new HttpRequestService();
    }

    public SynchronousServerRequestApp(IRequestService httpRequestService)
    {
        _requestService = httpRequestService;
    }

    public ExecutionResultDto<TResponse> ExecuteRequests<TResponse>(ServerConfigDto[] servers)
    {
        if (servers == null || servers.Length == 0)
        {
            throw new ArgumentException("The server list cannot be empty!");
        }

        var stopwatch = Stopwatch.StartNew();
        var responses = new List<TResponse>();
        int successfull = 0;
        int failed = 0;

        Console.WriteLine("Synchronous server operation");
        foreach (var s in servers)
        {
            try
            {
                if (!s.IsValid())
                {
                    throw new ArgumentException($"Server is not valid: {s.Name}");
                }

                var response = JsonSerializer.Deserialize<TResponse>(_requestService.FetchData(s.Url));

                if (response != null)
                {
                    Console.WriteLine($"Request to {s.Url} was successfull\nAnswer:{response}");
                    responses.Add(response);
                    successfull++;
                }
                else
                {
                    Console.WriteLine($"Request to {s.Url} was failed");
                    failed++;
                }
            }
            catch (Exception ex)
            {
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

    public string GetVersion() => "Synchronous";
}
