

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Serilog.Events;
using Serilog;
using Sotels.SmartCollect.CollectorService.Db;
using Sotels.SmartCollect.CollectorService.Interfaces;
using Sotels.SmartCollect.CollectorService.Seed;
using Sotels.SmartCollect.CollectorService.Services;
using System.Diagnostics;
using System.Text.Json.Serialization;
using Serilog.Formatting.Compact;
using Sotels.SmartCollect.CollectService.Models.RabbitMq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

try
{


    builder.Services.AddControllers();
    var Configuration = builder.Configuration;


    #region Config Seq => Serilog

    var seqLogUrl = Configuration.GetConnectionString("SeqLogUrl");
    Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Debug)
    .Enrich.WithProperty("Application", "Sotels.SmartCollect.CollectorService")
    .Enrich.FromLogContext()
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .WriteTo.Seq(seqLogUrl)
    .CreateLogger();
    Serilog.Debugging.SelfLog.Enable(msg => { Debug.Print(msg); });

    #endregion

    builder.Services.Configure<RabbitMqConfiguration>(Configuration.GetSection("RabbitMq"));
    builder.Services.AddDbContext<sc_collectorContext>(option => option.UseNpgsql(Configuration.GetConnectionString("CollectorConnection")));
    builder.Services.AddScoped<ICollector, CollectorServices>();
    builder.Services.AddScoped<IMasterData, MasterDataService>();
    builder.Services.AddScoped<ITmsServices, TmsServices>();
    builder.Services.AddScoped<TmsServices>();
    builder.Services.AddHostedService<enqueueSaveCommission>();
    builder.Services.AddAutoMapper(typeof(Program));
    builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);



    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<sc_collectorContext>();
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            dbContext.Database.Migrate();
        }
        else
        {
            dbContext.Database.EnsureCreated();
        }

        DatabaseSeeder.SeedCountiresAndCurrencies(dbContext);
        DatabaseSeeder.seedCounteraccount(dbContext);
        DatabaseSeeder.seedGender(dbContext);
        DatabaseSeeder.seedStatusPos(dbContext);
    }


    // Configure the HTTP request pipeline.

    app.UseAuthorization();

    app.MapControllers();

    app.Run();

}
catch (Exception ex)
{
    Serilog.Log.Error(ex.ToString());
}