using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;
using Study.LabWork2.Feature.Task2;

namespace Study.LabWork2.UnitTests.Feature.Task2;

[TestFixture]
public sealed class AsynchronousServerRequestAppTests
{
    [Test]
    public void ExecuteRequests_AllServersSuccess()
    {
        // Arrange
        var mockService = new MockHttpRequestService();
        mockService.SetupSuccessResponse("https://api.com/posts/1", new { id = 1, title = "Post" });
        mockService.SetupSuccessResponse("https://api.com/users/1", new { id = 1, name = "User" });

        var app = new AsynchronousServerRequestApp(mockService);
        var servers = new[]
        {
            new ServerConfigDto { Name = "Posts", Url = "https://api.com/posts/1" },
            new ServerConfigDto { Name = "Users", Url = "https://api.com/users/1" },
        };

        // Act
        var result = app.ExecuteRequests<object>(servers);

        // Assert
        Assert.That(result.SuccessfulRequests, Is.EqualTo(2));
        Assert.That(result.Responses.Count, Is.EqualTo(2));
    }

    [Test]
    public void ExecuteRequests_WithEmptyServers()
    {
        var app = new AsynchronousServerRequestApp();
        Assert.Throws<ArgumentException>(() => app.ExecuteRequests<object>(Array.Empty<ServerConfigDto>()));
    }

    [Test]
    public void GetVersion()
    {
        var app = new AsynchronousServerRequestApp();
        Assert.That(app.GetVersion(), Is.EqualTo("Asynchronous"));
    }
}
