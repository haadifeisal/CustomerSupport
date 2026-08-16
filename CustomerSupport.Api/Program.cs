using CustomerSupport.Api.Configuration;
using CustomerSupport.Api.DataTransferObjects;
using CustomerSupport.Api.Infrastructure;
using CustomerSupport.Api.Repositories;
using CustomerSupport.Api.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, config) =>
    config.ReadFrom.Configuration(ctx.Configuration)
          .WriteTo.Console());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "CustomerSupport API",
        Version = "v1",
        Description = "API for managing customer support tickets."
    });
});

var connectionStringOptions = builder.Configuration
    .GetRequiredSection(ConnectionStringOptions.SectionName)
    .Get<ConnectionStringOptions>()
    ?? throw new InvalidOperationException("Connection string configuration is required.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionStringOptions.ToConnectionString()));

builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ITicketService, TicketService>();

var mapperConfig = new AutoMapper.MapperConfiguration(cfg => cfg.AddProfile<TicketMappingProfile>());
builder.Services.AddSingleton(mapperConfig.CreateMapper());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "CustomerSupport API v1");
    options.RoutePrefix = "swagger";
});

if (app.Environment.IsDevelopment())
    app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
