using Grpc.Core;
using Grpc.Net.Client;
using ClientStreaming;
using ServerStreaming;
using BidirectionalStreaming;
using Greet;
public class Program
{
    static string url = "http://localhost:5282";
    public static async Task Main()
    {
        using var channel = GrpcChannel.ForAddress(url);
        //  await Greeting(channel);
        //  await ServerStream(channel);
        //  await ClientStream(channel);
        //  await BidirectionStream(channel);
    }
    static async Task<string> Greeting(GrpcChannel channel)
    {
        var client = new Greeter.GreeterClient(channel);
        var clientCall = client.SayHello(new HelloRequest(){Name="Mohamed"});
       return $"Server Replied : [{clientCall.Message}]";
    }

    static async Task BidirectionStream(GrpcChannel channel)
    {
        var client = new Chat.ChatClient(channel);
        var clientCall = client.SendMessage();
        while (true)
        {
            System.Console.WriteLine("please type message");
            string message = Console.ReadLine();
            if (string.IsNullOrEmpty(message))
                break;

            await clientCall.RequestStream.WriteAsync(new() { Sender = "Console_Client", Msg = message });
            await clientCall.ResponseStream.MoveNext();
            var serverMsg = clientCall.ResponseStream.Current;
            Console.WriteLine($"Sender: [{serverMsg.Sender}], Sent message: [{serverMsg.Msg}]");
        }
        clientCall.Dispose();
    }
    static async Task<SnedRandomNumberResponse> ClientStream(GrpcChannel channel)
    {
        var client = new ClientStreaming.RandomNumber.RandomNumberClient(channel);
        var random = new Random(42);
        int count = 10, min = 1, max = 100;
        var clientCall = client.SendRandomNumer();
        var requestStream = clientCall.RequestStream;
        while (count-- > 0)
        {
            await requestStream.WriteAsync(new SnedRandomNumberRequest() { Val = random.Next(min, max) });
            await Task.Delay(1000);
        }
        await requestStream.CompleteAsync();
        var ServerResponse = await clientCall.ResponseAsync;
        return ServerResponse;
    }

    static async Task ServerStream(GrpcChannel channel)
    {
        var client = new ServerStreaming.RandomNumber.RandomNumberClient(channel);
        int count = 10, min = 1, max = 100;
        var responspe = client.GetRandomNumber(new GetRandomNumberRequest()
        { Min = min, Max = max, Count = count });

        await foreach (var num in responspe.ResponseStream.ReadAllAsync())
        {
            Console.WriteLine($"Read Value {num}");
        }
    }
}