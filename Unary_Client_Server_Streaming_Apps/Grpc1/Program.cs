using Grpc1;
using Grpc1.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GreeterService>();       //Unary Service
app.MapGrpcService<SendRandomNumberService>();  //Client Streaming Service
app.MapGrpcService<GetRandomNumberService>();   //Server Streaming Service
app.MapGrpcService<ChatService>();  //Bidirectional Streaming Service
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client.");

app.Run();
