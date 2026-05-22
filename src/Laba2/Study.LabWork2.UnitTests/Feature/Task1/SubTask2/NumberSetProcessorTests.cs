using Study.LabWork2.Feature.Task1.SubTask2;

namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask2;

[TestFixture]
public sealed class NumberSetProcessorTests
{
    [Test]
    public void Process_ShouldProcessAll15Sets()
    {
        var processor = new NumberSetProcessor(n: 3);

        processor.Process();
        var result = processor.GetResult();

        Assert.That(result.ProcessedSetsCount, Is.EqualTo(15));
        Assert.That(result.Results.Count, Is.EqualTo(15));
    }


    [Test]
    public void Process_ShouldCalculateCorrectTotalSum()
    {
        // Arrange
        var processor = new NumberSetProcessor(n: 3);

        // Act
        processor.Process();
        var result = processor.GetResult();

        // Assert
        var expectedSum = result.Results.Sum(r => r.Sum);
        Assert.That(result.TotalSum, Is.EqualTo(expectedSum));
    }
}
