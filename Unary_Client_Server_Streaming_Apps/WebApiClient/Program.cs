using ServerStreaming;
using Greet;
using Grpc.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddGrpcClient<Greeter.GreeterClient>(x => x.Address = new Uri("http://localhost:5282"));
builder.Services.AddGrpcClient<RandomNumber.RandomNumberClient>(x => x.Address = new Uri("http://localhost:5282"));

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(x =>
{
    x.SwaggerEndpoint("/openapi/v1.json", "My API V1");
});

app.MapGet("/Greet", async (Greeter.GreeterClient greeterClient) =>
{
    return (await greeterClient.SayHelloAsync(new() { Name = "Mohamed" })).Message + " from the server";
});
app.MapGet("/GetRandomNumber", async Task<List<int>> (RandomNumber.RandomNumberClient randomNumberClient) =>
{
    List<int> res = new();
    var response = randomNumberClient.GetRandomNumber(new GetRandomNumberRequest { Min = 1, Max = 100, Count = 15 }).ResponseStream;
    await foreach (GetRandomMessageResponse num in response.ReadAllAsync())
        res.Add(num.Value);
    return res;
});
app.Run();
