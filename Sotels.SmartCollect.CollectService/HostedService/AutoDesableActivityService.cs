
using Sotels.SmartCollect.CollectService.Interfaces;
using System.Diagnostics;

namespace Sotels.SmartCollect.CollectService.HostedService
{
    public class AutoDesableActivityService : BackgroundService
    {
        private int executionCount = 0;
        private Timer _timer;
        public IServiceProvider Services { get; }
        public AutoDesableActivityService(IServiceProvider services)
        {
            Services = services;
        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Serilog.Log.Information("AutoDesableActivityService start Hosted Service running.");

            _timer = new Timer(async o => await DoWork(stoppingToken), null, TimeSpan.Zero, TimeSpan.FromHours(24));
            //_timer = new Timer(async o => await DoWork(stoppingToken), null, TimeSpan.Zero, TimeSpan.FromMinutes(2));
            return Task.CompletedTask;
        }

        private async Task DoWork(CancellationToken stoppingToken)
        {

            try
            {
                Serilog.Log.Information("Consume Scoped Service Hosted Service is working.");
                var stopWatch = Stopwatch.StartNew();
                using (var scope = Services.CreateScope())
                {
                    var activityService = scope.ServiceProvider.GetRequiredService<IActivity>();
                    var activitiesexpired = await activityService.GetActivitiesExpireded();
                    if(activitiesexpired.Any())
                    {
                        var activityIdstring = activitiesexpired.Select(o=> o.ActivityId.ToString()).ToList();

                        var result = await activityService.ClosingCollectCycles(activityIdstring);

                        if(result.IsSuccess)
                        {
                            await activityService.DesableActivities(activityIdstring);
                        }


                    }

                }
                    stopWatch.Stop();
                var times = stopWatch.Elapsed.TotalSeconds;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
            }

        }

        public override Task StopAsync(CancellationToken stoppingToken)
        {
            Serilog.Log.Information("AutoDesableActivityService start Hosted Service is stopping.");
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }
    }
}
