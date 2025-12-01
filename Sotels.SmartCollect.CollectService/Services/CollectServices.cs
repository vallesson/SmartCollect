using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sotels.SmartCollect.CollectService.Db;
using Sotels.SmartCollect.CollectService.Interfaces;
using Sotels.SmartCollect.CollectService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Sotels.SmartCollect.CollectService.Consts.Constants;

namespace Sotels.SmartCollect.CollectService.Services
{
    public class CollectServices : ICollect
    {
        private readonly IMember imember;
        private readonly IMapper mapper;
        private readonly ILogger<CollectServices> logger;
        private readonly sc_collectContext dbcontext;
        public CollectServices(sc_collectContext dbcontext, ILogger<CollectServices> logger, IMapper mapper, IMember imember)
        {
            this.dbcontext = dbcontext;
            this.logger = logger;
            this.mapper = mapper;
            this.imember = imember;
        }



        public async Task<ZoneResultModel> CreateZone(Models.Zone zone)
        {
            try
            {

                Db.Zone zone1 = new Db.Zone
                {
                    Name = zone.Name,
                    Zonecode = zone.Zonecode
                };
                dbcontext.Zone.Add(zone1);
                await dbcontext.SaveChangesAsync();
                return new ZoneResultModel { IsSuccess = true, Message = "Effectué", ZoneCode = zone1.Zonecode };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new ZoneResultModel { IsSuccess = false, ZoneCode = null, Message = "Erreur" };
            }
        }



        // all zones
        public async Task<(bool IsSuccess, IEnumerable<Models.Zone> zones)> GetAllZone()
        {
            try
            {
                var resZoneExist = dbcontext.Zone.Any();
                if (resZoneExist)
                {
                    var zones = await dbcontext.Zone.ToListAsync();
                    var resultZones = mapper.Map<IEnumerable<Db.Zone>, IEnumerable<Models.Zone>>(zones);

                    return (true, resultZones);
                }
                else
                {
                    return (false, null);
                }

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return (false, null);
            }
        }


        // get une zone
        public async Task<(bool IsSuccess, Models.Zone zone)> GetOneZone(string id)
        {
            try
            {
                var resZoneExist = dbcontext.Zone.Any(c => c.Zonecode == id);
                if (resZoneExist)
                {
                    var SingleZone = await dbcontext.Zone.SingleAsync(z => z.Zonecode == id);
                    var resultZones = mapper.Map<Db.Zone, Models.Zone>(SingleZone);

                    return (true, resultZones);
                }
                else
                {
                    return (false, null);
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, null);
            }
        }

