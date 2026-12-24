namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public class Tariff
{
    public static int FindPrice(int[] prices, int minPrice)
    {
        var left = 0;
        var right = prices.Length - 1;

        while (left != right)
        {
            var middle = left + (right - left) / 2;
            
            if (prices[middle] >= minPrice)
                return prices[middle];

            if (prices[middle] < minPrice)
            {
                left = middle + 1;
            }
            else
            {
                right = middle - 1;
            }
        }

        return -1;
    }
}