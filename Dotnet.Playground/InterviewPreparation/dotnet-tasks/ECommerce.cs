using System.Collections.Concurrent;

namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public record Reserve(string Sku, int Count);

public class ECommerce
{
    private readonly ConcurrentDictionary<string, int> _concurrentDictionary = new ConcurrentDictionary<string, int>();
    
    public async Task<ConcurrentDictionary<string, int>> SortReserve(List<Reserve> reserves, CancellationToken ctn)
    {
        _concurrentDictionary.Clear();
        
        await Parallel.ForEachAsync(reserves, new ParallelOptions() { MaxDegreeOfParallelism = 3 }, (reserve, _) =>
        {
            if (!_concurrentDictionary.TryAdd(reserve.Sku, 1)) _concurrentDictionary[reserve.Sku]++;
            return ValueTask.CompletedTask;
        });

        return _concurrentDictionary;
    }
}

public interface IClient
{
    Task<Response> Send(long id, CancellationToken cancellationToken);
}

public record Request(long[] Ids);

public record Response(int StatusCode, string ErrorMessage);

public class NotifyService(IClient client)
{
    public async Task<ConcurrentBag<Response>> Notify(Request request, CancellationToken cancellationToken)
    {
        ConcurrentBag<Response> _responses = [];
        await Parallel.ForEachAsync(request.Ids, new ParallelOptions() { MaxDegreeOfParallelism = 5 }, async (id, ctn) =>
        {
            try
            {
                var response = await client.Send(id, ctn);
                _responses.Add(response);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _responses.Add(new Response(500, ex.Message));
            }
        });

        return _responses;
    }
}