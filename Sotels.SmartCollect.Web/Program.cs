using Microsoft.EntityFrameworkCore;
using Refit;
using Sotels.SmartCollect.Web.Interfaces;
using Microsoft.AspNetCore.Identity;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.ConfigProgram;
using Sotels.SmartCollect.Web.Db;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Text.Json.Serialization;
using Sotels.SmartCollect.Web.Services;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Serilog;
using System.Diagnostics;
using Sotels.SmartCollect.Web.Controllers.ChartControllers;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Const;
using FluentValidation;
using Sotels.SmartCollect.Web.Validators;

var builder = WebApplication.CreateBuilder(args);

try
{
    // FluentValidation config
    ConfigFluentValidation.DataValidation(builder.Services); //**** Valider les données provenant du formulaire.   

    // Add services to the container.

    var Configuration = builder.Configuration;

    #region Config Seq => Serilog

    var seqLogUrl = Configuration.GetConnectionString("SeqLogUrl");
    Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Debug)
    .Enrich.WithProperty("Application", "Sotels.SmartCollect.Web")
    .Enrich.FromLogContext()
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .WriteTo.Seq(seqLogUrl)
    .CreateLogger();
    Serilog.Debugging.SelfLog.Enable(msg => { Debug.Print(msg); });

    #endregion


    //***** Policies management
    builder.Services.Configure<Sotels.SmartCollect.Web.CustomsData.SmartCollectClaimsAndProfiles>(Configuration.GetSection("ClaimsAndProfiles"));
    AuthorizationPolicies.SetBackOfficePolicies(builder.Services);
    builder.Services.AddAuthorization();
    //**************

    builder.Services.Configure<ColorsSettings>(Configuration.GetSection("ColorsSettings"));
    builder.Services.AddScoped<DashboarService>();
    builder.Services.AddRefitClient<Icollector>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("CollectorsEndpoint")));
    builder.Services.AddRefitClient<IMasterData>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("CollectorsEndpoint")));
    builder.Services.AddRefitClient<ITmsServices>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("CollectorsEndpoint")));
    builder.Services.AddScoped<ICollectorAccount, CollectorAccountService>();
    builder.Services.AddScoped<IAuthent2FA, Authent2FAService>();
    builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
    builder.Services.AddDbContext<sc_collectorContext>(option => option.UseNpgsql(Configuration.GetConnectionString("CollectorConnection")));
    builder.Services.AddRefitClient<Imember>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("MembersEndpoint")));
    builder.Services.AddRefitClient<IPayment>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("PaymentsEndpoint")));
    builder.Services.AddRefitClient<ICollect>().ConfigureHttpClient(c => c.BaseAddress = new Uri(Configuration.GetConnectionString("CollectsEndpoint")));
    builder.Services.AddAppsttingsReferences(Configuration);

    builder.Services.AddControllersWithViews();
    builder.Services.AddRazorPages();


    var app = builder.Build();

    using (var services = app.Services.CreateScope())
    {
        var userManager = services.ServiceProvider.GetRequiredService<UserManager<SmartCollectUserIdentity>>();
        var roleManager = services.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var dbContext = services.ServiceProvider.GetRequiredService<SmatCollectIdentityDbContext>();
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            dbContext.Database.Migrate();
        }
        else
        {
            dbContext.Database.EnsureCreated();
        }



        DatabaseSeeder.SeedRolesAndAdminAsync(userManager, roleManager).GetAwaiter().GetResult();
    }
    // Migrate latest database changes during startup

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();
    app.UseAuthentication();

    app.UseAuthorization();
    app.MapRazorPages();
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();

}
catch (Exception ex)
{
    Serilog.Log.Error(ex.ToString());
}
