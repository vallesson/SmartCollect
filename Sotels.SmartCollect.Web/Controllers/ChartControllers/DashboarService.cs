using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models.Dashboard;

namespace Sotels.SmartCollect.Web.Controllers.ChartControllers
{
    public class DashboarService
    {
        private readonly Icollector _icollector;
        private readonly Imember _imember;
        private readonly IPayment _payment;

        public DashboarService(Icollector icollector, Imember imember, IPayment payment)
        {
            _icollector = icollector;
            _imember = imember;
            _payment = payment;
        }

        #region DashBoard Admin / Manager

    
        public async Task<List<TransactByCollector>> TransactByCollector()
        {
            try
            {
                var result = await _payment.TransactByCollectors();
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return new List<TransactByCollector>();
            }
        }

        public async Task<decimal> GetTotalAmountSuccess()
        {
            try
            {
                var result = await _payment.GetTotalAmountSuccess();
                return result;  

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return 0;
            }
        }

        public async Task<TransactByProvider> TransactByProvider()
        {
            try
            {
                var result = await _payment.TransactByProvider();
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return new TransactByProvider();
            }
        }

        public async Task<decimal> GetTotalAmountCommission()
        {
            try
            {
                var result = await _payment.GetTotalAmountCommission();
                return result;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return 0;
            }
        }
        
        public async Task<decimal> GetTotalAmountReversal()
        {
            try
            {
                var result = await _payment.GetTotalAmountReversal();
                return result;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return 0;
            }
        }

        public async Task<List<TransactByCollector>> GlobalTransByZone()
        {
            try
            {
                var result = await _payment.GlobalTransByZone();
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return new List<TransactByCollector>();
            }
        }


        #endregion
        #region DashBoard Client

        public async Task<List<TransactByCollector>> CollectorTransByProvider(Guid collectorid)
        {
            try
            {
                var result = await _payment.CollectorTransByProvider(collectorid);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return new List<TransactByCollector>();
            }
        }

        public async Task<List<TransactByCollector>> CollectorTransByZone(Guid collectorid)
        {
            try
            {
                var result = await _payment.CollectorTransByZones(collectorid);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return new List<TransactByCollector>();
            }
        }

        public async Task<decimal> GetTotalAmountSuccessByCollector(Guid collectorid)
        {
            try
            {
                var result = await _payment.GetTotalAmountSuccessByCollector(collectorid);
                return result;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return 0;
            }
        }

        public async Task<decimal> GetTotalAmountCommissionByCollector(Guid collectorid)
        {
            try
            {
                var result = await _payment.GetTotalAmountCommissionByCollector(collectorid);
                return result;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return 0;
            }
        }
        #endregion

    }
}
