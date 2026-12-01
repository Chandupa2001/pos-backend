
using JustPOS.Api.Extensions;
using JustPOS.Api.Swagger;
using JustPOS.Application.Contracts;
using JustPOS.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace JustPOS.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddHealthChecks();

            builder.Services.AddDatabase(builder.Configuration);
            builder.Services.AddSessionAuthentication(builder.Configuration, builder.Environment);

            builder.Services.AddControllers(options =>
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

            builder.Services.AddRateLimiting();

            builder.Services.AddApplication();
            builder.Services.AddInfrastructure();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen(options =>
                options.OperationFilter<ErrorResponsesFilter>());

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();

                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<JustPOSDbContext>();
                var seedPassword = app.Configuration["Seed:AdminPassword"];

                if (!string.IsNullOrWhiteSpace(seedPassword) && !await db.Users.AnyAsync())
                {
                    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
                    db.Users.Add(new User
                    {
                        Name = "Administrator",
                        Username = "admin",
                        Email = "admin@justpos.local",
                        Role = JustPOS.Domain.Enums.UserRole.Admin,
                        HashedPassword = hasher.HashPassword(seedPassword)
                    });
                    await db.SaveChangesAsync();
                }
            }

            app.UseHttpsRedirection();

            app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions()
            {
                ResponseWriter = async (context, report) =>
                {
                    context.Response.ContentType = "application/json";
                    var response = new
                    {
                        status = report.Status.ToString(),
                        totalDuration = report.TotalDuration.TotalMilliseconds,
                        checks = report.Entries.Select(entry => new
                        {
                            name = entry.Key,
                            status = entry.Value.Status.ToString(),
                            duration = entry.Value.Duration.TotalMilliseconds,
                            description = entry.Value.Description,
                            exception = entry.Value.Exception?.Message,

                        })
                    };
                    await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }));
                }
            })
            // Monitoring tools call this often
            .DisableRateLimiting();

            app.UseAuthentication();
            // After authentication, so the user is known. Before authorization,
            // so rejected requests are counted too
            app.UseRateLimiter();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
