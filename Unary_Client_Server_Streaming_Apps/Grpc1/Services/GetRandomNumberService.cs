using System;
using Grpc.Core;
using ServerStreaming;
namespace Grpc1;

public class GetRandomNumberService : ServerStreaming.RandomNumber.RandomNumberBase
{
    public override async Task GetRandomNumber(GetRandomNumberRequest request,
    IServerStreamWriter<GetRandomMessageResponse> responseStream,
    ServerCallContext context)
    {
        var random = new Random(42);
        int count = request.Count, min = request.Min, max = request.Max;
        while (count-- > 0)
        {
            try
            {
                var val = random.Next(min, max);
                await responseStream.WriteAsync(new GetRandomMessageResponse() { Value = val }, context.CancellationToken);
                System.Console.WriteLine($"Sever Sending value {val}");
                await Task.Delay(1000, context.CancellationToken);
            }
            catch (Exception ex)
            {
            Console.WriteLine("Connection Error,  "+ ex.Message);
            }
        }
    }

}
