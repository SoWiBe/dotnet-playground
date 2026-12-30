using Xunit;

namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public class NextPriceTests
{
    [Theory]
    [InlineData(200, 3)]
    public void FindNextPrice_SuccessTest(int budget, int expectedIndex)
    {
        // arrange
        var arr = new int[] { 100, 200, 200, 300, 500 };
        // act
        var actual = NextPrice.FindNextPrice(arr, budget);
        // assert
        Assert.Equal(expectedIndex, actual);
    }
    
    [Theory]
    [InlineData(300, 3)]
    public void FindNextPrice_Success1Test(int budget, int expectedIndex)
    {
        // arrange
        var arr = new int[] { 100, 200, 300 };
        // act
        var actual = NextPrice.FindNextPrice(arr, budget);
        // assert
        Assert.Equal(expectedIndex, actual);
    }
    
    [Theory]
    [InlineData(50, 0)]
    public void FindNextPrice_Success2Test(int budget, int expectedIndex)
    {
        // arrange
        var arr = new int[] { 100, 200, 300 };
        // act
        var actual = NextPrice.FindNextPrice(arr, budget);
        // assert
        Assert.Equal(expectedIndex, actual);
    }
    
    [Theory]
    [InlineData(200, 3)]
    public void FindNextPrice_Success3Test(int budget, int expectedIndex)
    {
        // arrange
        var arr = new int[] { 200, 200, 200 };
        // act
        var actual = NextPrice.FindNextPrice(arr, budget);
        // assert
        Assert.Equal(expectedIndex, actual);
    }
    
    [Theory]
    [InlineData(100, 0)]
    public void FindNextPrice_Success4Test(int budget, int expectedIndex)
    {
        // arrange
        var arr = Array.Empty<int>();
        // act
        var actual = NextPrice.FindNextPrice(arr, budget);
        // assert
        Assert.Equal(expectedIndex, actual);
    }
}