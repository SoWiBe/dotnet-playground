namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public class Tariff
{
    public static int FindPrice(int[] prices, int minPrice)
    {
        var right = prices.Length - 1;
        var bestResult = prices[^1];

        for (var left = 0; left < prices.Length; left++)
        {
            var middle = left + (right - left) / 2;

            if (prices[middle] >= minPrice)
            {
                if (prices[middle] < bestResult) bestResult = prices[middle];
            }
    
            if (prices[middle] < minPrice)
            {
                left = middle + 1;
            }
            else
            {
                right = middle - 1;
            }
        }

        return bestResult;
    }
}