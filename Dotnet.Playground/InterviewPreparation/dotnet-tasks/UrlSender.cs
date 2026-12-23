namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public interface IUrlClient
{
    Task<bool> SendAsync(string url, CancellationToken cancellationToken);
}

public record ResponseUrl(int SuccessCounter);

public class UrlSender(IUrlClient client)
{
    public async Task<ResponseUrl> PrepareRequests(string[] urls, CancellationToken ctn)
    {
        if (urls.Length == 0) return new ResponseUrl(0);
        
        var semaphoreSlim = new SemaphoreSlim(5, 5);
        var successCounter = 0;

        var tasks = new List<Task<bool>>();
        try
        {
            foreach (var url in urls)
            {
                await semaphoreSlim.WaitAsync(ctn);
                try
                {
                    tasks.Add(client.SendAsync(url, ctn));
                }
                catch (OperationCanceledException) when (ctn.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // logger
                }
                finally
                {
                    semaphoreSlim.Release();
                }
            }

            var result = await Task.WhenAll(tasks);
            return new ResponseUrl(result.Count(r => r));
        }
        catch (Exception ex) when (ex is not OperationCanceledException) 
        {
            // cancellation точно ли сработает? и если сработает то как? 
        }

        return new ResponseUrl(successCounter);
    }
}