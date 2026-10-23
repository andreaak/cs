using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TestTaskCrossager.Application.Interfaces;
using TestTaskCrossager.Data;
using TestTaskCrossager.Infrastructure.Persistence;
using TestTaskCrossager.Infrastructure.Persistence.Repositories;
using TestTaskCrossager.Repositories;
using TestTaskCrossager.Services;

namespace TestTaskCrossager
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers()
                            .AddJsonOptions(options =>
                            {
                                options.JsonSerializerOptions.DefaultIgnoreCondition =
                                    System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
                            });


            builder.Services.AddDbContext<RestaurantDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("RestaurantDatabase"));

                if (builder.Environment.IsDevelopment())
                {
                    options.EnableDetailedErrors();
                    options.EnableSensitiveDataLogging();
                }
            });

            // Repositories
            builder.Services.AddScoped<IGuestGroupRepository, GuestGroupRepository>();
            builder.Services.AddScoped<IRestaurantTableRepository, RestaurantTableRepository>();

            // Unit of Work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Business services
            builder.Services.AddScoped<SeatingService>();

            builder.Services.AddSingleton(TimeProvider.System);
            builder.Services.AddMediatR(configuration => configuration.RegisterServicesFromAssembly(typeof(Program).Assembly));

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                string xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                string xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                options.IncludeXmlComments(xmlPath);
            });


            var app = builder.Build();

            await app.EnsureDatabaseCreatedAsync();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.MapGet("/", () => Results.Redirect("/swagger"))
                    .ExcludeFromDescription();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            

            app.Run();
        }
    }
}
