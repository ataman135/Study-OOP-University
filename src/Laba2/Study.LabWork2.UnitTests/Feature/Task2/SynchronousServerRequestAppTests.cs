using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;
using Study.LabWork2.Feature.Task2;

namespace Study.LabWork2.UnitTests.Feature.Task2;

[TestFixture]
public sealed class SynchronousServerRequestAppTests
{
    [Test]
    public void ExecuteRequests_AllServersSuccess()
    {
        var mockService = new MockHttpRequestService();
        mockService.SetupSuccessResponse("https://api.com/posts/1", new { id = 1, title = "Post" });
        mockService.SetupSuccessResponse("https://api.com/users/1", new { id = 1, name = "User" });

        var app = new SynchronousServerRequestApp(mockService);
        var servers = new[]
        {
            new ServerConfigDto { Name = "Posts", Url = "https://api.com/posts/1" },
            new ServerConfigDto { Name = "Users", Url = "https://api.com/users/1" }
        };

        var result = app.ExecuteRequests<object>(servers);

        Assert.That(result.SuccessfulRequests, Is.EqualTo(2));
        Assert.That(result.Responses.Count, Is.EqualTo(2));
    }

    [Test]
    public void ExecuteRequests_WithEmptyServers()
    {
        var app = new SynchronousServerRequestApp();

        Assert.Throws<ArgumentException>(() => app.ExecuteRequests<object>(Array.Empty<ServerConfigDto>()));
    }

    [Test]
    public void GetVersion()
    {
        var app = new SynchronousServerRequestApp();
        Assert.That(app.GetVersion(), Is.EqualTo("Synchronous"));
    }
}
