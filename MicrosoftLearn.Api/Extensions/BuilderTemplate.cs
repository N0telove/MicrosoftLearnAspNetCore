using Infra.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace MicrosoftLearn.Api.Extensions;

public static class ConnectionStringExtensions
{
    public static WebApplicationBuilder AddDatabase(this WebApplicationBuilder builder)
    {
        var configuration = builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(configuration));

        return builder;
    }
}
