using Xunit;

namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public class TariffTests
{
    [Fact]
    public void FindPriceByMinPrice()
    {
        // arrange
        int[] arr = [100, 200, 300, 400, 500];
        
        // act
        var actual = Tariff.FindPrice(arr, 150);
        
        // assert
        Assert.Equal(200, actual);
    }
}