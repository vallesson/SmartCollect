
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Sotels.SmartCollect.CollectService.Db;
using Sotels.SmartCollect.CollectService.Interfaces;
using Sotels.SmartCollect.CollectService.Models;
using Sotels.SmartCollect.CollectService.Models.RabbitMq;
using System.Text;
using static Sotels.SmartCollect.CollectService.Consts.Constants;

namespace Sotels.SmartCollect.CollectService.Services
{
    public class EnqueueCollectToSave : IHostedService
    {

        private RabbitMQ.Client.IModel channel;
        private IConnection connection;
        private readonly string hostname;
        private readonly int port;
        private readonly IMember _imember ;
        private readonly string username;
        private readonly string password;
        private readonly IServiceProvider serviceProvider;
        private string Reference;
        private Models.RabbitMq.IntentModel intent;

        public EnqueueCollectToSave(IOptions<RabbitMqConfiguration> rabbitMqOptions, IMember member, IServiceProvider serviceProvider)
        {
            hostname = rabbitMqOptions.Value.Hostname;
            port = rabbitMqOptions.Value.Port;
            _imember = member;
            username = rabbitMqOptions.Value.UserName;
            password = rabbitMqOptions.Value.Password;
            this.serviceProvider = serviceProvider;

            InitializeRabbitMqListener();
        }

        private void InitializeRabbitMqListener()
        {
            var factory = new ConnectionFactory
            {
                HostName = hostname,
                Port = port,
                UserName = username,
                Password = password,

            };
            connection = factory.CreateConnection();
            connection.ConnectionShutdown += Connection_ConnectionShutdown;
            channel = connection.CreateModel();
            channel.QueueDeclare(queue: Queues.enqueueCollect, durable: false, exclusive: false, autoDelete: false, arguments: null);
        }
        private void Connection_ConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            Serilog.Log.Error("Connection Shut Down TransactionsServices");
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                var consumer = new EventingBasicConsumer(channel);
                consumer.Received += async (model, ea) =>
                {
                    using (var scope = serviceProvider.CreateScope())
                    {
                        var body = ea.Body;
                        var message = Encoding.UTF8.GetString(body.ToArray());
                        var transaction = JsonConvert.DeserializeObject<Models.TransactionModel>(message);

                        var dbcontext = scope.ServiceProvider.GetService<sc_collectContext>();

                       var res = await SaveCollect(dbcontext, transaction);
                        if (res)
                        {
                            await EnqueueUpdateCommission(transaction);
                        }

                    };
                    
                };
                channel.BasicConsume(queue: Queues.enqueueCollect, autoAck: true, consumer: consumer);

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
            }
        }

        public async Task<bool> EnqueueUpdateCommission(Models.TransactionModel transaction)
        {

            try
            {
                var factory = new ConnectionFactory() { HostName = hostname, Port = port, UserName = username, Password = password };

                using (var connection = factory.CreateConnection())
                using (var channel = connection.CreateModel())
                {
                    channel.QueueDeclare(queue: Queues.enqueueSaveCommission, durable: false, exclusive: false, autoDelete: false, arguments: null);
                    var json = JsonConvert.SerializeObject(transaction);
                    var body = System.Text.Encoding.UTF8.GetBytes(json);
                    channel.BasicPublish(exchange: "", routingKey: Queues.enqueueSaveCommission, basicProperties: null, body: body);
                }

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return false;

            }
        }
        public async Task<bool> SaveCollect(sc_collectContext dbcontext, Models.TransactionModel coll)
        {
            try
            {
                if (coll.Cycledaycount > 0)
                {
                    for (int i = 1; i <= coll.Cycledaycount; i++)
                    {
                        // recuperation des info du cycle 
                        ExpCreatDatesCyclesModel dateCycle = await _imember.GetDatesCycles((Guid)coll.Collectcycleid);

                        var countCollect = GetCountCollect(dbcontext,coll.Memberid, coll.Collectcycleid);
                        if (countCollect < dateCycle.Cycledaycount || dateCycle.Isclosed == false)
                        {

                            // verification si montant total payé est inferieur au montant à payer

                            if (GetTotalAmountPaid((Guid)coll.Memberid, (Guid)coll.Collectcycleid, dateCycle.Stake) < GetTotalAmountToPaid(dateCycle.Cycledaycount, dateCycle.Stake))
                            {
                                Db.Collect collect1 = new Db.Collect
                                {
                                    Collectid = Guid.NewGuid(),
                                    Memberid = (Guid)coll.Memberid,
                                    Collectorid = (Guid)coll.Collectorid,
                                    Syncdate = DateTime.Now,
                                    Syncedby = string.Empty,
                                    Collectdate = DateTime.Now,
                                    Collectcycleid = (Guid)coll.Collectcycleid,
                                    Collectedamount = (decimal)dateCycle.Stake

                                };

                                dbcontext.Collect.Add(collect1);
                                await dbcontext.SaveChangesAsync();
                                return true;
                            }
                            else
                            {
                                return false;
                            }


                        }
                        else
                        {
                            return false;
                        }

                    }
                }

               
                return false;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return  false;
            }
        }

        private int GetCountCollect(sc_collectContext dbcontext, Guid? memberid, Guid? collectcycleid)
        {
            // nombre de collecte effectué
            int CountCollect = dbcontext.Collect.Count(c => c.Memberid == memberid && c.Collectcycleid == collectcycleid);
            return CountCollect;
        }

        private int GetTotalAmountToPaid(int cycldaycount, decimal? stake)
        {
            // montant à payer
            int totalAmountToPaid = cycldaycount * Convert.ToInt32(stake);
            return totalAmountToPaid;

        }
        private int GetTotalAmountPaid(Guid Idmember, Guid CollectcycleId, decimal? stake)
        {

            try
            {
                int totalAmountPaid = 0;
                using (var scope = serviceProvider.CreateScope())
                {
                    var dbcontext = scope.ServiceProvider.GetService<sc_collectContext>();
                    // nombre de collecte effectué
                    int CountCollect = dbcontext.Collect.Count(c => c.Memberid == Idmember && c.Collectcycleid == CollectcycleId);
                    // recuperation du montant déjà payé
                    totalAmountPaid = CountCollect * Convert.ToInt32(stake);
                };

                return totalAmountPaid;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return 0;
            }

        }

        private int GetCountCollect(Guid Idmember, Guid CollectcycleId)
        {
            try
            {
                int CountCollect = 0;
                using (var scope = serviceProvider.CreateScope())
                {
                    var dbcontext = scope.ServiceProvider.GetService<sc_collectContext>();
                    CountCollect = dbcontext.Collect.Count(c => c.Memberid == Idmember && c.Collectcycleid == CollectcycleId);
                };

                // nombre de collecte effectué

                return CountCollect;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return 0;
            }

        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            channel.Close();
            connection.Close();
            Serilog.Log.Information("--Application CollectService--: Collect Service Stopped.");
            return Task.CompletedTask;
        }
    }
}
