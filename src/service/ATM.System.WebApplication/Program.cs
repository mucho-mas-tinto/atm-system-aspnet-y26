using ATM.System.Application;
using ATM.System.Infrastructure.Persistence;
using ATM.System.Presentation.Http;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication(builder.Configuration)
    .AddInfrastructurePersistence(builder.Configuration)
    .AddPresentationHttp();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddSwaggerGen().AddEndpointsApiExplorer();

WebApplication app = builder.Build();

await app.Services.RunMigrations();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();