using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Horizon_CodingChallenge.src.Infrastructure.Persistence;
using Horizon_CodingChallenge.src.Domain.Interfaces;
using Horizon_CodingChallenge.src.Infrastructure.Repositories;
using Horizon_CodingChallenge.src.GraphQL;
using Horizon_CodingChallenge.src.GraphQL.Errors;
using Horizon_CodingChallenge.src.Application.Behaviors;

namespace Horizon_CodingChallenge
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ==========================================
            // 1. Configure Entity Framework Core with SQLite
            // ==========================================
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(
                    builder.Configuration.GetConnectionString("DefaultConnection") 
                    ?? "Data Source=plans.db"
                )
            );

            // ==========================================
            // 2. Register MediatR for CQRS Pattern
            // ==========================================
            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
                // Add validation behavior to pipeline
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            // ==========================================
            // 2.1 Register FluentValidation
            // ==========================================
            builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

            // ==========================================
            // 3. Register Repository Implementations
            // ==========================================
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            // ==========================================
            // 4. Configure HotChocolate GraphQL
            // ==========================================
            builder.Services
                .AddGraphQLServer()
                .AddQueryType<Query>()
                .AddMutationType<Mutation>()
                .AddSubscriptionType<Subscription>()
                .AddInMemorySubscriptions() // Enable real-time subscriptions
                .AddErrorFilter<GraphQLErrorFilter>(); // Add global error handling

            // ==========================================
            // 5. Add CORS (optional, for client apps)
            // ==========================================
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Add controllers (optional, if you want REST endpoints too)
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // ==========================================
            // 6. Configure HTTP Request Pipeline
            // ==========================================
            
            // Enable CORS
            app.UseCors();

            // Enable WebSockets for GraphQL Subscriptions
            app.UseWebSockets();

            // Map GraphQL endpoint
            app.MapGraphQL("/graphql");

            // Configure Swagger (optional)
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            // ==========================================
            // 7. Ensure Database is Created
            // ==========================================
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                dbContext.Database.EnsureCreated(); // Creates DB if it doesn't exist
            }

            app.Run();
        }
    }
}
