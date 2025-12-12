using FiapCloud.Payments.Api.Config;
using FiapCloud.Payments.Api.Middleware;
using FiapCloud.Payments.Infra.Data;
using FiapCloud.Payments.Infra.Messaging;


var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDatabaseConfiguration(builder.Configuration)
    .AddRepositoryConfiguration()
    .AddMediatorConfiguration()
    .AddSwaggerConfiguration();

builder.Services.AddControllers();
builder.Services.AddHostedService<RabbitMqConsumer>();

builder.Services.AddSingleton(new RabbitMqPublisher(
    builder.Configuration["Rabbit:Connection"]
));

var app = builder.Build();

app.MigrateDatabase<AppDbContext>();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwaggerConfiguration(app.Environment);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