        public async Task<ZoneResultModel> UpdateZone(Models.Zone zone)
        {
            try
            {
                bool zoneVerifExist = dbcontext.Zone.Any(e => e.Zonecode == zone.Zonecode);
                if (zoneVerifExist)
                {

                    Db.Zone zone1 = new Db.Zone
                    {
                        Name = zone.Name,
                        Zonecode = zone.Zonecode
                    };
                    dbcontext.Entry(zone1).State = EntityState.Modified;
                    await dbcontext.SaveChangesAsync();
                    return new ZoneResultModel { IsSuccess = true, Message = "Effectué", ZoneCode = zone1.Zonecode };
                }
                else
                {
                    return new ZoneResultModel { IsSuccess = false, ZoneCode = null, Message = "Zone existe pas" };
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new ZoneResultModel { IsSuccess = false, ZoneCode = null, Message = "Erreur" };
            }
        }


        //----------------------------------------------------------------------------------------------------------------//
        // collect multiple

        public async Task<CollectResultModel> CreateMultiplCollect(List<Models.Collect> listcollect)
        {
            try
            {
                foreach (var coll in listcollect)
                {

                    for (int i = 1; i <= coll.Cycledaycount; i++)
                    {
                        // recuperation des info du cycle 
                        ExpCreatDatesCyclesModel dateCycle = await imember.GetDatesCycles(coll.Collectcycleid);

                        if (GetCountCollect(coll.Memberid, coll.Collectcycleid) < dateCycle.Cycledaycount || dateCycle.Isclosed == false)
                        {
                            if (dateCycle.Stake != null)
                            {

                                // verification si montant total payé est inferieur au montant à payer

                                if (GetTotalAmountPaid(coll.Memberid, coll.Collectcycleid, dateCycle.Stake) < GetTotalAmountToPaid(dateCycle.Cycledaycount, dateCycle.Stake))
                                {
                                    Db.Collect collect1 = new Db.Collect
                                    {
                                        Collectid = Guid.NewGuid(),
                                        Memberid = coll.Memberid,
                                        Collectorid = coll.Collectorid,
                                        Syncdate = DateTime.Now,
                                        Syncedby = string.Empty,
                                        Collectdate = DateTime.Now,
                                        Collectcycleid = coll.Collectcycleid,
                                        Collectedamount = (decimal)dateCycle.Stake

                                    };

                                    dbcontext.Collect.Add(collect1);
                                    await dbcontext.SaveChangesAsync();

                                }
                                else
                                {
                                    return new CollectResultModel { IsSuccess = false, Message = "Impossible" };
                                }

                            }

                            else
                            {

                                // cas ou le montant vient du telephone

                                Db.Collect collect1 = new Db.Collect
                                {
                                    Collectid = Guid.NewGuid(),
                                    Memberid = coll.Memberid,
                                    Collectorid = coll.Collectcycleid,
                                    Syncdate = DateTime.Now,
                                    Syncedby = string.Empty,
                                    Collectdate = DateTime.Now,
                                    Collectcycleid = coll.Collectcycleid,
                                    Collectedamount = coll.Collectedamount

                                };
                                dbcontext.Collect.Add(collect1);
                                await dbcontext.SaveChangesAsync();
                                
                            }

                        }
                        else
                        {
                            return new CollectResultModel { IsSuccess = false, Message = "Impossible" };
                        }

                    }
                }
                return new CollectResultModel { IsSuccess = true, Message = "Effectué." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectResultModel { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        // collect

        public async Task<CollectResultModel> CreateCollect(Models.Collect coll)
        {
            try
            {
                for (int i = 1; i <= coll.Cycledaycount; i++)
                {
                    // Récupération des informations du cycle 
                    var dateCycle = await imember.GetDatesCycles(coll.Collectcycleid);
                    if (dateCycle == null)
                    {
                        return new CollectResultModel { IsSuccess = false, Message = "Cycle non trouvé." };
                    }

                    if (dateCycle.Isclosed)
                    {
                        return new CollectResultModel { IsSuccess = false, Message = "Ce cycle est fermé." };
                    }

                    if (GetCountCollect(coll.Memberid, coll.Collectcycleid) >= dateCycle.Cycledaycount)
                    {
                        return new CollectResultModel { IsSuccess = false, Message = "Impossible d'ajouter plus de collectes pour ce cycle." };
                    }

                    decimal totalAmountPaid = GetTotalAmountPaid(coll.Memberid, coll.Collectcycleid, dateCycle.Stake);
                    decimal totalAmountToPay = GetTotalAmountToPaid(dateCycle.Cycledaycount, dateCycle.Stake);

                    // Vérification du montant à payer
                    if (dateCycle.Stake.HasValue && totalAmountPaid >= totalAmountToPay)
                    {
                        return new CollectResultModel { IsSuccess = false, Message = "Ce cycle a déjà été payé." };
                    }

                    // Création d'une nouvelle collecte
                    var newCollect = new Db.Collect
                    {
                        Collectid = Guid.NewGuid(),
                        Memberid = coll.Memberid,
                        Collectorid = coll.Collectorid,
                        Syncdate = DateTime.UtcNow,
                        Syncedby = string.Empty,
                        Collectdate = DateTime.UtcNow,
                        Collectcycleid = coll.Collectcycleid,
                        Collectedamount = dateCycle.Stake ?? coll.Collectedamount
                    };

                    dbcontext.Collect.Add(newCollect);
                    await dbcontext.SaveChangesAsync();

                    // Vérification si toutes les collectes sont payées pour fermer le cycle
                    if (dateCycle.Stake.HasValue && (totalAmountPaid + newCollect.Collectedamount) >= totalAmountToPay)
                    {
                        await imember.CloseMemberCycle(new CloseCycleMd
                        {
                            Memberid = coll.Memberid,
                            Collectcycleid = coll.Collectcycleid
                        });
                    }
                }

                return new CollectResultModel { IsSuccess = true, Message = "Collecte enregistrée avec succès." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Erreur lors de la création de la collecte.");
                return new CollectResultModel { IsSuccess = false, Message = "Une erreur est survenue lors de l'enregistrement." };
            }
        }




        private async Task<bool> CollectSameDayAsync(Guid Idmember, Guid CollectcycleId)
        {
            // recuperation de la derniere collect  du cycle du membre
            var LastCollectInsert = await dbcontext.Collect.Where(c => c.Memberid == Idmember && c.Collectcycleid == CollectcycleId).LastAsync();

            // verification si la date de la derniere collecte est aujourdhui
            if (LastCollectInsert.Collectdate <= DateTime.Today)
            {
                return false;
            }
            return true;
            // renvoyer un false si c'est egale
        }


        private int GetTotalAmountPaid(Guid Idmember, Guid CollectcycleId, decimal? stake)
        {
            // nombre de collecte effectué
            int CountCollect = dbcontext.Collect.Count(c => c.Memberid == Idmember && c.Collectcycleid == CollectcycleId);
            // recuperation du montant déjà payé
            int totalAmountPaid = CountCollect * Convert.ToInt32(stake);
            return totalAmountPaid;

        }

        private int GetCountCollect(Guid Idmember, Guid CollectcycleId)
        {
            // nombre de collecte effectué
            int CountCollect = dbcontext.Collect.Count(c => c.Memberid == Idmember && c.Collectcycleid == CollectcycleId);
            return CountCollect;

        }

        private int GetTotalAmountToPaid(int cycldaycount, decimal? stake)
        {
            // montant à payer
            int totalAmountToPaid = cycldaycount * Convert.ToInt32(stake);
            return totalAmountToPaid;

        }

        public int GetCollectCountAsync(CollectCountModel collectCountModel)
        {
            int CountCollect = dbcontext.Collect.Count(c => c.Memberid == collectCountModel.Idmember && c.Collectcycleid == collectCountModel.CollectcycleId);
            return CountCollect;
        }

        public async Task<List<Member>> GetCollectsCyclePaidCount(List<Member> members)
        {

            try
            {

                foreach (var member in members)
                {
                    var result = member.Collectcycle.Select(e => new Collectcycle
                    {
                        Collectcycleid = e.Collectcycleid,
                        Cycledaycount = e.Cycledaycount,
                        Cyclesubscriptiondate = e.Cyclesubscriptiondate,
                        Isclosed = e.Isclosed,
                        Memberid = e.Memberid,
                        IsTontine = e.IsTontine,
                        ActivityId = e.ActivityId,
                        Name = e.Name,
                        Negociatedcomission = e.Negociatedcomission,
                        Stake = e.Stake,
                        CycledayPaidcount = GetCollectCountAsync(new CollectCountModel { CollectcycleId = e.Collectcycleid, Idmember = e.Memberid })
                    }).ToList();

                    member.Collectcycle = result;
                }

                return members;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
        }
    }
}
