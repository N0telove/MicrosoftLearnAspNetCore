using Microsoft.AspNetCore.Rewrite;
using MicrosoftLearn.Api.Extensions;
using MicrosoftLearn.Api.Interfaces;
using MicrosoftLearn.Api.Services;

var builder = WebApplication.CreateBuilder(args);


builder.AddDatabase();
builder.Services.AddTransient<LogTempoMiddleware>();
builder.Services.AddScoped<IWelcomeService, WelcomeService>();

var app = builder.Build();
int contador = 0;

app.UseMiddleware<LogTempoMiddleware>();

app.Use(async (context, next) =>
{
    await next();
    Console.WriteLine(contador++);
    Console.WriteLine($"{context.Request.Method} - {context.Request.Path} - {context.Response.StatusCode}");
});

app.UseRewriter(new RewriteOptions().AddRedirect("history", "about"));

app.MapGet("/", async (IWelcomeService welcomeService, IWelcomeService welcomeService2) =>
{
    var mensagem = welcomeService.GetWelcomeMessage();

    await Task.Delay(1500);

    var mensagem2 = welcomeService2.GetWelcomeMessage();

    return $"{mensagem}\n{mensagem2}";
});
app.MapGet("/about", () => 
{
    Thread.Sleep(1500);
    return "Contoso was founded in 2000.";
});

app.Run();