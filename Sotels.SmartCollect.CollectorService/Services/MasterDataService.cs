using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Sotels.SmartCollect.CollectorService.Db;
using Sotels.SmartCollect.CollectorService.Interfaces;
using Sotels.SmartCollect.CollectorService.Models;
using Sotels.SmartCollect.CollectorService.Models.Tms;
using static System.Reflection.Metadata.BlobBuilder;

namespace Sotels.SmartCollect.CollectorService.Services
{
    public class MasterDataService : IMasterData
    {
        private readonly IMapper mapper;
        private readonly ILogger<MasterDataService> logger;
        private readonly sc_collectorContext dbcontxt;
        private TmsServices _tmsServices;
        public MasterDataService(sc_collectorContext dbcontxt, ILogger<MasterDataService> logger, IMapper mapper, TmsServices services)
        {
            this.dbcontxt = dbcontxt;
            this.logger = logger;
            this._tmsServices = services;
            this.mapper = mapper;
        }




        public async Task<CollectorModelResult> CreateZones(Models.Zone zone)
        {

            try
            {

                bool existe = await dbcontxt.Zone.AnyAsync(e => e.Name == zone.Name);
                if (existe)
                {
                    return new CollectorModelResult { IsSuccess = false, Message = "Le nom existe déjà" };
                }
                zone.Zonecode = await LoginGenerated();
                var zonedb = mapper.Map<Models.Zone, Db.Zone>(zone);

                dbcontxt.Add(zonedb);
                await dbcontxt.SaveChangesAsync();
                return new CollectorModelResult { IsSuccess = true, Message = "Zone créée." };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<List<Db.Agency>> GetAgencyByLocation(Guid locationid)
        {
            try
            {
                var agecies = await dbcontxt.Agency.Where(e => e.Locationid == locationid).ToListAsync();
                return agecies;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Db.Agency>();
            }
        }

        public async Task<List<Models.Zone>> GetZoneByAgency(Guid agencyid)
        {
            try
            {
                var zones = await dbcontxt.Zone.Where(e => e.Agencyid == agencyid)
                    .Select(zne => new Models.Zone
                    {
                     Agencyid = zne.Agencyid,
                     Zonecode = zne.Zonecode,
                     Name   = zne.Name
                    }).ToListAsync();
            
                return zones;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Zone>();
            }
        }
        
        
        public async Task<Models.Zone> GetSingleZone(string code)
        {
            try
            {
                var zon = await dbcontxt.Zone.FirstOrDefaultAsync(e => e.Zonecode == code);
                if (zon != null)
                {
                    var zone = mapper.Map<Db.Zone, Models.Zone>(zon);
                    return zone;
                }
                return null;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
        }

        public async Task<List<Models.Collector>> GetZoneCollectors(string code)
        {
            try
            {
                var listzonesCollect = new List<Models.Collector>();
                var collzon = await dbcontxt.Collectorzones.Where(e => e.Zonecode == code).ToListAsync();

                if (collzon.Any())
                {
                    listzonesCollect = await (from col in dbcontxt.Collector
                                              join od in dbcontxt.Collectorzones on col.Collectorid equals od.Collectorid
                                              select new
                                              {
                                                  od.Zonecode,
                                                  od.Collectorid,
                                                  col.Name,
                                                  col.Tel1,
                                                  col.Email,
                                                  col.Contactpersonfirstname,
                                                  col.Contactpersonlastname,
                                              })
                                          .Where(o => o.Zonecode == code)
                                         .Select(e =>
                                         new Models.Collector
                                         {
                                             Name = e.Name,
                                             Contactpersonlastname = e.Contactpersonlastname,
                                             Email = e.Email,
                                             Tel1 = e.Tel1,
                                             Contactpersonfirstname = e.Contactpersonfirstname
                                         }).ToListAsync();
                }


                return listzonesCollect;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Collector>();
            }
        }

        public async Task<List<Models.Zone>> GetZones()
        {
            try
            {
                List<Models.Zone> zones = new List<Models.Zone>();
                var zoneList = await dbcontxt.Zone.Include(e => e.Agency).ToListAsync();

                if (zoneList != null)
                {
                    List<string> litpos = zoneList.Select(e => e.Zonecode).ToList();
                    foreach (var zone in zoneList)
                    {
                        var listzonesCollect = await (from cl in dbcontxt.Collector
                                                      join cz in dbcontxt.Collectorzones on cl.Collectorid equals cz.Collectorid
                                                      select new
                                                      {
                                                          cz.Zonecode,
                                                          cl.Collectorid,
                                                          cl.Contactpersonfirstname,
                                                          cl.Contactpersonlastname
                                                      })
                                                      .Where(e => e.Zonecode == zone.Zonecode)
                                                         .Select(e =>
                                                         new Models.Zone
                                                         {
                                                             AgencyName = zone.Agency.Name,
                                                             Name = zone.Name,
                                                             Zonecode = e.Zonecode,
                                                             Agencyid = zone.Agencyid,
                                                             CollectorName = $"{e.Contactpersonlastname} {e.Contactpersonfirstname}",
                                                             StatusString = zone.Isaffiliated == true ? "Affecté" : "Non affecté"
                                                         }).FirstOrDefaultAsync();

                        if (listzonesCollect != null)
                        {
                            zones.Add(listzonesCollect);
                        }
                        else
                        {
                            var md = new Models.Zone
                            {
                                AgencyName = zone.Agency.Name,
                                Name = zone.Name,
                                Zonecode = zone.Zonecode,
                                Agencyid = zone.Agencyid,
                                CollectorName = string.Empty,
                                StatusString = zone.Isaffiliated == true ? "Affecté" : "Non affecté"
                            };
                            zones.Add(md);
                        }


                    }

                    return zones;
                }
                return zones;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Zone>();
            }
        }

        public async Task<CollectorModelResult> UpdateZone(Models.Zone zone)
        {
            try
            {
                var zon = await dbcontxt.Zone.FirstOrDefaultAsync(e => e.Zonecode == zone.Zonecode);
                if (zon != null)
                {
                    zon.Name = zone.Name;
                    zon.Agencyid = zone.Agencyid;
                    await dbcontxt.SaveChangesAsync();
                    return new CollectorModelResult { IsSuccess = true, Message = "Modification effectuée." };
                }
                return new CollectorModelResult { IsSuccess = false, Message = "La zone n'existe pas." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        private async Task<string> LoginGenerated()
        {
            try
            {
                decimal value = 1.0M;
                decimal valueCounter = 0.0M;
                var counter = await dbcontxt.Counteraccount.OrderBy(ca => ca.Alphabet).Where(c => c.Limit == false).FirstOrDefaultAsync();

                if (counter != null && counter.Number < Const.ValueCounter.MaxValue)
                {
                    valueCounter = counter.Number;
                    var res = Decimal.Add(counter.Number, value);
                    counter.Number = res;

                    dbcontxt.Update(counter);
                    await dbcontxt.SaveChangesAsync();

                }
                else if (counter != null && counter.Number == Const.ValueCounter.MaxValue)
                {
                    counter.Limit = true;
                    dbcontxt.Update(counter);
                    await dbcontxt.SaveChangesAsync();

                    return counter.Alphabet + (Decimal.ToInt32(counter.Number)).ToString("D5");
                }
                return counter.Alphabet + (Decimal.ToInt32(valueCounter)).ToString("D5");

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return string.Empty;
            }
        }


        #region Location

        public async Task<List<LocationMd>> GetListLocation(int parentid)
        {
            try
            {
                var res = await dbcontxt.Location.Where(e => e.Parentid == parentid).Select(x => new LocationMd
                {
                    Name = x.Name,
                    Locationid = x.Locationid,
                    Datecreation = x.Datecreation,
                    Parentid = x.Parentid,
                    Createdby = x.Createdby,
                    Dateupdate = x.Dateupdate
                }).OrderBy(e => e.Name).ToListAsync();
                return res;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<LocationMd>();
            }
        }
        public async Task<Models.LocationMd> GetSingleLocation(Guid Locationid)
        {
            try
            {
                var location = await dbcontxt.Location.FirstOrDefaultAsync(e => e.Locationid == Locationid);
                if (location != null)
                {
                    var res = new LocationMd
                    {
                        Createdby = location.Createdby,
                        Datecreation = location.Datecreation,
                        Dateupdate = location.Dateupdate,
                        Locationid = Locationid,
                        Parentid = location.Parentid,
                        Name = location.Name,
                        Updateby = location.Updateby
                    };

                    return res;
                }


                return new LocationMd();

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
        }

        public async Task<CollectorModelResult> CreateLocation(LocationMd locationMd)
        {
            try
            {

                bool existe = await dbcontxt.Location.AnyAsync(e => e.Name == locationMd.Name);
                if (existe)
                {
                    return new CollectorModelResult { IsSuccess = false, Message = "Le nom existe déjà" };
                }

                var ldb = new Db.Location
                {
                    Datecreation = DateTime.Now,
                    Locationid = Guid.NewGuid(),
                    Name = locationMd.Name,
                    Createdby = locationMd.Createdby,
                    Parentid = locationMd.Parentid
                };

                dbcontxt.Add(ldb);
                await dbcontxt.SaveChangesAsync();
                return new CollectorModelResult { IsSuccess = true, Message = "Siège crée." };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<CollectorModelResult> UpdateLocation(LocationMd locationMd)
        {
            try
            {
                var location = await dbcontxt.Location.FirstOrDefaultAsync(e => e.Locationid == locationMd.Locationid);
                if (location != null)
                {
                    location.Name = locationMd.Name;
                    location.Updateby = locationMd.Updateby;
                    location.Dateupdate = DateTime.Now;
                    await dbcontxt.SaveChangesAsync();
                    return new CollectorModelResult { IsSuccess = true, Message = "Modification effectuée." };
                }
                return new CollectorModelResult { IsSuccess = false, Message = "Le siège n'existe pas." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }


        public async Task<List<Models.Agency>> GetAgencies()
        {
            try
            {
                var res = await dbcontxt.Agency.Include(e => e.Location).Select(x => new Models.Agency
                {
                    Name = x.Name,
                    Locationid = x.Locationid,
                    Agencyid = x.Agencyid,
                    LocationName = x.Location.Name,
                    Datecreation = x.Datecreation,
                    Createdby = x.Createdby,
                    Dateupdate = x.Dateupdate,
                    Updateby = x.Updateby
                }).OrderBy(e => e.Name).ToListAsync();
                return res;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Agency>();
            }
        }

        public async Task<Models.Agency> GetSingleAgency(Guid agencyid)
        {
            try
            {
                var agency = await dbcontxt.Agency.FirstOrDefaultAsync(e => e.Agencyid == agencyid);
                if (agency != null)
                {
                    var res = new Models.Agency
                    {
                        Createdby = agency.Createdby,
                        Datecreation = agency.Datecreation,
                        Dateupdate = agency.Dateupdate,
                        Agencyid = agencyid,
                        Name = agency.Name,
                        Locationid = agency.Locationid,
                        Updateby = agency.Updateby
                    };

                    return res;
                }


                return new Models.Agency();

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
        }

        public async Task<CollectorModelResult> CreateAgency(Models.Agency agency)
        {
            try
            {

                bool existe = await dbcontxt.Agency.AnyAsync(e => e.Name == agency.Name);
                if (existe)
                {
                    return new CollectorModelResult { IsSuccess = false, Message = "Le nom existe déjà" };
                }

                var ldb = new Db.Agency
                {
                    Datecreation = DateTime.Now,
                    Agencyid = Guid.NewGuid(),
                    Locationid = agency.Locationid,
                    Name = agency.Name,
                    Createdby = agency.Createdby, Updateby = string.Empty
                };

                dbcontxt.Add(ldb);
                await dbcontxt.SaveChangesAsync();
                return new CollectorModelResult { IsSuccess = true, Message = "Siège crée." };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<CollectorModelResult> UpdateAgency(Models.Agency agencymd)
        {
            try
            {
                var agency = await dbcontxt.Agency.FirstOrDefaultAsync(e => e.Agencyid == agencymd.Agencyid);
                if (agency != null)
                {
                    agency.Name = agencymd.Name;
                    agency.Updateby = agencymd.Updateby;
                    agency.Dateupdate = DateTime.Now;
                    agency.Locationid = agencymd.Locationid;
                    await dbcontxt.SaveChangesAsync();
                    return new CollectorModelResult { IsSuccess = true, Message = "Modification effectuée." };
                }
                return new CollectorModelResult { IsSuccess = false, Message = "L'agence n'existe pas." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }
        #endregion

        #region Gestion TMS
        public async Task<List<LocationAgencyTpe>> GetAllLocationAgencyTpe(ModelSearchStats modelSearchStats)
        {
            try
            {


                List<LocationAgencyTpe> locationAgencyspos = new();
                var res = await _tmsServices.SearchPos(modelSearchStats);
                var listtpes = res.pos;


                var query = (from pd in dbcontxt.Location
                             join od in dbcontxt.Locationpos on pd.Locationid equals od.Locationid
                             orderby od.Locationid descending
                             select new { od.Locationid, pd.Name, od.Posid });
                if (modelSearchStats.LocationId != null && modelSearchStats.LocationId != Guid.Empty)
                {
                    query = query.Where(o => o.Locationid == modelSearchStats.LocationId);

                }
                var loctp = await query.Select(e => new Models.LocationposMd { Posid = e.Posid, Locationid = e.Locationid, LocationName = e.Name }).ToListAsync();
                List<string> locatposlist = loctp.Select(e => e.Posid).ToList();


                if (modelSearchStats.LocationId != null && modelSearchStats.LocationId != System.Guid.Empty)
                {
                    query = query.Where(o => o.Locationid == modelSearchStats.LocationId);
                    listtpes = listtpes.Where(e => locatposlist.Contains(e.Posid)).ToList();
                }


                var agencyquery = (from pd in dbcontxt.Agency
                                   join od in dbcontxt.Agencypos on pd.Agencyid equals od.Agencyid
                                   orderby od.Agencyid descending
                                   select new { od.Agencyid, pd.Name, od.Posid });
                if (modelSearchStats.AgencyId != null && modelSearchStats.AgencyId != System.Guid.Empty)
                {
                    agencyquery = agencyquery.Where(o => o.Agencyid == modelSearchStats.AgencyId);

                }

                var agp = await agencyquery.Select(e => new Models.AgencyposMd { Posid = e.Posid, Agencyid = e.Agencyid, AgencyName = e.Name }).ToListAsync();
                List<string> agplist = agp.Select(e => e.Posid).ToList();
                if (modelSearchStats.AgencyId != null && modelSearchStats.AgencyId != System.Guid.Empty)
                {
                    agencyquery = agencyquery.Where(o => o.Agencyid == modelSearchStats.AgencyId);
                    listtpes = listtpes.Where(e => agplist.Contains(e.Posid)).ToList();
                }

                if (listtpes.ToList().Count > 0)
                {

                    locationAgencyspos = listtpes.Select(tpe => new LocationAgencyTpe
                    {
                        Posid = tpe.Posid,
                        AgencyName = GetAgencyName(tpe.Posid, agp),
                        LocationName = GetLocationName(tpe.Posid, loctp),
                        Imei = tpe.Imei,
                        StatuLabel = tpe.Locationname,
                        CreateBy = tpe.Createdby,
                        Datecreation = tpe.Datecreation,
                        DatecreationString = tpe.DatecreationString,
                        StatusPosCode = tpe.StatusPosCode,
                        Description = tpe.Description,
                        Serialnumber = tpe.Serialnumber,
                        Locationcid = LocationiD(tpe.Posid, loctp),
                        Agencyid = AgencyiD(tpe.Posid, agp)
                    }).OrderByDescending(o => o.Datecreation).ToList();

                }

                return locationAgencyspos;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<LocationAgencyTpe>();
            }

        }
        private static Guid LocationiD(string Posid, List<Models.LocationposMd> locatpos)
        {
            Guid agtid = Guid.Empty;
            var t = locatpos.Where(a => a.Posid == Posid).FirstOrDefault();
            if (t != null)
            {
                agtid = t.Locationid;
            }
            return agtid;
        }

        private static Guid AgencyiD(string Posid, List<Models.AgencyposMd> agcypos)
        {
            Guid agtid = Guid.Empty;
            var t = agcypos.Where(a => a.Posid == Posid).FirstOrDefault();
            if (t != null)
            {
                agtid = (Guid)t.Agencyid;
            }
            return agtid;
        }
        private static string GetLocationName(string Posid, List<Models.LocationposMd> locatpos)
        {
            string locationName = "";

            var agp = locatpos.Where(e => e.Posid == Posid).FirstOrDefault();

            if (agp != null)
            {
                locationName = agp.LocationName;
            }

            return locationName;
        }
        private static string GetAgencyName(string Posid, List<Models.AgencyposMd> agcypos)
        {
            string agencyName = "";

            var agp = agcypos.Where(e => e.Posid == Posid).FirstOrDefault();

            if (agp != null)
            {
                agencyName = agp.AgencyName;
            }

            return agencyName;
        }
        #endregion
        public async Task<(bool IsSucces, IEnumerable<PosMd> zonepos)> GetListZonePos(string id)
        {
            try
            {
                var zonepos = await dbcontxt.Zonepos.Where(w => w.Zonecode == id).Select(e => new Pos { Posid = e.Posid }).ToListAsync();
                List<string> posstring = zonepos.Select(e => e.Posid).ToList();

                var result = await dbcontxt.Pos.Include(c => c.StatusPosCodeNavigation)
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

                return (true, result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<PosMd>());
            }

        }


        public async Task<(bool IsSucces, IEnumerable<PosMd> collectpos)> GetListCollectorPos(Guid collectorid)
        {
            try
            {
                var agentPosRes = await dbcontxt.Collectorpos.Where(w => w.Collectorid == collectorid).Select(e => new Pos { Posid = e.Posid }).ToListAsync();
                List<string> posstring = agentPosRes.Select(e => e.Posid).ToList();

                var result = await dbcontxt.Pos.Include(c => c.StatusPosCodeNavigation)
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

                return (true, result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<PosMd>());
            }

        }

        public async Task<(bool IsSucces, IEnumerable<PosMd> agencyPoas)> GetListAgencyPos(Guid id)
        {
            try
            {
                var agentPosRes = await dbcontxt.Agencypos.Where(w => w.Agencyid == id).Select(e => new Pos { Posid = e.Posid }).ToListAsync();
                List<string> posstring = agentPosRes.Select(e => e.Posid).ToList();

                var result = await dbcontxt.Pos.Include(c => c.StatusPosCodeNavigation)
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

                return (true, result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<PosMd>());
            }

        }

        public async Task<(bool IsSucces, IEnumerable<PosMd> locationpos)> GetListLocationPos(Guid id)
        {
            try
            {
                var agentPosRes = await dbcontxt.Locationpos.Where(w => w.Locationid == id)
                    .Select(e => new PosMd { Posid = e.Posid })
                    .ToListAsync();
                List<string> posstring = agentPosRes.Select(e => e.Posid).ToList();
                var result = await dbcontxt.Pos.Include(c => c.StatusPosCodeNavigation)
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

                return (true, result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return (false, new List<PosMd>());
            }

        }

        public async Task<CollectorModelResult> CreateLocationMulti(LocationposMulti locationposMulti)
        {
            try
            {
                List<LocationMd> listmd = locationposMulti.Locations.Select(e => new LocationMd { Name = e.Name.ToLower() }).ToList();
                List<string> listlocatstring = await dbcontxt.Location.Select(e => e.Name.ToLower()).ToListAsync();

                var locat = listmd.Where(e => listlocatstring.Contains(e.Name)).FirstOrDefault();

                if (locat != null)
                {
                    Serilog.Log.Error($"{locat.Name} existe déjà .");
                    return (new CollectorModelResult { IsSuccess = false, Message = $"La région: {locat.Name} existe déjà." });
                }

                List<Db.Location> location = locationposMulti.Locations.Select(locationpos =>
                    new Db.Location
                    {
                         Parentid = 1,
                          Datecreation = DateTime.Now,  
                          Dateupdate = DateTime.Now,                           
                        Name = locationpos.Name,
                        Locationid = Guid.NewGuid()
                    }).ToList();


                dbcontxt.AddRange(location);
                await dbcontxt.SaveChangesAsync();
                return (new CollectorModelResult { IsSuccess = true, Message = "Régions enregistréées" });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue" });
            }
        }

        public async Task<CollectorModelResult> CreateAgencyMulti(AgencyposMulti agencyposMulti)
        {
            try
            {
                List<Models.Agency> listmd = agencyposMulti.Agencies.Select(e => new Models.Agency { Name = e.Name.ToLower() }).ToList();
                List<Models.LocationMd> locatliste = agencyposMulti.Agencies.Select(e => new Models.LocationMd { Name= e.Name, Locationid = e.Locationid }).ToList();
                List<string> listidlocattring = await dbcontxt.Location.Select(e => e.Locationid.ToString()).ToListAsync();
                List<string> listagencystring = await dbcontxt.Agency.Select(e => e.Name.ToLower()).ToListAsync();

                var locat = locatliste.Where(e => !listidlocattring.Contains(e.Locationid.ToString())).FirstOrDefault();
                var agency = listmd.Where(e => listagencystring.Contains(e.Name)).FirstOrDefault();

                if (locat != null)
                {
                    Serilog.Log.Error($"La région de l'agence: {locat.Name} n'existe pas.");
                    return (new CollectorModelResult { IsSuccess = false, Message = $"La région de l'agence: {locat.Name} n'existe pas." });
                }

                if (agency != null)
                {
                    Serilog.Log.Error($"{agency.Name} existe déjà .");
                    return (new CollectorModelResult { IsSuccess = false, Message = $"L'agence: {agency.Name} existe déjà." });
                }

                List<Db.Agency> md = agencyposMulti.Agencies.Select(ag =>
                    new Db.Agency
                    {
                        Name = ag.Name,
                        Locationid = ag.Locationid,
                        Agencyid = Guid.NewGuid()
                    }).ToList();
                dbcontxt.AddRange(md);
                await dbcontxt.SaveChangesAsync();
                return (new CollectorModelResult { IsSuccess = true, Message = "Agences enregistréées" });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue" });
            }
        }

        public async Task<CollectorModelResult> CreateZoneMulti(ZoneposMulti zoneposMulti)
        {
            try
            {
                List<Models.Agency> listmd = zoneposMulti.Zones.Select(e => new Models.Agency { Name = e.Name.ToLower() }).ToList();
                List<Models.Agency> locatliste = zoneposMulti.Zones.Select(e => new Models.Agency {Name = e.Name, Agencyid = e.Agencyid }).ToList();
                List<string> listidlocattring = await dbcontxt.Agency.Select(e => e.Agencyid.ToString()).ToListAsync();
                List<string> listagencystring = await dbcontxt.Zone.Select(e => e.Name.ToLower()).ToListAsync();

                var locat = locatliste.Where(e => !listidlocattring.Contains(e.Agencyid.ToString())).FirstOrDefault();
                var zone = listmd.Where(e => listagencystring.Contains(e.Name)).FirstOrDefault();

                if (locat != null)
                {
                    Serilog.Log.Error($"L'agence de la zone: {locat.Name} n'existe pas.");
                    return (new CollectorModelResult { IsSuccess = false, Message = $"L'agence de la zone: {locat.Name} n'existe pas." });
                }

                if (zone != null)
                {
                    Serilog.Log.Error($"{zone.Name} existe déjà .");
                    return (new CollectorModelResult { IsSuccess = false, Message = $"La zone: {zone.Name} existe déjà." });
                }

                List<Db.Zone> md = zoneposMulti.Zones.Select(z =>
                    new Db.Zone
                    {
                        Name = z.Name,
                        Agencyid = z.Agencyid
                    }).ToList();

                foreach (var item in md)
                {
                    item.Zonecode = await LoginGenerated();
                }

                dbcontxt.AddRange(md);
                await dbcontxt.SaveChangesAsync();
                return (new CollectorModelResult { IsSuccess = true, Message = "Zones enregistréées" });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue" });
            }
        }

        public async Task<CollectorModelResult> CreateLocationposMulti(Models.LocationposMulti locationposMulti)
        {
            try
            {
                List<string> litpos = locationposMulti.Locationpos.Select(e => e.Posid).ToList();

                var locpos = await (from pd in dbcontxt.Location
                                    join od in dbcontxt.Locationpos on pd.Locationid equals od.Locationid
                                    orderby od.Locationid descending
                                    select new
                                    {
                                        od.Locationid,
                                        pd.Name,
                                        od.Posid
                                    }).Where(e => litpos.Contains(e.Posid)).FirstOrDefaultAsync();
                if (locpos != null)
                {
                    Serilog.Log.Error($"{locpos.Posid} déjà assigné.");
                    return (new CollectorModelResult { IsSuccess = false, Message = $"Le terminal avec le code {locpos.Posid} est affecté à {locpos.Name}" });

                }

                var newpos = locationposMulti.Locationpos.Select(locationpos =>
                                                                new PosMd
                                                                {
                                                                    Createdby = locationpos.Createdby,
                                                                    Locationcid = locationposMulti.Locationcid,
                                                                    Posid = locationpos.Posid, Updateby = locationpos.Updateby,
                                                                    Isaffiliated = true
                                                                }).ToList();


                var resultupdate = await _tmsServices.AffiliationPosagentmulti(newpos);

                if (!resultupdate.IsSuccess)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = resultupdate.Message });
                }

                List<Db.Locationpos> locationpos1 = locationposMulti.Locationpos.Select(locationpos =>
                    new Db.Locationpos
                    {
                        Createdby = locationpos.Createdby,
                        Locationid = locationposMulti.Locationcid, Updateby = string.Empty,
                        Posid = locationpos.Posid
                    }).ToList();

                var logs = new Db.Logs
                {
                    LogId = Guid.NewGuid(),
                    ProfilName = string.Empty, 
                    Action = "Importation de POS dans une région.",
                    Datecreation = DateTime.Now,
                    UserName = locationposMulti.CreateBy,
                    Description = $"{locationposMulti.CreateBy} a importé des terminaux."
                };


                dbcontxt.Logs.Add(logs);
                dbcontxt.AddRange(locationpos1);
                await dbcontxt.SaveChangesAsync();
                return (new CollectorModelResult { IsSuccess = true, Message = "Tpe assigné" });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue" });
            }
        }
        public async Task<CollectorModelResult> DeleteLocationpos(List<Models.LocationposMd> locationpos)
        {
            try
            {
                List<string> litpos = locationpos.Select(e => e.Posid).ToList();

                var IfExistagentpos = await (from pd in dbcontxt.Agency
                                             join od in dbcontxt.Agencypos on pd.Agencyid equals od.Agencyid
                                             orderby od.Agencyid descending
                                             select new
                                             {
                                                 od.Agencyid,
                                                 pd.Name,
                                                 od.Posid
                                             })
                             .Where(e => litpos.Contains(e.Posid))
                             .Select(e =>
                             new Models.AgencyposMd { Posid = e.Posid, Agencyid = e.Agencyid, AgencyName = e.Name }).FirstOrDefaultAsync();



                if (IfExistagentpos != null)
                {
                    return new CollectorModelResult
                    {
                        IsSuccess = false,
                        Message = $"Le terminal avec le code {IfExistagentpos.Posid} est affecté à l'agence {IfExistagentpos.AgencyName}"

                    };
                }

                var newpos = locationpos.Select(locationpos =>
                                               new PosMd
                                               {
                                                   Createdby = locationpos.Createdby,
                                                   Locationcid = null,
                                                   Posid = locationpos.Posid,
                                                   Isaffiliated = false
                                               }).ToList();




                var resultupdate = await _tmsServices.DeleteAffiliationPosagent(newpos);
                if (resultupdate.IsSuccess)
                {
                    var res = await dbcontxt.Locationpos.Where(e => litpos.Contains(e.Posid)).ToListAsync();

                    dbcontxt.Locationpos.RemoveRange(res);
                    await dbcontxt.SaveChangesAsync();

                    return new CollectorModelResult { IsSuccess = true, Message = "Dissociation  effectuée" };
                }

                return new CollectorModelResult { IsSuccess = false, Message = resultupdate.Message };


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }


        }
        public async Task<(bool IsSucces, IEnumerable<PosMd> collectpos)> GetZonePosNotAfflied(Guid collectorid)
        {
            try
            {
                var zones = await dbcontxt.Collectorzones.Where(e => e.Collectorid == collectorid).ToListAsync();
                if (zones.Count < 1) { return (false, new List<PosMd>()); }

                var collectPosRes = await dbcontxt.Collectorpos.ToListAsync();

                List<string> zonecodstring = zones.Select(e => e.Zonecode).ToList();
                var zonePosRes = await dbcontxt.Zonepos.Where(e => zonecodstring.Contains(e.Zonecode)).ToListAsync();


                List<string> collPosRestring = collectPosRes.Select(e => e.Posid).ToList();

                var locPosRes = zonePosRes.Where(w => !collPosRestring.Contains(w.Posid))
                                                            .Select(e => new PosMd { Posid = e.Posid })
                                                            .ToList();

                var result = await _tmsServices.GetMultiPos(locPosRes);

                return (true, result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<PosMd>());
            }

        }

        public async Task<(bool IsSucces, IEnumerable<PosMd> agencyPoas)> GetAgencyPosNotAfflied(string id)
        {
            try
            {
                var zone = await dbcontxt.Zone.Include(e => e.Agency).FirstOrDefaultAsync(e => e.Zonecode == id);
                if (zone == null) { return (false, new List<PosMd>()); }
                var poslocation = await dbcontxt.Agencypos.Where(e => e.Agencyid == zone.Agency.Agencyid).ToListAsync();
                var agentPosRes = await dbcontxt.Zonepos.ToListAsync();

                List<string> poslocationstring = poslocation.Select(e => e.Posid).ToList();
                List<string> agentPosRestring = agentPosRes.Select(e => e.Posid).ToList();

                var locPosRes = poslocation.Where(w => !agentPosRestring.Contains(w.Posid))
                                                            .Select(e => new PosMd { Posid = e.Posid })
                                                            .ToList();

                var result = await _tmsServices.GetMultiPos(locPosRes);

                return (true, result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<PosMd>());
            }

        }

        public async Task<(bool IsSucces, IEnumerable<PosMd> agencyPoas)> GetLocationPosNotAffiliated(Guid id)
        {
            try
            {
                var agency = await dbcontxt.Agency.Include(e => e.Location).FirstOrDefaultAsync(e => e.Agencyid == id);
                if (agency == null) { return (false, new List<PosMd>()); }
                var poslocation = await dbcontxt.Locationpos.Where(e => e.Locationid == agency.Location.Locationid).ToListAsync();
                var agentPosRes = await dbcontxt.Agencypos.ToListAsync();

                List<string> poslocationstring = poslocation.Select(e => e.Posid).ToList();
                List<string> agentPosRestring = agentPosRes.Select(e => e.Posid).ToList();

                var locPosRes = poslocation.Where(w => !agentPosRestring.Contains(w.Posid))
                                                            .Select(e => new PosMd { Posid = e.Posid })
                                                            .ToList();

                var result = await _tmsServices.GetMultiPos(locPosRes);

                return (true, result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (false, new List<PosMd>());
            }

        }
        public async Task<CollectorModelResult> CreateCollectPosMulti(Models.CollectorposMulti collectorposMulti)
        {
            try
            {

                List<string> poslist = collectorposMulti.collectorpos.Select(e => e.Posid).ToList();

                var collectpos = await (from pd in dbcontxt.Collector
                                        join od in dbcontxt.Collectorpos on pd.Collectorid equals od.Collectorid
                                        orderby od.Collectorid descending
                                        select new
                                        {
                                            od.Zonecode,
                                            pd.Collectorid,
                                            pd.Contactpersonfirstname,
                                            pd.Contactpersonlastname,
                                            pd.Name,
                                            od.Posid
                                        }).Where(e => poslist.Contains(e.Posid)).FirstOrDefaultAsync();




                if (collectpos != null)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = $"Le terminal avec le code {collectpos.Posid} est affecté à {collectpos.Contactpersonlastname} {collectpos.Contactpersonfirstname}." });
                }


                var zonepos = await (from pd in dbcontxt.Zone
                                     join od in dbcontxt.Zonepos on pd.Zonecode equals od.Zonecode
                                     orderby od.Zonecode descending
                                     select new
                                     {
                                         od.Zonecode,
                                         pd.Name,
                                         od.Posid
                                     }).Where(e => poslist.Contains(e.Posid)).FirstOrDefaultAsync();


                if (zonepos == null)
                {

                    return (new CollectorModelResult { IsSuccess = false, Message = $"Les terminaux sélectionnés n'existent pas dans {zonepos.Name}." });

                }


                List<Db.Collectorpos> ag = collectorposMulti.collectorpos.Select(zpos => new Db.Collectorpos
                {
                    Updateby = "system",
                    Datecreation = DateTime.Now,
                    Agencyid = zpos.Agencyid,
                    Collectorid = zpos.Collectorid,
                    Serialnumber = zpos.Serialnumber,
                    Posid = zpos.Posid,
                    Createdby = "system",  
                    Zonecode = zpos.Zonecode,
                    Dateupdate = DateTime.Now,
                }).ToList();


                var logs = new Db.Logs
                {
                    LogId = Guid.NewGuid(),
                    ProfilName = string.Empty,
                    Action = $"Affiliation de POS à: {collectorposMulti.CollectorName}.",
                    Datecreation = DateTime.Now,
                    UserName = collectorposMulti.Createdby,
                    Description = $"{collectorposMulti.Createdby} a importé des terminaux."
                };

                dbcontxt.Logs.Add(logs);
                dbcontxt.AddRange(ag);
                await dbcontxt.SaveChangesAsync();
                return (new CollectorModelResult { IsSuccess = true, Message = "Tpe affecté(s)" });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." });
            }

        }
        public async Task<CollectorModelResult> CreateZoneposmulti(Models.ZoneposMulti zoneposMulti)
        {
            try
            {
                var zone = await dbcontxt.Zone.Include(e => e.Agency).FirstOrDefaultAsync(e => e.Zonecode == zoneposMulti.ZoneCode);
                if (zone == null) { return (new CollectorModelResult { IsSuccess = false, Message = "La zone n'existe pas." }); }



                List<string> poslist = zoneposMulti.Zonepos.Select(e => e.Posid).ToList();

                var zonepos = await (from pd in dbcontxt.Zone
                                     join od in dbcontxt.Zonepos on pd.Zonecode equals od.Zonecode
                                     orderby od.Zonecode descending
                                     select new
                                     {
                                         od.Zonecode,
                                         pd.Name,
                                         od.Posid
                                     }).Where(e => poslist.Contains(e.Posid)).FirstOrDefaultAsync();




                if (zonepos != null)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = $"Le terminal avec le code {zonepos.Posid} est affecté à {zonepos.Name}." });
                }

                var locpos = await (from pd in dbcontxt.Agency
                                    join od in dbcontxt.Agencypos on pd.Agencyid equals od.Agencyid
                                    orderby od.Locationid descending
                                    select new
                                    {
                                        od.Agencyid,
                                        pd.Name,
                                        od.Posid
                                    }).Where(e => poslist.Contains(e.Posid) && e.Agencyid == zone.Agency.Agencyid).FirstOrDefaultAsync();


                if (locpos == null)
                {

                    return (new CollectorModelResult { IsSuccess = false, Message = $"Les terminaux sélectionnés n'existent pas dans {zone.Agency.Name}." });

                }


                List<Db.Zonepos> ag = zoneposMulti.Zonepos.Select(zpos => new Db.Zonepos
                {
                    Updateby = "system",
                    Datecreation = DateTime.Now,
                    Agencyid = zpos.Agencyid,
                    Posid = zpos.Posid,
                    Createdby = "system",  Serialnumber = string.Empty,
                    Zonecode = zoneposMulti.ZoneCode,
                    Dateupdate = DateTime.Now,
                }).ToList();


                var logs = new Db.Logs
                {
                    LogId = Guid.NewGuid(),
                    ProfilName = string.Empty,  
                    Action = $"Importation de POS dans la zone: {zone.Name}.",
                    Datecreation = DateTime.Now,
                    UserName = zoneposMulti.Createdby,
                    Description = $"{zoneposMulti.Createdby} a importé des terminaux."
                };

                dbcontxt.Logs.Add(logs);
                dbcontxt.AddRange(ag);
                await dbcontxt.SaveChangesAsync();
                return (new CollectorModelResult { IsSuccess = true, Message = "Tpe assigné" });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." });
            }

        }
        public async Task<CollectorModelResult> CreateAgencyposMulti(Models.AgencyposMulti agencyposMulti)
        {
            try
            {
                var agency = await dbcontxt.Agency.Include(e => e.Location).FirstOrDefaultAsync(e => e.Agencyid == agencyposMulti.Agencyid);
                if (agency == null) { return (new CollectorModelResult { IsSuccess = false, Message = "L'agence n'existe pas." }); }



                List<string> poslist = agencyposMulti.Agencypos.Select(e => e.Posid).ToList();

                var agencypos = await (from pd in dbcontxt.Agency
                                       join od in dbcontxt.Agencypos on pd.Agencyid equals od.Agencyid
                                       orderby od.Agencyid descending
                                       select new
                                       {
                                           od.Agencyid,
                                           pd.Name,
                                           od.Posid
                                       }).Where(e => poslist.Contains(e.Posid)).FirstOrDefaultAsync();




                if (agencypos != null)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = $"Le terminal avec le code {agencypos.Posid} est affecté à {agencypos.Name}." });
                }

                var locpos = await (from pd in dbcontxt.Location
                                    join od in dbcontxt.Locationpos on pd.Locationid equals od.Locationid
                                    orderby od.Locationid descending
                                    select new
                                    {
                                        od.Locationid,
                                        pd.Name,
                                        od.Posid
                                    }).Where(e => poslist.Contains(e.Posid) && e.Locationid == agency.Location.Locationid).FirstOrDefaultAsync();


                if (locpos == null)
                {

                    return (new CollectorModelResult { IsSuccess = false, Message = $"Les terminaux sélectionnés n'existent pas dans {agency.Location.Name}." });

                }


                List<Db.Agencypos> ag = agencyposMulti.Agencypos.Select(agencypos => new Db.Agencypos
                {
                    Updateby = "system",
                    Datecreation = DateTime.Now,
                    Locationid = (Guid)agencypos.Locationid,
                    Agencyid = (Guid)agencypos.Agencyid,
                    Posid = agencypos.Posid,
                    Createdby = "system",  Serialnumber = string.Empty,
                    Dateupdate = DateTime.Now,
                }).ToList();


                var logs = new Db.Logs
                {
                    LogId = Guid.NewGuid(),
                    ProfilName = string.Empty,
                    Action = $"Importation de POS dans l'agence: {agency.Name}.",
                    Datecreation = DateTime.Now,
                    UserName = agencyposMulti.Createdby,
                    Description = $"{agencyposMulti.Createdby} a importé des terminaux."
                };

                dbcontxt.Logs.Add(logs);
                dbcontxt.AddRange(ag);
                await dbcontxt.SaveChangesAsync();
                return (new CollectorModelResult { IsSuccess = true, Message = "Tpe assigné" });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." });
            }

        }
        public async Task<CollectorModelResult> DeleteZonepos(List<Zonepos> zonepos)
        {
            try
            {

                List<string> litpos = zonepos.Select(e => e.Posid).ToList();

                var res = await dbcontxt.Zonepos.Where(e => litpos.Contains(e.Posid)).ToListAsync();

                dbcontxt.Zonepos.RemoveRange(res);
                await dbcontxt.SaveChangesAsync();

                return new CollectorModelResult { IsSuccess = true, Message = "Dissociation  effectuée" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Mise à jour non effectuée" };
            }

        }

        public async Task<CollectorModelResult> DeleteCollectorpos(List<Collectorpos> collectorpos)
        {
            try
            {

                List<string> litpos = collectorpos.Select(e => e.Posid).ToList();

                var res = await dbcontxt.Collectorpos.Where(e => litpos.Contains(e.Posid)).ToListAsync();

                dbcontxt.Collectorpos.RemoveRange(res);
                await dbcontxt.SaveChangesAsync();

                return new CollectorModelResult { IsSuccess = true, Message = "Dissociation  effectuée" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Mise à jour non effectuée" };
            }

        }

        public async Task<CollectorModelResult> DeleteAgencypos(List<Models.AgencyposMd> agencypos)
        {
            try
            {

                List<string> litpos = agencypos.Select(e => e.Posid).ToList();



                var res = await dbcontxt.Agencypos.Where(e => litpos.Contains(e.Posid)).ToListAsync();

                dbcontxt.Agencypos.RemoveRange(res);
                await dbcontxt.SaveChangesAsync();

                return new CollectorModelResult { IsSuccess = true, Message = "Dissociation  effectuée" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Mise à jour non effectuée" };
            }

        }
        public async Task<List<Models.Logs>> getlogsByDate(SearchModel searchModel)
        {

            try
            {


                var res = await dbcontxt.Logs.Where(a =>
                (searchModel.StartDate <= a.Datecreation.Date && a.Datecreation.Date <= searchModel.EndDate))
                    .OrderByDescending(d => d.Datecreation)
                    .Select(a => new Models.Logs
                    {
                        Action = a.Action,
                        Datecreation = a.Datecreation,
                        Description = a.Description,
                        LogId = a.LogId,
                        DatecreationString = a.Datecreation.ToString("dd/MM/yyyy HH:mm"),
                        ProfilName = a.ProfilName,
                        UserName = a.UserName
                    }).ToListAsync();
                return res;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Logs>();

            }
        }
    }
}
