using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Sotels.SmartCollect.CollectorService.Const;
using Sotels.SmartCollect.CollectorService.Db;
using Sotels.SmartCollect.CollectorService.Interfaces;
using Sotels.SmartCollect.CollectorService.Models.Tms;

namespace Sotels.SmartCollect.CollectorService.Services
{
    public class TmsServices: ITmsServices
    {

        private readonly ILogger<TmsServices> _logger;
        private readonly sc_collectorContext dbContext;
        private object mapper;
        private object logger;

        public TmsServices(sc_collectorContext dbContext, ILogger<TmsServices> logger, IMapper mapper)
        {
            this.dbContext = dbContext;
            _logger = logger;
        }

        //liste de tous les  POS
        public async Task<(bool value, IEnumerable<Models.Tms.PosMd> pos)> GetAllListPos()
        {

            try
            {
                var result = await dbContext.Pos.Include(c => c.StatusPosCodeNavigation).
              Select(p => new Models.Tms.PosMd
              {
                  Imei = p.Imei,
                  Locationname = p.StatusPosCodeNavigation.Value,
                  Datecreation = p.Datecreation,
                  DatecreationString = p.Datecreation.ToString("dd/MM/yyyy HH:mm"),
                  Createdby = p.Createdby,
                  StatusPosCode = p.StatusPosCode,
                  Posid = p.Posid,
                  Serialnumber = p.Serialnumber,
                  Locationcid = p.Locationid,
                  Description = p.Description

              }).ToListAsync();

                if (result != null)
                {

                    return (true, result);
                }

                return (false, null);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<Models.Tms.PosMd>());
            }
        }

