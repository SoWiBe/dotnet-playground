using System.Buffers;

namespace Dotnet.Playground.Perfomance.Slice;

public class Perfomance
{
    public ReadOnlySpan<char> GetAreaCodeFast(ReadOnlySpan<char> phoneNumber)
    {
        return phoneNumber.Slice(0, 3);
    }

    public async Task ProcessStreamAsync(Stream stream)
    {
        byte[] buffer = ArrayPool<byte>.Shared.Rent(81920);
        try
        {
            int bytesRead;
            while ((bytesRead = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length))) > 0)
            {
                // something process with buffer
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
}