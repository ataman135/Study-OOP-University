using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;
using Study.LabWork2.Feature.Task2;

namespace Study.LabWork2;

public static class Program
{
    public static void Main()
    {
        // todo: какая-то обертка для вызова классов заданий
        var servers = new[]
        {
            new ServerConfigDto { Name = "Posts", Url = "https://jsonplaceholder.typicode.com/posts/1" },
            new ServerConfigDto { Name = "Users", Url = "https://jsonplaceholder.typicode.com/users/1" },
            new ServerConfigDto { Name = "Todos", Url = "https://jsonplaceholder.typicode.com/todos/1" }
        };

        var syncApp = new SynchronousServerRequestApp();
        var syncResult = syncApp.ExecuteRequests<object>(servers);

        var asyncApp = new AsynchronousServerRequestApp();
        var asyncResult = asyncApp.ExecuteRequests<object>(servers);

        Console.WriteLine($"Версия сервера: {syncResult.Version}\n" +
            $"Успешных запросов: {syncResult.SuccessfulRequests}\n" +
            $"Проваленных запросов: {syncResult.FailedRequests}\n" +
            $"Врмея выполнения: {syncResult.TotalExecutionTime.Microseconds} мс\n");

        Console.WriteLine($"Версия сервера: {asyncResult.Version}\n" +
            $"Успешных запросов: {asyncResult.SuccessfulRequests}\n" +
            $"Проваленных запросов: {asyncResult.FailedRequests}\n" +
            $"Врмея выполнения: {asyncResult.TotalExecutionTime.Microseconds} мс\n");
    }
}