        public async Task<PosMd> GetPosBySerialNumber(string serialnumber)
        {           

            try
            {
                var dbresult = await dbContext.Pos
                    .Select(p => new Models.Tms.PosMd
                    {
                        Imei = p.Imei,
                        Locationname = p.StatusPosCodeNavigation.Value,
                        Datecreation = p.Datecreation,
                        DatecreationString = p.Datecreation.ToString("dd/MM/yyyy HH:mm"),
                        Createdby = p.Createdby,
                        StatusPosCode = p.StatusPosCode,
                        Posid = p.Posid,
                        Serialnumber = p.Serialnumber,
                        Locationcid = p.Locationid,
                        Description = p.Description
                    }).FirstOrDefaultAsync(e=> e.Serialnumber == serialnumber);


                return dbresult;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return  null;
            }
        }
        
        
        public async Task<PosMd> GetSinglePos(string id)
        {           

            try
            {
                var dbresult = await dbContext.Pos
                    .Select(p => new Models.Tms.PosMd
                    {
                        Imei = p.Imei,
                        Locationname = p.StatusPosCodeNavigation.Value,
                        Datecreation = p.Datecreation,
                        DatecreationString = p.Datecreation.ToString("dd/MM/yyyy HH:mm"),
                        Createdby = p.Createdby,
                        StatusPosCode = p.StatusPosCode,
                        Posid = p.Posid,
                        Serialnumber = p.Serialnumber,
                        Locationcid = p.Locationid,
                        Description = p.Description
                    })
                    .FirstOrDefaultAsync(e=> e.Posid == id);


                return dbresult;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return  null;
            }
        }
        // creer POS HISTORY
        public async Task<Models.Tms.CreateTmsResultModel> CreatePoshistory(Models.Tms.PoshistoryMd poshistory)
        {
            try
            {
                List<Db.Poshistory> poshistories = new List<Db.Poshistory>();

                if (poshistory.SerialNumberList != null && poshistory.SerialNumberList.Count > 0)
                {
                    poshistories = poshistory.SerialNumberList.Select(e => new Db.Poshistory
                    {

                        Action = poshistory.Action,
                        Dateaction = poshistory.Dateaction,
                        Poshistoryid = Guid.NewGuid(),
                        Username = poshistory.Username,
                        Serialnumber = e,
                        Description = poshistory.Description

                    }).ToList();
                }
                else if (poshistory.PosCodeList != null && poshistory.PosCodeList.Count > 0)
                {
                    var poslist = await dbContext.Pos.Where(e => poshistory.PosCodeList.Contains(e.Posid)).Select(r => r.Serialnumber).ToListAsync();
                    poshistories = poslist.Select(e => new Db.Poshistory
                    {

                        Action = poshistory.Action,
                        Dateaction = poshistory.Dateaction,
                        Poshistoryid = Guid.NewGuid(),
                        Username = poshistory.Username,
                        Serialnumber = e,
                        Description = poshistory.Description

                    }).ToList();
                }


                dbContext.Poshistory.AddRange(poshistories);
                await dbContext.SaveChangesAsync();
                return new CreateTmsResultModel { IsSuccess = true, ResultCode = "200", Message = "Pos history créé" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CreateTmsResultModel { IsSuccess = false, Message = "Erreur survenue" };
            }
        }

        //liste de tous les  POSHistories
        public async Task<List<Models.Tms.PoshistoryMd>> GetAllListPoshistories()
        {

            List<Models.Tms.PoshistoryMd> res = new();

            try
            {
                var result = await dbContext.Poshistory
              .Select(p => new Models.Tms.PoshistoryMd
              {

                  Serialnumber = p.Serialnumber,
                  Action = p.Action,
                  Dateaction = p.Dateaction,
                  Poshistoryid = p.Poshistoryid,
                  Username = p.Username,
                  Description = p.Description

              }).ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return res;
            }

        }
        public async Task<List<Models.Tms.PoshistoryMd>> SearchPoshistories(ModelSearchStats modelSearchStats)
        {

            List<Models.Tms.PoshistoryMd> res = new ();

            try
            {
                var r = await dbContext.Poshistory.ToListAsync();

                var result = await dbContext.Poshistory.Where(o => (modelSearchStats.datedebut.Date <= o.Dateaction.Date && o.Dateaction.Date <= modelSearchStats.datefin.Date))
              .Select(p => new Models.Tms.PoshistoryMd
              {

                  Serialnumber = p.Serialnumber,
                  Action = p.Action,
                  Dateaction = p.Dateaction,
                  DateactionString = p.Dateaction.ToString("dd/MM/yyyy HH:mm"),
                  Poshistoryid = p.Poshistoryid,
                  Username = p.Username,
                  Description = p.Description

              }).ToListAsync();



                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return res;
            }

        }

        // creer POS
        public async Task<Models.Tms.CreateTmsResultModel> CreatePos(Models.Tms.PosMd pos)
        {
            try
            {
                bool SimcardExist = false;

                bool SNexist = dbContext.Pos.Any(e => e.Serialnumber == pos.Serialnumber);

                if (pos.Imei != null && pos.Imei != string.Empty)
                {
                    SimcardExist = dbContext.Pos.Any(e => e.Imei == pos.Imei);
                }

                if (SimcardExist)
                {
                    return new CreateTmsResultModel { IsSuccess = false, ResultCode = "101", Message = "IMEI existe déjà" };
                }
                else if (SNexist)
                {
                    return new CreateTmsResultModel { IsSuccess = false, ResultCode = "102", Message = "SN: " + pos.Serialnumber + ",Le numéro de série existe déjà" };
                }
                var nepos = new Db.Pos
                {
                    Imei = pos.Imei,
                    Description = pos.Description,
                    StatusPosCode = pos.StatusPosCode,
                    Posid = await LoginGenerated(),
                    Serialnumber = pos.Serialnumber,
                    Createdby = pos.Createdby,
                    Updateby = string.Empty,
                    Datecreation = DateTime.Now, Dateupdate = DateTime.Now,
                     Isaffiliated = false, 

                };

                var poshistory = new Db.Poshistory
                {
                    Serialnumber = pos.Serialnumber,
                    Dateaction = DateTime.Now,
                    Poshistoryid = Guid.NewGuid(), Description = string.Empty,
                    Username = pos.Createdby,
                    Action = "Ajout d'un nouveau POS",

                };
                dbContext.Poshistory.Add(poshistory);
                dbContext.Pos.Add(nepos);
                await dbContext.SaveChangesAsync();
                return new CreateTmsResultModel { IsSuccess = true, ResultCode = "200", Message = "POS créé" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CreateTmsResultModel { IsSuccess = false, Message = "Erreur survenue" };
            }
        }
        private async Task<string> LoginGenerated()
        {
            try
            {
                decimal value = 1.0M;
                decimal valueCounter = 0.0M;
                var counter = await dbContext.Counteraccount.OrderBy(ca => ca.Alphabet).Where(c => c.Limit == false).FirstOrDefaultAsync();

                if (counter.Number < ValueCounter.MaxValue)
                {
                    valueCounter = counter.Number;
                    var res = Decimal.Add(counter.Number, value);
                    counter.Number = res;

                    dbContext.Update(counter);
                    dbContext.SaveChanges();

                }
                else if (counter.Number == ValueCounter.MaxValue)
                {
                    counter.Limit = true;
                    dbContext.Update(counter);
                    dbContext.SaveChanges();

                    return counter.Alphabet + (Decimal.ToInt32(counter.Number)).ToString("D5");
                }
                return counter.Alphabet + (Decimal.ToInt32(valueCounter)).ToString("D5");

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return string.Empty;
            }
        }
        // create multi POS
        public async Task<Models.Tms.CreateTmsResultModel> CreateMultiPos(MultiPos multiPos)
        {
            try
            {
                List<Db.Pos> poslist = new List<Db.Pos>();
                List<string> posstring = multiPos.Pos.Select(a => a.Serialnumber).ToList();
                List<string> imeistring = multiPos.Pos.Select(a => a.Imei).ToList();

                var pr = await dbContext.Pos.Where(e => posstring.Contains(e.Serialnumber)).FirstOrDefaultAsync();
                if (pr != null)
                {
                    return new CreateTmsResultModel { IsSuccess = false, ResultCode = "102", Message = $"Le numéro de série {pr.Serialnumber} existe déjà. \n Reprenez l'importation." };
                }
              
                foreach (var pos in multiPos.Pos)
                {
                    var md = new Db.Pos
                    {
                        Imei = pos.Imei,
                        Description = string.Empty,
                        StatusPosCode = pos.StatusPosCode,
                        Posid = await LoginGenerated(),
                        Serialnumber = pos.Serialnumber,
                         Isaffiliated = false,
                          Dateupdate = DateTime.Now,
                           Updateby = string.Empty,
                        Createdby = multiPos.Createdby,
                        Datecreation = DateTime.Now,

                    };
                    poslist.Add(md);
                }



                var poshistory = new Db.Poshistory
                {
                    Serialnumber = string.Empty,
                    Dateaction = DateTime.Now,
                    Poshistoryid = Guid.NewGuid(),
                    Description = string.Empty, 
                    Username = multiPos.Createdby,
                    Action = "Importation de nouveaux POS",

                };
                dbContext.Poshistory.Add(poshistory);
                dbContext.AddRange(poslist);
                await dbContext.SaveChangesAsync();

                return new CreateTmsResultModel { IsSuccess = true, ResultCode = "200", Message = "POS créé" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateTmsResultModel { IsSuccess = false, Message = "Erreur survenue." };
            }
        }
        //update POS
        public async Task<CreateTmsResultModel> UpdatePos(Models.Tms.PosMd pos)
        {
            try
            {
                var agentVerifExist = await dbContext.Pos.FirstOrDefaultAsync(e => e.Posid == pos.Posid);
                if (agentVerifExist == null)
                {
                    return new CreateTmsResultModel { IsSuccess = false, Message = "Ce terminal n'existe pas." };
                }
                agentVerifExist.Updateby = pos.Updateby ?? string.Empty;
                agentVerifExist.Serialnumber = pos.Serialnumber;
                agentVerifExist.Dateupdate = DateTime.Now;
                agentVerifExist.Description = pos.Description?? string.Empty;
                agentVerifExist.StatusPosCode = pos.StatusPosCode;
                pos.Dateupdate = DateTime.Now;
                var poshistory = new Db.Poshistory
                {
                    Serialnumber = pos.Serialnumber,
                    Dateaction = DateTime.Now,
                    Poshistoryid = Guid.NewGuid(),
                    Username = pos.Updateby ?? string.Empty,
                    Action = pos.Action,
                    Description = pos.Description ?? string.Empty ,

                };
                dbContext.Poshistory.Add(poshistory);
                await dbContext.SaveChangesAsync();
                return new CreateTmsResultModel { IsSuccess = true, Message = "POS mis à jour" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateTmsResultModel { IsSuccess = false, Message = "Erreur survenue." };
            }

        }
        //Affiliation POS multi
        public async Task<CreateTmsResultModel> AffiliationPosagentmulti(List<PosMd> listpos)
        {
            try
            {

                foreach (var pos in listpos)
                {
                    var posupdate = await dbContext.Pos.FirstOrDefaultAsync(p => p.Posid == pos.Posid);

                    if (posupdate == null)
                    {
                        return new CreateTmsResultModel { IsSuccess = false, Message = $"Le code {pos.Posid} n'est pas enregistré." };
                    }

                    posupdate.StatusPosCode = StatusPosCode.EnService;
                    posupdate.Locationid = pos.Locationcid;
                    posupdate.Isaffiliated = pos.Isaffiliated;
                    posupdate.Updateby = pos.Createdby;
                    posupdate.Dateupdate = DateTime.Now;

                }

                await dbContext.SaveChangesAsync();
                return new CreateTmsResultModel { IsSuccess = true, Message = "POS mis à jour" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CreateTmsResultModel { IsSuccess = false, Message = "Erreur survenue." };

            }

        }

        // Delete Affiliation

        public async Task<CreateTmsResultModel> DeleteAffiliationPosagent(List<PosMd> pos)
        {
            try
            {
                List<string> ids = pos.Select(e => e.Posid).ToList();
                var agentVerifExist = await dbContext.Pos.Where(e => ids.Contains(e.Posid)).FirstOrDefaultAsync();
                if (agentVerifExist == null)
                {
                    return new CreateTmsResultModel { IsSuccess = false, Message = "Ces terminaux n'existe pas." };
                }

                var listpos = await dbContext.Pos.Where(e => ids.Contains(e.Posid)).ToListAsync();
                listpos.ForEach(posupdate =>
                {
                    posupdate.StatusPosCode = StatusPosCode.EnService;
                    posupdate.Isaffiliated = false;
                    posupdate.Dateupdate = DateTime.Now;
                    posupdate.Locationid = null;
                });

                await dbContext.SaveChangesAsync();
                return new CreateTmsResultModel { IsSuccess = true, Message = "POS mis à jour" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateTmsResultModel { IsSuccess = false, Message = "Erreur survenue" };

            }

        }
        //liste de POS non affectés
        public async Task<(bool value, IEnumerable<PosMd> pos)> GetListPosNotAffilied()
        {
            try
            {
                var result = await dbContext.Pos.Include(c => c.StatusPosCodeNavigation).
              Select(p => new Models.Tms.PosMd
              {
                  Imei = p.Imei,
                  Locationname = p.StatusPosCodeNavigation.Value,
                  StatusPosCode = p.StatusPosCode,
                  Posid = p.Posid,
                  Serialnumber = p.Serialnumber,
                  Dateupdate = p.Dateupdate,
                  Createdby = p.Createdby,
                  Locationcid = p.Locationid,
                  Datecreation = p.Datecreation,
                  DatecreationString = p.Datecreation.ToString("dd/MM/yyyy HH:mm"),
                  Description = p.Description

              }).Where(t => t.Locationcid == null && t.StatusPosCode != StatusPosCode.Enpanne)
              .ToListAsync();

                return (true, result);

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<PosMd>());
            }

        }
        // get POS by posid
        public async Task<(bool value, PosMd)> GetPosById(string posid)
        {
            try
            {
                var pos = await dbContext.Pos.FirstOrDefaultAsync(e => e.Posid == posid);

                if (pos != null)
                {
                    var result = new PosMd
                    {
                        Serialnumber = pos.Serialnumber,
                        Imei = pos.Imei,
                        Posid = pos.Posid,
                        Createdby = pos.Createdby,
                        Datecreation = pos.Datecreation,
                        Isaffiliated = pos.Isaffiliated,
                        Locationcid = pos.Locationid,
                        StatusPosCode = pos.StatusPosCode
                    };
                    return (true, result);
                }


                return (false, null);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, null);
            }
        }
        public async Task<(bool IsSucces, IEnumerable<StatusPosMd> statusPosMds)> GetStatusPos()
        {
            try
            {
                var result = await dbContext.StatusPos
                    .Select(e=> new StatusPosMd
                    {
                         StatusPosCode= e.StatusPosCode,
                          Value = e.Value
                    })
                    .ToListAsync();
             
                return (true, result);
               
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<StatusPosMd>());

            }
        }
        public async Task<(bool value, IEnumerable<PosMd> pos)> SearchPos(ModelSearchStats modelSearchStats)
        {

            try
            {

                var query = await dbContext.Pos.Include(c => c.StatusPosCodeNavigation).ToListAsync();

                if ( modelSearchStats.LocationId != System.Guid.Empty)
                {
                    query = query.Where(e => e.Locationid == modelSearchStats.LocationId).ToList();
                }
                if (!string.IsNullOrWhiteSpace(modelSearchStats.Login))
                {
                    query = query.Where(e => e.Createdby == modelSearchStats.Login).ToList();
                }

                if (!string.IsNullOrWhiteSpace(modelSearchStats.SerialNumber) )
                {
                    query = query.Where(e => e.Serialnumber == modelSearchStats.SerialNumber).ToList();
                }

                if (modelSearchStats.SerachByDate)
                {
                    query = query.Where(e => e.Datecreation.Date >= modelSearchStats.datedebut.Date && e.Datecreation.Date <= modelSearchStats.datefin.Date ).ToList();
                
                }


                var result = query.Select(p => new Models.Tms.PosMd
                {
                    Imei = p.Imei,
                    Locationname = p.StatusPosCodeNavigation.Value,
                    Datecreation = p.Datecreation,
                    DatecreationString = p.Datecreation.ToString("dd/MM/yyyy HH:mm"),
                    Createdby = p.Createdby,
                    StatusPosCode = p.StatusPosCode,
                    Posid = p.Posid,
                    Serialnumber = p.Serialnumber,
                    Locationcid = p.Locationid,
                    Description = p.Description

                }).ToList();

             
                return (true, result);
              
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<PosMd>());
            }
        }
        public async Task<List<PosMd>> GetMultiPos(List<PosMd> pos)
        {
            try
            {
                List<string> posstring = pos.Select(e => e.Posid).ToList();
                var result = await dbContext.Pos.Include(c => c.StatusPosCodeNavigation)
                                  .Where(e => posstring.Contains(e.Posid))
                                  .Select(p => new PosMd
                                  {
                                      Imei = p.Imei,
                                      Locationname = p.StatusPosCodeNavigation.Value,
                                      StatusPosCode = p.StatusPosCode,
                                      Posid = p.Posid,
                                      Datecreation = p.Datecreation,
                                      DatecreationString = p.Datecreation.ToString("dd/MM/yyyy HH:mm"),
                                      Serialnumber = p.Serialnumber,
                                      Locationcid = p.Locationid,
                                      Description = p.Description

                                  }).ToListAsync();

                return result;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<PosMd>();
            }
        }
    }
}
