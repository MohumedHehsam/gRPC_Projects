using System;
using ClientStreaming;
using Grpc.Core;

namespace Grpc1;

public class SendRandomNumberService : ClientStreaming.RandomNumber.RandomNumberBase
{
    public override async Task<SnedRandomNumberResponse> SendRandomNumer(IAsyncStreamReader<SnedRandomNumberRequest> requestStream, ServerCallContext context)
    {
        int sum = 0, count = 0;
        try
        {
            await foreach (var num in requestStream.ReadAllAsync(context.CancellationToken))
            {
                System.Console.WriteLine($"Server Recieved Value {num.Val}");
                sum += num.Val;
                count++;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Connection Error, "+ ex.Message);
        }
        return new SnedRandomNumberResponse() { Sum = sum, Count = count };
    }

}
