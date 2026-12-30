using Xunit;

namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public class NextJobTests
{
    [Theory]
    [InlineData(35, 3)]
    [InlineData(66, 5)]
    [InlineData(23, 2)]
    [InlineData(10, 0)]
    public void FindNextJobs_SuccessTest(int requestedTime, int expectedTime)
    {
        // arrange
        var arr = new int[] { 11, 22, 33, 44, 55 };
        // act
        var actual = NextJob.FindNextJob(arr, requestedTime);
        // assert
        Assert.Equal(expectedTime, actual);
    }
    
    [Theory]
    [InlineData(20, 1)]
    public void FindNextJobs_CheckTest(int requestedTime, int expectedTime)
    {
        // arrange
        var arr = new int[] { 10, 20, 20, 20, 40 };
        // act
        var actual = NextJob.FindNextJob(arr, requestedTime);
        // assert
        Assert.Equal(expectedTime, actual);
    }
    
    [Theory]
    [InlineData(20, 0)]
    public void FindNextJobs_CheckZeroTest(int requestedTime, int expectedTime)
    {
        // arrange
        var arr = new int[] { 20 };
        // act
        var actual = NextJob.FindNextJob(arr, requestedTime);
        // assert
        Assert.Equal(expectedTime, actual);
    }
    
    [Theory]
    [InlineData(20, 0)]
    public void FindNextJobs_SameTest(int requestedTime, int expectedTime)
    {
        // arrange
        var arr = new int[] { 20, 20, 20 };
        // act
        var actual = NextJob.FindNextJob(arr, requestedTime);
        // assert
        Assert.Equal(expectedTime, actual);
    }
    
    [Theory]
    [InlineData(20, 0)]
    public void FindNextJobs_EmptyTest(int requestedTime, int expectedTime)
    {
        // arrange
        var arr = Array.Empty<int>();
        // act
        var actual = NextJob.FindNextJob(arr, requestedTime);
        // assert
        Assert.Equal(expectedTime, actual);
    }
}