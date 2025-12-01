
using Serilog.Events;
using Serilog.Formatting.Compact;
using Serilog;
using System.Diagnostics;
using System.Text.Json.Serialization;
using Sotels.SmartCollect.PaymentService.Db;
using Microsoft.EntityFrameworkCore;
using Sotels.SmartCollect.PaymentService.Services;
using Sotels.SmartCollect.PaymentService.Interfaces;
using Sotels.SmartCollect.PaymentService.Seed;
using Sotels.SmartCollect.PaymentService.Models.RabbitMq;
using Refit;
using Sotels.SmartCollect.PaymentService.HostedService;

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
    .Enrich.WithProperty("Application", "Sotels.SmartCollect.PaymentService")
    .Enrich.FromLogContext()
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .WriteTo.Seq(seqLogUrl)
    .CreateLogger();
    Serilog.Debugging.SelfLog.Enable(msg => { Debug.Print(msg); });

    #endregion

    builder.Services.Configure<RabbitMqConfiguration>(Configuration.GetSection("RabbitMq"));
    builder.Services.AddRefitClient<ICollectors>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("CollectorsEndpoint")));
    builder.Services.AddRefitClient<ICollects>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("CollectsEndpoint")));
    builder.Services.AddRefitClient<Imember>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("MembersEndpoint")));
    builder.Services.AddDbContext<sc_paymentContext>(option => option.UseNpgsql(Configuration.GetConnectionString("PaymentConnection")));
    builder.Services.AddScoped<ITransaction, PaymentService>();
    builder.Services.AddScoped<ISetting, SettingService>();

    builder.Services.AddHostedService<EnqueuePayment>();
    builder.Services.AddHostedService<ReponseCallBackHub>();
    builder.Services.AddHostedService<ResponsePayment>();
    builder.Services.AddHostedService<EnqueueTeleversTransactions>();
    builder.Services.AddRefitClient<IGateway>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("Gateway")));

    builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

    //***** Changer le statut des transactions "en cours" en fonction de la durée .
    builder.Services.AddHostedService<AutoChangePendingTransactionStatus>();

    var app = builder.Build();
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<sc_paymentContext>();
        //if (dbContext.Database.GetMigrations().Any())
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            dbContext.Database.Migrate();
        }
        else
        {
            dbContext.Database.EnsureCreated();
        }

        DatabaseSeeder.seedTransactionSens(dbContext);
        DatabaseSeeder.seedTransactionStatus(dbContext);
        DatabaseSeeder.seedTransactionType(dbContext);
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