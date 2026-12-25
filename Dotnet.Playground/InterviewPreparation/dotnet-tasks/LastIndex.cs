namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public class LastIndex
{
    public static int FindLastIndex(int[] numbers, int target)
    {
        var bestIndex = -1;
        var left = 0;
        var right = numbers.Length - 1;

        while (left <= right)
        {
            var middle = left + (right - left) / 2;

            if (numbers[middle] == target)
            {
                bestIndex = middle;
                left = middle + 1;
            }

            if (numbers[middle] < target)
            {
                left = middle + 1;
            }

            if (numbers[middle] > target)
            {
                right = middle - 1;
            }
        }
        
        return bestIndex;
    }
}