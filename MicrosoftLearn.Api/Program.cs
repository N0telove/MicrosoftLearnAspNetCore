using MicrosoftLearn.Api.Endpoints;
using MicrosoftLearn.Api.Extensions;
using MicrosoftLearn.Api.Interfaces;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.AddDatabase();

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseSeeding(app.Lifetime.ApplicationStopping);
}

app.UseHttpsRedirection();
app.MapProdutosEndpoints();

app.Run(); 