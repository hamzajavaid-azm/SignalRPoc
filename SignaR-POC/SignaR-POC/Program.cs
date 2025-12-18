using SignaR_POC.Hubs;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSignalR();

// CORS: allow the Angular dev origin to access the hub and API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
    {
        policy.WithOrigins(
            "http://localhost:56620" // Angular dev origin shown in error
            // add other dev origins if needed, e.g. "http://localhost:4200"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// Configure SignalR to resolve UserIdentifier via our provider
builder.Services.AddSingleton<IUserIdProvider, QueryStringUserIdProvider>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Apply CORS before endpoints (SignalR/Controllers)
app.UseCors("AllowClient");

app.UseAuthorization();

app.MapControllers();

// Map SignalR hub after CORS is applied
app.MapHub<ChatHub>("/chatHub");

app.Run();
