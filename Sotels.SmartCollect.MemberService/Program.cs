
using System.Diagnostics;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Serilog;
using Sotels.SmartCollect.MemberService.Db;
using Sotels.SmartCollect.MemberService.Interfaces;
using Sotels.SmartCollect.MemberService.Seed;
using Sotels.SmartCollect.MemberService.Services;
using Refit;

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
    .Enrich.WithProperty("Application", "Sotels.SmartCollect.MemberService")
    .Enrich.FromLogContext()
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .WriteTo.Seq(seqLogUrl)
    .CreateLogger();
    Serilog.Debugging.SelfLog.Enable(msg => { Debug.Print(msg); });

    #endregion

    builder.Services.AddRefitClient<ICollectors>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("CollectorsEndpoint")));
    builder.Services.AddRefitClient<ICollects>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("CollectsEndpoint")));
    builder.Services.AddRefitClient<ISmartCollectWeb>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("SmartCollecWebEndpoint")));
    builder.Services.AddDbContext<sc_memberContext>(option => option.UseNpgsql(Configuration.GetConnectionString("MemberConnectionString")));
    builder.Services.AddScoped<IMember, MemberServices>();
    builder.Services.AddAutoMapper(typeof(Program));
    builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);



    var app = builder.Build();
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<sc_memberContext>();
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            dbContext.Database.Migrate();
        }
        else
        {
            dbContext.Database.EnsureCreated();
        }

        DatabaseSeeder.SeedCountiresAndCurrencies(dbContext);
        DatabaseSeeder.seedGender(dbContext);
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
