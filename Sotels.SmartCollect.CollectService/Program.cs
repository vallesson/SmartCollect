

using Microsoft.EntityFrameworkCore;
using Refit;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Serilog;
using Sotels.SmartCollect.CollectService.Db;
using Sotels.SmartCollect.CollectService.Interfaces;
using Sotels.SmartCollect.CollectService.Services;
using System.Diagnostics;
using System.Text.Json.Serialization;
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
    .Enrich.WithProperty("Application", "Sotels.SmartCollect.CollectService")
    .Enrich.FromLogContext()
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .WriteTo.Seq(seqLogUrl)
    .CreateLogger();
    Serilog.Debugging.SelfLog.Enable(msg => { Debug.Print(msg); });

    #endregion
    builder.Services.Configure<RabbitMqConfiguration>(Configuration.GetSection("RabbitMq"));
    builder.Services.AddRefitClient<IMember>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("MembersEndpoint")));
    builder.Services.AddDbContext<sc_collectContext>(option => option.UseNpgsql(Configuration.GetConnectionString("CollectConnection")));
    builder.Services.AddScoped<ICollect, CollectServices>();
    builder.Services.AddScoped<IActivity, ActivityService>();
    builder.Services.AddHostedService<EnqueueCollectToSave>();
    //builder.Services.AddHostedService<AutoDesableActivityService>(); //***** Désactiver automatiquement les activités expirées
    builder.Services.AddAutoMapper(typeof(Program));
    builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

    var app = builder.Build();
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<sc_collectContext>();
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            dbContext.Database.Migrate();
        }
        else
        {
            dbContext.Database.EnsureCreated();
        }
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