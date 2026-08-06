using VerificationChallenge.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapVerificationEndpoints();

app.Run();
