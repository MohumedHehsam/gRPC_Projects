using BidirectionalStreaming;
using Grpc.Core;

public class ChatService : BidirectionalStreaming.Chat.ChatBase
{
    public override async Task SendMessage(IAsyncStreamReader<Message> requestStream, IServerStreamWriter<Message> responseStream, ServerCallContext context)
    {
        try
        {
            await foreach (var clientMsg in requestStream.ReadAllAsync(context.CancellationToken))
            {
                Console.WriteLine($"Sender: [{clientMsg.Sender}], Sent message: [{clientMsg.Msg}]");
                var serverMsg = new Message() { Sender = "Server", Msg = "You Said " + clientMsg.Msg };
                await responseStream.WriteAsync(serverMsg, context.CancellationToken);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Connection Error,  "+ ex.Message);
        }
    }
}