using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sotels.SmartCollect.CollectorService.Const;
using Sotels.SmartCollect.CollectorService.Db;
using Sotels.SmartCollect.CollectorService.Interfaces;
using Sotels.SmartCollect.CollectorService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectorService.Services
{
    public class CollectorServices : ICollector
    {
        private readonly IMapper mapper;
        private readonly ILogger<CollectorServices> logger;
        private readonly sc_collectorContext dbcontxt;
        public CollectorServices(sc_collectorContext dbcontxt, ILogger<CollectorServices> logger, IMapper mapper)
        {
            this.dbcontxt = dbcontxt;
            this.logger = logger;
            this.mapper = mapper;
        }



        //************* Création Collecteur par défault
        public async Task<CollectorModelResult> SeedCollectorDefault(Models.Collector collector)
        {

            try
            {

                bool existmb = await dbcontxt.Collector.AnyAsync(e => e.Collectorcode == CollectorDefayultCode.CollectorCode);
                if (existmb)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = " Le collecteur existe déjà. " });
                }              


                Db.Collector collector1 = new Db.Collector
                {                 

                    Collectorid = Guid.NewGuid(),
                    Name = "**",
                    Collectorcode = CollectorDefayultCode.CollectorCode,
                    Contactpersonlastname = "System",
                    Contactpersonfirstname = "System",
                    Gendercode = "M",
                    Contactpersondob = DateTime.Now,
                    Nationnality = "CI",
                    Localisation = string.Empty,
                    Tel1 = string.Empty,
                    Tel2 = string.Empty,
                    Ididentity = string.Empty,
                    Agencyid = collector.Agencyid,
                    Password = string.Empty,
                    Login = string.Empty,
                    Email = string.Empty,
                    CommissioIsfix = false,
                    RateCommission = 0,
                    CommissionAmount = 0,
                    Isactive = true,
                    Mustchangepass = true,
                    Photourl = string.Empty,
                    Creationdate = DateTime.Now,
                    Createdby = "admin",
                    Updatedate = DateTime.Now,
                    Updatedby = "admin",
                    Maxallowedamountperday = 0


                };
                dbcontxt.Collector.Add(collector1);
                await dbcontxt.SaveChangesAsync();

                return new CollectorModelResult { IdCollector = collector1.Collectorid, IsSuccess = true, Message = "Collecteur créé" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IdCollector = Guid.Empty, IsSuccess = false, Message = "Erreur survenue" };
            }
        }



        public async Task<CollectorModelResult> CreateCollectorMultipl(Models.CollectorMultiple collectors)
        {

            try {

                List<string> telstring = collectors.Collectors.Select(e=> e.Tel1).ToList();
                List<string> loginstring = collectors.Collectors.Select(e=> e.Login).ToList();
                List<string> emailstring = collectors.Collectors.Select(e=> e.Email).ToList();
                List<string> agencyidstring = await dbcontxt.Agency.Select(e=> e.Agencyid.ToString()).ToListAsync();

                var collt = collectors.Collectors.Where(e=> !agencyidstring.Contains(e.Agencyid.ToString())).FirstOrDefault();

               
                if (collt != null) { return (new CollectorModelResult { IsSuccess = false, Message = $" L'agence de {collt.Contactpersonlastname} {collt.Contactpersonfirstname} n'existe pas. " }); }

                var existmb = await dbcontxt.Collector.FirstOrDefaultAsync(e => telstring.Contains(e.Tel1));
                if (existmb != null)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = $" Le mobile {existmb.Tel1} existe déjà. " });
                }
                var existlogin = await dbcontxt.Collector.FirstOrDefaultAsync(e => loginstring.Contains(e.Login));
                if (existlogin != null)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = $" L'identifiant {existlogin.Login} existe déjà. " });
                }
                var existmail = await dbcontxt.Collector.FirstOrDefaultAsync(e => emailstring.Contains(e.Email));
                if (existmail != null)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = $" L'email {existmail.Email} existe déjà. " });
                }


               List<Db.Collector> collector1 = collectors.Collectors.Select(collector => new Db.Collector
            {
                Collectorid = Guid.NewGuid(),
                Name = "**",
                Collectorcode = GenerateCollectorCode(),
                Contactpersonlastname = collector.Contactpersonlastname,
                Contactpersonfirstname = collector.Contactpersonfirstname,
                Gendercode = collector.Gendercode,
                Contactpersondob = collector.Contactpersondob,
                Nationnality = "CI",
                Localisation = collector.Localisation,
                Tel1 = collector.Tel1,
                Tel2 = collector.Tel2,
                Ididentity = collector.Ididentity,
                Agencyid = collector.Agencyid,
                Password = collector.Password,
                Login = collector.Login,
                Email = collector.Email,
                CommissioIsfix = collector.CommissioIsfix,
                RateCommission = collector.RateCommission,
                CommissionAmount = collector.CommissionAmount,
                Isactive = collector.Isactive,
                Mustchangepass = true,
                Photourl = string.Empty,
                Creationdate = DateTime.Now,
                Createdby = "admin",
                Updatedate = DateTime.Now,
                Updatedby = "admin",
                Maxallowedamountperday = collector.Maxallowedamountperday
            }).ToList();

            dbcontxt.Collector.AddRange(collector1);
            await dbcontxt.SaveChangesAsync();

            return new CollectorModelResult { IsSuccess = true, Message = "Collecteur créé" };
            }
            catch(Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IdCollector = Guid.Empty, IsSuccess = false, Message = "Erreur survenue" };
            }
        }
        
        public async Task<CollectorModelResult> CreateCollector(Models.Collector collector)
        {

            try {

                bool existmb = await dbcontxt.Collector.AnyAsync(e => e.Tel1 == collector.Tel1);
                if (existmb)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = " Le mobile existe déjà. " });
                }
                bool existlogin = await dbcontxt.Collector.AnyAsync(e => e.Login == collector.Login);
                if (existlogin)
                {
                    return (new CollectorModelResult { IsSuccess = false, Message = " L'identifiant existe déjà. " });
                }

                if (!string.IsNullOrWhiteSpace(collector.Email))
                {
                    bool existmail = await dbcontxt.Collector.AnyAsync(e => e.Email == collector.Email);
                    if (existmail)
                    {
                        return (new CollectorModelResult { IsSuccess = false, Message = " L'email existe déjà. " });
                    }
                }
               


            Db.Collector collector1 = new Db.Collector
            {
                Collectorid = Guid.NewGuid(),
                Name = "**",
                Collectorcode = GenerateCollectorCode(),
                Contactpersonlastname = collector.Contactpersonlastname,
                Contactpersonfirstname = collector.Contactpersonfirstname,
                Gendercode = collector.Gendercode,
                Contactpersondob = collector.Contactpersondob,
                Nationnality = "CI",
                Localisation = collector.Localisation,
                Tel1 = collector.Tel1,
                Tel2 = collector.Tel2,
                Ididentity = collector.Ididentity,
                Agencyid = collector.Agencyid,
                Password = collector.Password,
                Login = collector.Login,
                Email = collector.Email,
                CommissioIsfix = collector.CommissioIsfix,
                RateCommission = collector.RateCommission,
                CommissionAmount = collector.CommissionAmount,
                Isactive = false,
                Mustchangepass = true,
                Photourl = string.Empty,
                Creationdate = DateTime.Now,
                Createdby = "admin",
                Updatedate = DateTime.Now,
                Updatedby = "admin",
                Maxallowedamountperday = collector.Maxallowedamountperday
            };
            dbcontxt.Collector.Add(collector1);
            await dbcontxt.SaveChangesAsync();

            return new CollectorModelResult { IdCollector = collector1.Collectorid, IsSuccess = true, Message = "Collecteur créé" };
            }
            catch(Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CollectorModelResult { IdCollector = Guid.Empty, IsSuccess = false, Message = "Erreur survenue" };
            }
        }



        // recuperer tous les collecteurs
        public async Task<(bool IsSucces, IEnumerable<Models.Collector> collectors)> GetAllCollector()
        {
            try {

                var collectors = await dbcontxt.Collector.Include(e => e.Agency).Where(e=> e.Collectorcode != CollectorDefayultCode.CollectorCode)
                                     .Select(collector => new Models.Collector
                                     {
                                         Collectorid = collector.Collectorid,
                                         Name = "**",
                                         AgencyName = collector.Agency.Name,
                                         Collectorcode = collector.Collectorcode,
                                         Contactpersonlastname = collector.Contactpersonlastname,
                                         Contactpersonfirstname = collector.Contactpersonfirstname,
                                         Gendercode = collector.Gendercode,
                                         Contactpersondob = collector.Contactpersondob,
                                         Nationnality = collector.Nationnality,
                                         Localisation = collector.Localisation, 
                                         Agencyid = collector.Agencyid,
                                         Tel1 = collector.Tel1,
                                         CommissioIsfix = collector.CommissioIsfix,
                                         RateCommission = collector.RateCommission,
                                         CommissionAmount = collector.CommissionAmount,
                                         Tel2 = collector.Tel2,
                                         FullName = $"{collector.Contactpersonlastname} {collector.Contactpersonfirstname}",
                                         Email = collector.Email,
                                         Isactive = collector.Isactive,
                                         Mustchangepass = collector.Mustchangepass,
                                         Photourl = collector.Photourl,
                                         Creationdate = collector.Creationdate,
                                         Createdby = collector.Createdby,
                                         Updatedate = collector.Updatedate,
                                         Updatedby = collector.Updatedby,
                                         Maxallowedamountperday = collector.Maxallowedamountperday,
                                         Statut = collector.Isactive == true? "Activé":"Désactivé"
                                     })
                                    .ToListAsync();

                    return (true, collectors);
                
             

            }catch(Exception ex)
            {
               Serilog.Log.Error(ex.Message);
                return (false, new List<Models.Collector>());
            }
        }


        // get one collector
        public async Task<Models.Collector> GetCollectorByLogin(string login)
        {
            try
            {
                var resCollectorExist = await dbcontxt.Collector.FirstOrDefaultAsync(c => c.Login == login);
              
                
                if (resCollectorExist != null)
                {
                    var zones = await GetCollectZoneList(resCollectorExist.Collectorid);

                    var resultCollector = mapper.Map<Db.Collector, Models.Collector>(resCollectorExist);
                    resultCollector.Zones = zones;  
                    return resultCollector;
                }
                return new Models.Collector();
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new Models.Collector();
            }
        }
        
        public async Task<(bool IsSucces, Models.Collector collector)> GetCollectorByCode(string code)
        {
            try
            {
                var resCollectorExist = await dbcontxt.Collector.FirstOrDefaultAsync(c => c.Collectorcode == code);
              
                
                if (resCollectorExist != null)
                {
                    var resultCollector = mapper.Map<Db.Collector, Models.Collector>(resCollectorExist);                 
                    return (true, resultCollector);
                }
                return (false, null);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return (false, null);
            }
        }
        
        public async Task<CollectorModelResult> updateTempPass(Guid collectorid)
        {
            try {
                var collector = await dbcontxt.Collector.FirstOrDefaultAsync(c => c.Collectorid == collectorid);
                if(collector != null)
                {
                    collector.Password = string.Empty;
                    await dbcontxt.SaveChangesAsync();
                    return new CollectorModelResult { IsSuccess = true, Message = "Password updated", IdCollector = Guid.Empty };
                }
                return new CollectorModelResult { IsSuccess = false, Message = "Collecteur n'existe pas", IdCollector = Guid.Empty };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue", IdCollector = Guid.Empty };
            }
        }


        public async Task<(bool IsSucces, Models.Collector collector)> GetOneCollector(Guid id)
        {
            try
            {

                var collector = await dbcontxt.Collector.Include(e => e.Agency).ThenInclude(e=> e.Location).Where(c => c.Collectorid == id)
                                     .Select(collector => new Models.Collector
                                     {
                                         Collectorid = collector.Collectorid,
                                         Name = collector.Name,
                                         AgencyName = collector.Agency.Name,
                                         Locationid = collector.Agency.Location.Locationid,
                                         Collectorcode = collector.Collectorcode,
                                         Contactpersonlastname = collector.Contactpersonlastname,
                                         Contactpersonfirstname = collector.Contactpersonfirstname,
                                         Gendercode = collector.Gendercode,
                                         Contactpersondob = collector.Contactpersondob,
                                         Nationnality = collector.Nationnality,
                                         Localisation = collector.Localisation,
                                         Agencyid = collector.Agencyid,
                                         Tel1 = collector.Tel1,
                                         CommissioIsfix = collector.CommissioIsfix,
                                         RateCommission = collector.RateCommission,
                                         CommissionAmount = collector.CommissionAmount,
                                         Tel2 = collector.Tel2,
                                         FullName = $"{collector.Contactpersonlastname} {collector.Contactpersonfirstname}",
                                         Email = collector.Email,
                                         Isactive = collector.Isactive,
                                         Mustchangepass = collector.Mustchangepass,
                                         Photourl = collector.Photourl,
                                         Creationdate = collector.Creationdate,                                         
                                         Login = collector.Login,
                                          Password = collector.Password,
                                         Createdby = collector.Createdby,
                                         Updatedate = collector.Updatedate,
                                         Updatedby = collector.Updatedby,
                                         Maxallowedamountperday = collector.Maxallowedamountperday,
                                         Statut = collector.Isactive == true ? "Activé" : "Désactivé"
                                     })
                                    .FirstOrDefaultAsync();

                    return (true, collector);
               
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex.InnerException);
                return (false, null);
            }
        }


        // mise ajour collecteur
        public async Task<CollectorModelResult> UpdateCollector(Models.Collector collector)
        {
           
                try
                {
                var collectorDb = await dbcontxt.Collector.FirstOrDefaultAsync(e => e.Collectorid == collector.Collectorid);
                if (collectorDb == null)
                {
                    return new CollectorModelResult { IsSuccess = false, Message = $"Collecteur {collector.Name} n'existe pas" };
                }


                    collectorDb.Collectorid = collector.Collectorid;
                    collectorDb.Name = string.Empty;
                    collectorDb.Collectorcode = collector.Collectorcode;
                    collectorDb.Contactpersonlastname = collector.Contactpersonlastname;
                    collectorDb.Contactpersonfirstname = collector.Contactpersonfirstname;
                    collectorDb.Gendercode = collector.Gendercode;
                    collectorDb.CommissioIsfix = collector.CommissioIsfix;
                    collectorDb.Agencyid = collector.Agencyid;  
                    collectorDb.RateCommission = collector.RateCommission;
                    collectorDb.CommissionAmount = collector.CommissionAmount;
                    collectorDb.Contactpersondob = collector.Contactpersondob;
                    collectorDb.Nationnality = "CI";
                    collectorDb.Tel1 = collector.Tel1;
                    collectorDb.Tel2 = collector.Tel2;
                    collectorDb.Localisation = collector.Localisation;                   
                    collectorDb.Email = collector.Email;
                    collectorDb.Isactive = collector.Isactive;
                    collectorDb.Mustchangepass = collector.Mustchangepass;
                    collectorDb.Photourl = collector.Photourl ?? string.Empty;
                    collectorDb.Updatedate = DateTime.Now;
                    collectorDb.Updatedby = "admin";
                    collectorDb.Maxallowedamountperday = collector.Maxallowedamountperday;
                
                   await dbcontxt.SaveChangesAsync();
                   return new CollectorModelResult { IsSuccess = true, Message = "Effectué", IdCollector = Guid.Empty };                
                   
                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(ex.Message);
                    return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue" , IdCollector=Guid.Empty};
                }           
            
        }
        
        public async Task<CollectorModelResult> Passwordchanged(Models.Collector collector)
        {
           
                try
                {
                var collectorDb = await dbcontxt.Collector.FirstOrDefaultAsync(e => e.Ididentity == collector.Ididentity);
                if (collectorDb == null)
                {
                    return new CollectorModelResult { IsSuccess = false, Message = $"Collecteur {collector.Name} n'existe pas" };
                }

                    collectorDb.Password = string.Empty;
                 
                   await dbcontxt.SaveChangesAsync();
                   return new CollectorModelResult { IsSuccess = true, Message = "Password changed", IdCollector = Guid.Empty };                
                   
                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(ex.Message);
                    return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue" , IdCollector=Guid.Empty};
                }           
            
        }

        // generation du code de collecteur
        private string GenerateCollectorCode()
        {
           
                int length = 5;

                bool nonAlphanumeric = true;
                bool digit = false;
                bool lowercase = true;
                bool uppercase = true;

                const string SPECIALS = "0123456789";
                const string NUMBERS = "0123456789";
                const string LOWER_CASE = "0123456789";
                const string UPPER_CAES = "0123456789";

                char[] _password = new char[length];
                string charSet = ""; // Initialise to blank
                System.Random _random = new Random();
                int counter;

                // Build up the character set to choose from
                if (lowercase) charSet += LOWER_CASE;

                if (uppercase) charSet += UPPER_CAES;

                if (digit) charSet += NUMBERS;

                if (nonAlphanumeric) charSet += SPECIALS;

                for (counter = 0; counter < length; counter++)
                {
                    _password[counter] = charSet[_random.Next(charSet.Length - 1)];
                }

                return String.Join(null, _password);
            
        }


        // get all countries
       public async Task<(bool IsSucces, IEnumerable<Models.Country> countries)> GetAllCountry()
        {
            try
            {
                var resCountryExist = dbcontxt.Country.Any();
                if (resCountryExist)
                {
                    var country = await dbcontxt.Country.ToListAsync();
                    var resultCountries = mapper.Map<IEnumerable<Db.Country>, IEnumerable<Models.Country>>(country);

                    return (true, resultCountries);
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


        // get all gender
        public async Task<(bool IsSucces, IEnumerable<Models.Gender> countries)> GetAllGenders()
        {
            try
            {
                var resGenderExist = dbcontxt.Gender.Any();
                if (resGenderExist)
                {
                    var gender = await dbcontxt.Gender.ToListAsync();
                    var resultGenders = mapper.Map<IEnumerable<Db.Gender>, IEnumerable<Models.Gender>>(gender);

                    return (true, resultGenders);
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

        #region Collector Zones

        public async Task<List<Models.Zone>> CollectorsZoneList()
        {
            try
            {
                var listzonesCollect = new List<Models.Zone>();
                var collzon = await dbcontxt.Collectorzones.ToListAsync();

                if (collzon.Any())
                {
                    listzonesCollect = await (from pd in dbcontxt.Zone
                                              join od in dbcontxt.Collectorzones on pd.Zonecode equals od.Zonecode
                                              orderby pd.Name descending
                                              select new
                                              {
                                                  od.Zonecode,
                                                  od.Collectorid,
                                                  pd.Name

                                              })
                                         .Select(e =>
                                         new Models.Zone { Collectorid = e.Collectorid, Name = e.Name, Zonecode = e.Zonecode }).ToListAsync();
                }


                return listzonesCollect;

            }
            catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return new List<Models.Zone>();
            }
        }


        public async Task<List<Models.Zone>> GetCollectZoneList(Guid collectorid)
        {
            try
            {
                var listzonesCollect = new List<Models.Zone>();
                var collzon = await dbcontxt.Collectorzones.Where(e=> e.Collectorid == collectorid).ToListAsync();

                if (collzon.Any())
                {
                    listzonesCollect = await (from pd in dbcontxt.Zone
                                                  join od in dbcontxt.Collectorzones on pd.Zonecode equals od.Zonecode
                                                  orderby pd.Name descending
                                                  select new
                                                  {
                                                      od.Zonecode,
                                                      od.Collectorid,
                                                      pd.Name
                                                  })
                                          .Where(o=> o.Collectorid == collectorid)
                                         .Select(e =>
                                         new Models.Zone { Name = e.Name, Zonecode = e.Zonecode }).ToListAsync();
                }
                

                return listzonesCollect;

            }
            catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return new List<Models.Zone>();
            }
        }

        public async Task<List<Models.Zone>> GetZoneNoAffectedbycollector(Guid idcollector)
        {
            try
            {
                List<Models.Zone> zones = new List<Models.Zone>();

                var collector = await dbcontxt.Collector.Include(e=> e.Agency).FirstOrDefaultAsync(e=> e.Collectorid==idcollector);
                if(collector != null)
                {
                    List<string> collecZonecode = await dbcontxt.Collectorzones.Where(e => e.Collectorid == idcollector).Select(o => o.Zonecode).ToListAsync();
                    var listznes = await dbcontxt.Zone.Where(e => e.Agencyid == collector.Agency.Agencyid && !collecZonecode.Contains(e.Zonecode)).ToListAsync();
                    if (listznes.Any())
                    {
                        zones = mapper.Map<List<Db.Zone>, List<Models.Zone>>(listznes);
                    }
                    return zones;
                }
                return new List<Models.Zone>();

            }
            catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return new List<Models.Zone>();
            }
        }

        public async Task<CollectorModelResult> AffiliationZoneCollector(List<CollectorZone> collectorZone)
        {
            try
            {
                List<string> zncodestring = collectorZone.Select(e => e.Zonecode).ToList();

                //var listpos = await dbcontxt.Zone.Where(e => zncodestring.Contains(e.Zonecode)).ToListAsync();
                //listpos.ForEach(e => { e.Isaffiliated = true; });



                List<Db.Collectorzone> zcDb = collectorZone.Select(a=> new Db.Collectorzone { Zonecode = a.Zonecode, Collectorid = a.Collectorid }).ToList();

                dbcontxt.AddRangeAsync(zcDb);
                await dbcontxt.SaveChangesAsync();

                return new CollectorModelResult { IsSuccess = true, Message = "Affectation effectuéée." };
            }
            catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message="Erreur survenue."};
            }
        }

        public async Task<CollectorModelResult> DeleteZoneCollector(List<CollectorZone> collectorZone)
        {
            try
            {
                List<string> zncodestring = collectorZone.Select(e => e.Zonecode).ToList();
                var listzones = await dbcontxt.Zone.Where(e => zncodestring.Contains(e.Zonecode)).ToListAsync();
                var colzne = await dbcontxt.Collectorzones.Where(e => zncodestring.Contains(e.Zonecode)).ToListAsync();
                listzones.ForEach(e => { e.Isaffiliated = false; });                
                dbcontxt.Collectorzones.RemoveRange(colzne);
                await dbcontxt.SaveChangesAsync();

                return new CollectorModelResult { IsSuccess = true, Message = "Zone dissociée." };
            }
            catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<CollectorModelResult> UpdateCommissionMultipl(List<Models.Collector> collector)
        {

            try
            {
                List<string> collstring = collector.Select(e=> e.Collectorid.ToString()).ToList();
                var collectorDb = await dbcontxt.Collector.Where(e => collstring.Contains(e.Collectorid.ToString())).ToListAsync();
                if (collectorDb.Count < 1)
                {
                    return new CollectorModelResult { IsSuccess = false, Message = $"Collecteurs n'existent pas." };
                }

                foreach (var col in collectorDb)
                {                   
                    var amunt = collector.Where(e=> e.Collectorid == col.Collectorid).Select(e=> e.Amount).FirstOrDefault();
                        decimal commission = col.CommissionAmount;

                        if (!col.CommissioIsfix)
                        {
                            commission = (col.RateCommission * amunt) / 100;
                        }

                        col.CollectorCommission += commission;
                }

                await dbcontxt.SaveChangesAsync();
                return new CollectorModelResult { IsSuccess = true, Message = "Effectué", IdCollector = Guid.Empty };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue", IdCollector = Guid.Empty };
            }
        }
        
        public async Task<CollectorModelResult> UpdateCommissionAmount(Models.Collector collector)
        {

            try
            {
                var collectorDb = await dbcontxt.Collector.FirstOrDefaultAsync(e => e.Collectorid == collector.Collectorid);
                if (collectorDb == null)
                {
                    return new CollectorModelResult { IsSuccess = false, Message = $"Collecteur {collector.Name} n'existe pas" };
                }

                decimal commission = collectorDb.CommissionAmount;

                if (!collectorDb.CommissioIsfix)
                {
                    commission = (collectorDb.RateCommission * collector.Amount) / 100;
                }

                collectorDb.CollectorCommission += commission;               

                await dbcontxt.SaveChangesAsync();
                return new CollectorModelResult { IsSuccess = true, Message = "Effectué", IdCollector = Guid.Empty };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue", IdCollector = Guid.Empty };
            }
        }

        public async Task<List<Models.Collector>> FilterCollectors(SearchModel searchModel)
        {
            try
            {
                var query =  dbcontxt.Collector.Include(e => e.Agency).Where(e => e.Collectorcode != CollectorDefayultCode.CollectorCode);

                if (searchModel.Locationid is Guid locationId && locationId != Guid.Empty)
                {
                    query = query.Where(e=> e.Agency.Locationid.Equals(locationId));
                }

                if (searchModel.Agencyid is Guid agencyid && agencyid != Guid.Empty)
                {
                    query = query.Where(e => e.Agencyid.Equals(agencyid));
                }


                    var collectors = await query
                                    .Select(collector => new Models.Collector
                                    {
                                        Collectorid = collector.Collectorid,
                                        Name = "**",
                                        AgencyName = collector.Agency.Name,
                                        Collectorcode = collector.Collectorcode,
                                        Contactpersonlastname = collector.Contactpersonlastname,
                                        Contactpersonfirstname = collector.Contactpersonfirstname,
                                        Gendercode = collector.Gendercode,
                                        Contactpersondob = collector.Contactpersondob,
                                        Nationnality = collector.Nationnality,
                                        Localisation = collector.Localisation,
                                        Agencyid = collector.Agencyid,
                                        Tel1 = collector.Tel1,
                                        CommissioIsfix = collector.CommissioIsfix,
                                        RateCommission = collector.RateCommission,
                                        CommissionAmount = collector.CommissionAmount,
                                        Tel2 = collector.Tel2,
                                        FullName = $"{collector.Contactpersonlastname} {collector.Contactpersonfirstname}",
                                        Email = collector.Email,
                                        Isactive = collector.Isactive,
                                        Mustchangepass = collector.Mustchangepass,
                                        Photourl = collector.Photourl,
                                        Creationdate = collector.Creationdate,
                                        Createdby = collector.Createdby,
                                        Updatedate = collector.Updatedate,
                                        Updatedby = collector.Updatedby,
                                        Maxallowedamountperday = collector.Maxallowedamountperday,
                                        Statut = collector.Isactive == true ? "Activé" : "Désactivé"
                                    })
                                   .ToListAsync();

                if (!string.IsNullOrWhiteSpace(searchModel.CollectorStatus))
                {
                    collectors = collectors.Where(e=> e.Statut.Equals(searchModel.CollectorStatus)).ToList();
                }



                return collectors;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Collector>();
            }
        }  
            
            
            public async Task<CollectorModelResult> VerifyloginCollector(LoginCollectorMd loginCollectorMd)
        {
            try
            {
                var pos = await dbcontxt.Pos.FirstOrDefaultAsync(p => p.Serialnumber.Equals(loginCollectorMd.SerialNumber));
                if (pos == null) { return new CollectorModelResult { IsSuccess = false, Message = "Ce terminal n'est pas enregistré." }; }
                if (pos.StatusPosCode != Const.StatusPosCode.EnService) { return new CollectorModelResult { IsSuccess = false, Message = "Ce terminal n'est pas enregistré." }; }


                var collect = await dbcontxt.Collector.FirstOrDefaultAsync(e => e.Login == loginCollectorMd.Username);
                if (collect == null) { return new CollectorModelResult {IsSuccess = false, Message= "Ce collecteur n'est pas enregistré." }; }
                if(!collect.Isactive ) { return new CollectorModelResult { IsSuccess = false, Message = "Ce collecteur est désactivé." }; }
                var resultCollector = mapper.Map<Db.Collector, Models.Collector>(collect);
                var agencypos = await dbcontxt.Agencypos.FirstOrDefaultAsync(o => o.Posid.Equals(pos.Posid) && o.Agencyid == collect.Agencyid);
                if (agencypos == null) { return new CollectorModelResult { IsSuccess = false, Message = "Ce terminal n'existe pas dans l'agence du collecteur." }; }


                var listznecoll = await dbcontxt.Collectorzones.Where(e=> e.Collectorid == collect.Collectorid).ToListAsync();
                List<string> liststring = listznecoll.Select(e=> e.Zonecode).ToList(); 
                var znepos = await dbcontxt.Zonepos.FirstOrDefaultAsync(e => e.Posid == pos.Posid && liststring.Contains(e.Zonecode));
                if(znepos == null) { return new CollectorModelResult { IsSuccess = false, Message = "Ce terminal n'existe pas dans l'une des zones du collecteur." }; }

                var collpos = await dbcontxt.Collectorpos.FirstOrDefaultAsync(e => e.Posid == znepos.Posid);
                var collZnes = await GetCollectZoneList(collect.Collectorid);
                resultCollector.Zones = collZnes;


                if (collpos != null) 
                { 
                    if(collpos.Collectorid == collect.Collectorid)
                    {
                        return new CollectorModelResult { Collector = resultCollector, IsSuccess = true, Message = "Collecteur trouvé !!" };                       
                    }
                    return new CollectorModelResult { Collector = null, IsSuccess = false, Message = "Ce terminal est affecté à un collecteur." };
                }

               



                return new CollectorModelResult { Collector = resultCollector, IsSuccess = true, Message="Collecteur trouvé !!" };



            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CollectorModelResult { IsSuccess = false, Message = "Erreur survenue", IdCollector = Guid.Empty };
            }



            throw new NotImplementedException();
        }
        #endregion Collector Zones
    }
}
