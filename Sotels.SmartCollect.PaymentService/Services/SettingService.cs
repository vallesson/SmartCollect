using Microsoft.EntityFrameworkCore;
using Sotels.SmartCollect.PaymentService.Consts;
using Sotels.SmartCollect.PaymentService.Db;
using Sotels.SmartCollect.PaymentService.Interfaces;
using Sotels.SmartCollect.PaymentService.Models;
using System;

namespace Sotels.SmartCollect.PaymentService.Services
{
    public class SettingService : ISetting
    {
        private readonly sc_paymentContext _context;
        public SettingService(sc_paymentContext context)
        {
        
            _context = context;
         
        }
        public async Task<SettingApiPaymentMd> CreateSeting(SettingApiPaymentMd settingApiPaymentMd)
        {


            throw new NotImplementedException();
        }

        public async Task<List<SettingApiPaymentMd>> GetListSetting()
        {
            try
            {
             
                var tran = await _context.SettingApiPayments.Select(e => new Models.SettingApiPaymentMd
                {

                    SettingApiPaymentId = e.SettingApiPaymentId,
                    CountryIsoCode = e.CountryIsoCode,
                    MerchantId = e.MerchantId,
                    ApiKey = e.ApiKey,
                    CountryCode = e.CountryCode,
                    ReversalRate = e.ReversalRate,
                }).ToListAsync();

                return tran;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<SettingApiPaymentMd>();
            }
        }

        public async Task<SettingApiPaymentMd> GetsingleListSetting(Guid code)
        {
            var result = await _context.SettingApiPayments.Where(s => s.SettingApiPaymentId == code).Select(m => new Models.SettingApiPaymentMd
            {
       
                SettingApiPaymentId = m.SettingApiPaymentId,
                CountryIsoCode = m.CountryIsoCode,
                MerchantId = m.MerchantId,
                ApiKey = m.ApiKey,
                CountryCode = m.CountryCode,
                ReversalRate = m.ReversalRate,
                MerchantIdString = m.MerchantId.ToString()
            }).FirstOrDefaultAsync();
            return result ;
        }

        public async Task<StandardResult> PostSeting(Models.SettingApiPaymentMd settingApiPaymentMd)
        {
            try
            {
                var post = new Db.SettingApiPayment
                {
                    SettingApiPaymentId = Guid.NewGuid(),
                    CountryIsoCode = settingApiPaymentMd.CountryIsoCode,
                    MerchantId = settingApiPaymentMd.MerchantId,
                    ReversalRate = settingApiPaymentMd.ReversalRate,
                    ApiKey = settingApiPaymentMd.ApiKey,
                    CountryCode = settingApiPaymentMd.CountryIsoCode
                };
                _context.SettingApiPayments.Add(post);
                await _context.SaveChangesAsync();
                return new StandardResult { IsSuccess = true, Message = "Enregistrement effectuer " };
            }

            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message="Erreur survenue"};

            }
        }
        public async Task<StandardResult> UpdateSeting(SettingApiPaymentMd settingApiPayment)
        {
            try
            {
                var collectorDb = await _context.SettingApiPayments.FirstOrDefaultAsync(e => e.SettingApiPaymentId == settingApiPayment.SettingApiPaymentId);
                if (collectorDb == null)
                {
                    return new StandardResult { IsSuccess = false, Message = "Il n'existe pas" };
                }

                collectorDb.CountryIsoCode = settingApiPayment.CountryIsoCode;
                collectorDb.MerchantId = settingApiPayment.MerchantId;
                collectorDb.ApiKey = settingApiPayment.ApiKey;
                collectorDb.CountryCode = settingApiPayment.CountryCode;
                collectorDb.ReversalRate = settingApiPayment.ReversalRate;
                await _context.SaveChangesAsync();


                return new StandardResult { IsSuccess = true, Message = "" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex);
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue." };
            }
           
        }
    }
    }

