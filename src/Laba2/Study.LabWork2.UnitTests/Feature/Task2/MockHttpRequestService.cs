using System.Text.Json;
using Study.LabWork2.Abstractions.Feature.Task2;

namespace Study.LabWork2.UnitTests;

public class MockHttpRequestService : IRequestService
{
    private readonly Dictionary<string, string> _responses = new();
    private readonly Dictionary<string, Exception> _errors = new();

    public void SetupSuccessResponse(string url, object responseData)
    {
        _responses[url] = JsonSerializer.Serialize(responseData);
    }

    public void SetupError(string url, Exception exception)
    {
        _errors[url] = exception;
    }

    public string FetchData(string url)
    {
        if (_errors.TryGetValue(url, out var ex))
            throw ex;

        if (_responses.TryGetValue(url, out var response))
            return response;

        return "{}";
    }

    public async Task<string> FetchDataAsync(string url, CancellationToken cancellationToken = default)
    {
        await Task.Delay(1, cancellationToken);

        if (_errors.TryGetValue(url, out var ex))
            throw ex;

        if (_responses.TryGetValue(url, out var response))
            return response;

        return "{}";
    }
}

