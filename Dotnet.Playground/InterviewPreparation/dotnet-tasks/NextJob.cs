namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public static class NextJob
{
    public static int FindNextJob(
        int[] scheduledTime,
        int requestedTime)
    {
        if (scheduledTime.Length == 0) return 0;

        var bestRequestedTime = -1;
        var left = 0;
        var right = scheduledTime.Length - 1;
        
        // используем бинарный поиск, причем мы будем использовать такое условие, что >= + bestRequestedTime > scheduleTime[i]
        while (left <= right)
        {
            var middle = left + (right - left) / 2;

            if (scheduledTime[middle] >= requestedTime)
            {
                bestRequestedTime = scheduledTime[middle];
            }

            if (scheduledTime[middle] < requestedTime)
            {
                left = middle + 1;
            }

            if (scheduledTime[middle] > requestedTime)
            {
                right = middle - 1;
            }
        }

        return bestRequestedTime == -1 ? scheduledTime.Length : bestRequestedTime;
    }
}