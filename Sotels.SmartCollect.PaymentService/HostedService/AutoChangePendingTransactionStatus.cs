
using Sotels.SmartCollect.PaymentService.Interfaces;
using System.Diagnostics;

namespace Sotels.SmartCollect.PaymentService.HostedService
{
    public class AutoChangePendingTransactionStatus : BackgroundService
    {
        private readonly ILogger<AutoChangePendingTransactionStatus> _logger;
        private int executionCount = 0;
        private Timer _timer;
        public IServiceProvider Services { get; }
        public AutoChangePendingTransactionStatus(IServiceProvider services, ILogger<AutoChangePendingTransactionStatus> logger)
        {
            Services = services;
            _logger = logger;
        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Serilog.Log.Information("AutoChangePendingTransactionStatus start Hosted Service running.");
            _timer = new Timer(async o => await DoWork(stoppingToken), null, TimeSpan.Zero, TimeSpan.FromMinutes(5));
            return Task.CompletedTask;
        }

        private async Task DoWork(CancellationToken stoppingToken)
        {
            try
            {
                _logger.LogInformation("Consume Scoped Service Hosted Service is working.");
                var stopWatch = Stopwatch.StartNew();

                using (var scope = Services.CreateScope())
                {
                    var transactService = scope.ServiceProvider.GetRequiredService<ITransaction>();
                    var trans = await transactService.GetTransactionPendingByDelai();
                    if (trans.Any())
                    {
                        var result = await transactService.ChangeTransactionStatut(trans);
                    }

                }


                stopWatch.Stop();
                var times = stopWatch.Elapsed.TotalSeconds;


            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());

            }
        }


        public override Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AutoChangePendingTransactionStatus start Hosted Service is stopping.");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }
    }
}
