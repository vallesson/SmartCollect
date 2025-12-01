using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using Sotels.SmartCollect.PaymentService.Consts;
using Sotels.SmartCollect.PaymentService.Db;
using Sotels.SmartCollect.PaymentService.Interfaces;
using Sotels.SmartCollect.PaymentService.Models;
using Sotels.SmartCollect.PaymentService.Models.RabbitMq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Sotels.SmartCollect.PaymentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ITransaction _transaction;

        public TransactionController(ITransaction transaction )
        {
            _transaction = transaction;
        }

        [HttpGet("IsLastReversalCompleted/{activityId}")]
        public async Task<bool> IsLastReversalCompleted(Guid activityId)
        {
            bool reversalNumber = await _transaction.IsLastReversalCompleted(activityId); 
            return  reversalNumber;
        }
        
        [HttpGet("GetReversalNumber/{activityId}")]
        public async Task<int> GetReversalNumber(Guid activityId)
        {
            int reversalNumber = await _transaction.GetReversalNumber(activityId);
            return  reversalNumber;
        }

        [HttpPost("PayerAdherent")]
        public async Task<ActionResult> PayerAdherent(Models.ReversalEditMd reversalEditMd)
        {
            var result = await _transaction.PayerAdherent(reversalEditMd);
            return Ok(result);
        }
        
        [HttpPost("UpdateReverslRequest")]
        public async Task<ActionResult> UpdateReverslRequest(Models.ReversalEditMd reversalEditMd)
        {
            var result = await _transaction.UpdateReverslRequest(reversalEditMd);
            return Ok(result);
        }
        
        
        [HttpPost("CreateReverslRequest")]
        public async Task<ActionResult> CreateReverslRequest(Models.CreateReversalRequestMd reversalRequestMd)
        {
            var result = await _transaction.CreateReverslRequest(reversalRequestMd);
            return Ok(result);
        }
        
        [HttpPost("RejectReversal")]
        public async Task<ActionResult> RejectReversal(Models.RejetReversalMd reversalRequestMd)
        {
            var result = await _transaction.RejectReversal(reversalRequestMd);
            return Ok(result);
        }
        
        [HttpPost("ConfirmeReversal")]
        public async Task<ActionResult> ConfirmeReversal(Models.RejetReversalMd reversalRequestMd)
        {
            var result = await _transaction.ConfirmeReversal(reversalRequestMd);
            return Ok(result);
        }


        [HttpPost("MemberTransactions")]
        public async Task<ActionResult> MemberTransactions(Models.SearchModel searchModel)
        {
            var result = await _transaction.MemberTransactions(searchModel);
            return Ok(result);
        }



        [HttpPost("TeleversTransactions")]
        public async Task<ActionResult> TeleversTransactions(List<Models.TransactionModel> transactions)
        {
            var result = await _transaction.TeleversTransactions(transactions);
            return Ok(result);
        }        
        
        [HttpPost("SearchTransaction")]
        public async Task<ActionResult> SearchTransaction(Models.SearchModel searchModel)
        {
            var result = await _transaction.SearchTransaction(searchModel);
            return Ok(result);
        }
        
        [HttpPost("SearchReversal")]
        public async Task<ActionResult> SearchReversal(Models.SearchModel searchModel)
        {
            var result = await _transaction.SearchReversal(searchModel);
            return Ok(result);
        }

        [HttpPost("CreateTransaction")]
        public async Task<ActionResult> PostTransaction(Models.TransactionModel transactionModel)
        {
            var result = await _transaction.PostTransaction(transactionModel);
            return Ok(result);
        }

        // verification transaction
        [HttpGet("GetTransaction/{id}")]
        public async Task<ActionResult> VerificationTransaction(string id)
        {
            var result = await _transaction.GetTransaction(id);
            return Ok(result);
        }


        [HttpGet("GetActivityPayByMember/{activityId}")]
        public async Task<IActionResult> GetActivityPayByMember(Guid activityId)
        {
            var result = await _transaction.GetActivityPayByMember(activityId);
            return Ok(result);
        }
        
        [HttpGet("GetListReversal")]
        public async Task<IActionResult> GetListReversal()
        {
            var result = await _transaction.GetListReversal();
            return Ok(result);
        }
        
        [HttpGet("GetMembersWithoutReversal/{activityId}")]
        public async Task<IActionResult> GetMembersWithoutReversal(Guid activityId)
        {
            var result = await _transaction.GetMembersWithoutReversal(activityId);
            return Ok(result);
        }
        
        [HttpGet("GetSingleReversal/{id}")]
        public async Task<IActionResult> GetSingleReversal(Guid id)
        {
            var result = await _transaction.GetSingleReversal(id);
            return Ok(result);
        }


         [HttpGet("CollectorTransByProvider/{collectorid}")]
        public async Task<ActionResult> CollectorTransByProvider(Guid collectorid)
        {
            var result = await _transaction.CollectorTransByProvider(collectorid);
            return Ok(result);
        }

        [HttpGet("CollectorTransByZones/{collectorid}")]
        public async Task<ActionResult> CollectorTransByZones(Guid collectorid)
        {
            var result = await _transaction.CollectorTransByZones(collectorid);
            return Ok(result);
        }
        
        [HttpGet("GlobalTransByZone")]
        public async Task<ActionResult> GlobalTransByZone()
        {
            var result = await _transaction.GlobalTransByZone();
            return Ok(result);
        }
        
        
        [HttpGet("TransactByCollectors")]
        public async Task<ActionResult> TransactByCollectors()
        {
            var result = await _transaction.TransactByCollectors();
            return Ok(result);
        }
        
        [HttpGet("TransactByProvider")]
        public async Task<ActionResult> TransactByProvider()
        {
            var result = await _transaction.TransactByProvider();
            return Ok(result);
        }
        
        [HttpGet("GetTotalAmountSuccess")]
        public async Task<ActionResult> GetTotalAmountSuccess()
        {
            var result = await _transaction.GetTotalAmountSuccess();
            return Ok(result);
        }

        [HttpGet("GetTotalAmountSuccessByCollector/{collectorid}")]
        public async Task<ActionResult> GetTotalAmountSuccessByCollector(Guid collectorid)
        {
            var result = await _transaction.GetTotalAmountSuccessByCollector(collectorid);
            return Ok(result);
        }
        
        [HttpGet("GetTotalAmountCommissionByCollector/{collectorid}")]
        public async Task<ActionResult> GetTotalAmountCommissionByCollector(Guid collectorid)
        {
            var result = await _transaction.GetTotalAmountCommissionByCollector(collectorid);
            return Ok(result);
        }

        [HttpGet("GetTotalAmountCommission")]
        public async Task<ActionResult> GetTotalAmountCommission()
        {
            var result = await _transaction.GetTotalAmountCommission();
            return Ok(result);
        }
        
        [HttpGet("GetTotalAmountReversal")]
        public async Task<ActionResult> GetTotalAmountReversal()
        {
            var result = await _transaction.GetTotalAmountReversal();
            return Ok(result);
        }

        [HttpGet("GetTransactionByCollectcycle/{id}")]
        public async Task<ActionResult> GetTransactionByCollectcycle(Guid id)
        {
            var result = await _transaction.GetTransactionByCollectcycle(id);
            return Ok(result);
        }

    }
}
