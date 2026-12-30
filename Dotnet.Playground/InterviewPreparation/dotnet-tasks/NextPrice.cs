namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public static class NextPrice
{
    public static int FindNextPrice(int[] price, int budget)
    {
        var bestIndex = -1;
        var left = 0;
        var right = price.Length - 1;

        while (left <= right)
        {
            var middle = left + (right - left) / 2;

            if (price[middle] == budget)
            {
                left = middle + 1;
            }

            if (price[middle] > budget)
            {
                bestIndex = middle;
                right = middle - 1;
            }

            if (price[middle] < budget)
            {
                left = middle + 1;
            }
        }

        return bestIndex == -1 ? price.Length : bestIndex;
    }
}