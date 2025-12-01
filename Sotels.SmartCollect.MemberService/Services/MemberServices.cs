using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sotels.SmartCollect.MemberService.Db;
using Sotels.SmartCollect.MemberService.Interfaces;
using Sotels.SmartCollect.MemberService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.Services
{
    public class MemberServices : IMember
    {
        private readonly IMapper mapper;
        private readonly ICollects collects;
        private readonly ICollectors collector;
        private readonly ISmartCollectWeb smartCollectWeb;
        private readonly ILogger<MemberServices> logger;
        private readonly sc_memberContext dbcontext;
        public MemberServices(sc_memberContext dbcontext, ICollects collects, ICollectors collector, ILogger<MemberServices> logger, IMapper mapper, ISmartCollectWeb smartCollectWeb)
        {
            this.dbcontext = dbcontext;
            this.logger = logger;
            this.mapper = mapper;
            this.collector = collector;
            this.collects = collects;
            this.smartCollectWeb = smartCollectWeb;
        }

        private static string GetZneName(List<Zone> zones, string zncode)
        {
            string result = "";
            if (zones.Any())
            {
                if (!string.IsNullOrWhiteSpace(zncode))
                {
                    result = zones.Where(e => e.Zonecode.Equals(zncode)).Select(r => r.Name).FirstOrDefault();
                }
            }
            return result;
        }

        public async Task<List<Models.Member>> FilterMembers(SearchModel searchModel)
        {
            try
            {
                // Récupération des zones
                var zones = await collector.GetZones();
                var query = dbcontext.Member.Where(e => !string.IsNullOrEmpty(e.Membercode));

                // Filtrer par agence si un ID valide est fourni
                if (searchModel.Agencyid is Guid agencyId && agencyId != Guid.Empty)
                {
                    var filteredZones = zones.Where(e => e.Agencyid == agencyId).Select(e => e.Zonecode).ToHashSet();
                    query = query.Where(e => filteredZones.Contains(e.Zonecode));
                }

                // Filtrer par code de zone si spécifié
                if (!string.IsNullOrWhiteSpace(searchModel.ZoneCode))
                {
                    query = query.Where(e => e.Zonecode == searchModel.ZoneCode);
                }

                // Exécution de la requête
                var members = await query.Select(member => new Models.Member
                {
                    ZoneName = GetZneName(zones, member.Zonecode),
                    Memberid = member.Memberid,
                    Name = member.Name,
                    Membercode = member.Membercode,
                    Contactpersonlastname = member.Contactpersonlastname,
                    Contactpersonfirstname = member.Contactpersonfirstname,
                    FullName = $"{member.Contactpersonlastname} {member.Contactpersonfirstname}",
                    Gendercode = member.Gendercode,
                    Contactpersondob = member.Contactpersondob,
                    Nationnality = member.Nationnality,
                    IdentityDocument = member.IdentityDocument,
                    IdentityDocumentReference = member.IdentityDocumentReference,
                    IdentityDocumentName = member.IdentityDocumentName,
                    AdditionalIdentityDocument = member.AdditionalIdentityDocument,
                    AdditionalIdentityDocumentName = member.AdditionalIdentityDocumentName,
                    Tel1 = member.Tel1,
                    Tel2 = member.Tel2,
                    Mustchangepass = member.Mustchangepass,
                    Photo = member.Photo,
                    Login = member.Login,
                    Password = member.Password,
                    Email = member.Email,
                    Isactive = member.Isactive,
                    Creationdate = DateTime.UtcNow,
                    Createdby = member.Createdby,
                    Updatedate = DateTime.UtcNow,
                    Photourl = member.Photourl,
                    Updatedby = member.Updatedby,
                    Zonecode = member.Zonecode,
                    Statut = member.Isactive && member.Isaproved ? "Activé"
                             : !member.Isactive && member.Isaproved ? "Désactivé"
                             : "En attente"
                }).ToListAsync();

                // Filtrer par statut si nécessaire
                if (!string.IsNullOrWhiteSpace(searchModel.CollectorStatus))
                {
                    members = members.Where(e => e.Statut == searchModel.CollectorStatus).ToList();
                }

                return members;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Member>();
            }
        }

        //Approuver un membre
        public async Task<Models.CreateMemberModelResult> AproveMember(string code)
        {
            try
            {
               
                var memb = await dbcontext.Member.FirstOrDefaultAsync(e=> e.Membercode == code);
                if(memb != null)
                {
                    memb.Isactive = true; memb.Isaproved = true;
                    await dbcontext.SaveChangesAsync();
                    return new CreateMemberModelResult { IsSuccess = true, Message = "Membre approuvé !!.", };
                }

                return new CreateMemberModelResult { IsSuccess = false, Message = "Ce membre n'existe pas.", };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex);
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue.", };
            }
        }
        private static string GenerateIdentityReference()
        {
            Random r = new();
            var codpass = r.Next(1, 9999).ToString().PadLeft(4);
            string referencePusch = $"CNI-{codpass}";
            return referencePusch;
        }

        public static string CreateRandomPassword(int length = 8)
        {
            string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz0123456789@#$_-";
            Random random = new Random();
            char[] chars = new char[length];
            for (int i = 0; i < length; i++)
            {
                chars[i] = validChars[random.Next(0, validChars.Length)];
            }
            return new string(chars);
        }
        // creation memeber
        public async Task<CreateMemberModelResult> PostMember(Models.Member member)
        {
            try
            {
                if (member.ChannelCode == Const.Channel.TPE)
                {
                    var newuser = new SmartCollectUserIdentity
                    {
                        UserName = member.Login,
                        LockoutEnabled = false,
                        MustChangePassword = true,
                        Email = string.Empty,
                        TempPassword = CreateRandomPassword()
                    };

                    var result = await smartCollectWeb.CreateUserAccount(newuser);

                    if (result.IsSuccess)
                    {
                        member.Password = newuser.TempPassword;
                        member.Ididentity = result.UserId;
                    }
                }

                if (member.IdentityDocumentReference == null || member.IdentityDocumentReference == string.Empty) { member.IdentityDocumentReference = GenerateIdentityReference(); }


                Db.Member member1 = new Db.Member
                {
                    Memberid = Guid.NewGuid(),
                    Name = member.Name,
                    Membercode = GenerateMemberCode(),
                    Contactpersonlastname = member.Contactpersonlastname,
                    Contactpersonfirstname = member.Contactpersonfirstname,
                    Gendercode = member.Gendercode,
                    Contactpersondob = member.Contactpersondob,
                    Nationnality = member.Nationnality,
                    Tel1 = member.Tel1,
                    Login = member.Login,
                    Password = member.Password,
                    Mustchangepass = true, 
                    Ididentity = member.Ididentity,
                    Localisation = string.Empty,
                    IdentityDocumentReference = member.IdentityDocumentReference,
                    Tel2 = member.Tel2,
                    Email = member.Email,
                    Creationdate = DateTime.Now,
                    Createdby = "admin",
                    Updatedate = DateTime.Now,
                    Updatedby = "admin",
                    Zonecode = member.Zonecode,
                    Isactive = true,
                    Isaproved = true

            };


                //string filePath = $"{Directory.GetCurrentDirectory()}{@"/Seed/Images/photo_member.jpg"}"; //** Photo d'identité
                //byte[] decodedFromBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath)));

                //string filePath2 = $"{Directory.GetCurrentDirectory()}{@"/Seed/Images/identity_card.jpg"}"; //**** Pièce d'identité
                //byte[] docBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath2)));

                //string filePath3 = $"{Directory.GetCurrentDirectory()}{@"/Seed/Images/acte_naissance.png"}"; //*** Docs additifs
                //byte[] AdddocBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath3)));

                //member1.Photo = decodedFromBase64;
                //member1.Photourl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(member1.Photo));
                //member1.IdentityDocument = docBase64;
                //member1.IdentityDocumentName = "Pièce d'identité";
                //member1.AdditionalIdentityDocument = AdddocBase64;
                //member1.AdditionalIdentityDocumentName = "Acte de naissance";


                if (member.Photo == null && member.Photourl != string.Empty && member.Photourl != null)
                {
                    member1.Photo = Encoding.UTF8.GetBytes(member.Photourl);
                    member1.Photourl = member.Photourl;
                }

                if (member.Photo != null)
                {
                    member1.Photo = member.Photo;
                    member1.Photourl = member.Photourl;
                }
                if (member.IdentityDocument != null)
                {
                    member1.IdentityDocument = member.IdentityDocument;
                    member1.IdentityDocumentName = member.IdentityDocumentName;
                }

                if (member.AdditionalIdentityDocument != null)
                {
                    member1.AdditionalIdentityDocument = member.AdditionalIdentityDocument;
                    member1.AdditionalIdentityDocumentName = member.AdditionalIdentityDocumentName;
                }

                dbcontext.Member.Add(member1);
                await dbcontext.SaveChangesAsync();

                var resultMember = mapper.Map<Db.Member, Models.Member>(member1);

                return new CreateMemberModelResult { IsSuccess = true, Message = "Adhérent enregistré", Member = resultMember };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue", };
            }

        }

        // Get Member of Zone
        public async Task<CreateMemberModelResult> GetAllMemberOfZones(MemberOfZones memberOfZones)
        {
            try
            {
                if (memberOfZones.Zones.Count() > 0)
                {
                    List<Models.Member> members = new List<Models.Member>();
                    List<string> zonestring = memberOfZones.Zones.Select(x => x.Zonecode).ToList();

                    var member = await dbcontext.Member.Include(m => m.Collectcycle)
                                .Where(m => m.Isactive == true && zonestring.Contains(m.Zonecode)).ToListAsync();

                    members = mapper.Map<List<Db.Member>, List<Models.Member>>(member);

                    List<Models.Member> membs = new List<Models.Member>();

                    foreach (var item in members)
                    {
                        var col = item.Collectcycle.Where(e => e.Isclosed == false && e.Memberid == item.Memberid && e.IsTontine == memberOfZones.IsTontine).ToList();
                        item.Collectcycle = col;
                        membs.Add(item);
                    }

                    var resultcycles = await this.collects.GetCollectsCyclePaidCount(membs);

                    if (resultcycles != null)
                    {
                        return new CreateMemberModelResult { IsSuccess = true, Message = "effectué", GetMembers = resultcycles };
                    }

                    return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue sur le cycle.", GetMembers = null };

                }
                else
                {
                    return new CreateMemberModelResult { IsSuccess = false, Message = "Veuillez avoir une zone", };
                }

            }
            catch (Exception ex)
            {
               Serilog.Log.Error(ex.ToString(), ex);
               return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue.", };
            }

        }

        // generation du code de collecteur
        private string GenerateMemberCode()
        {

            int length = 9;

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


        // creration du cycle d'un member 
        public async Task<CreateMemberModelResult> CreateMemberCycle(CollectCycleMember collectCycleMember)
        {
            try
            {
                Db.Collectcycle collectcycle = new Db.Collectcycle
                {
                    Collectcycleid = Guid.NewGuid(),
                    ActivityId = collectCycleMember.ActivityId,
                    Memberid = collectCycleMember.Memberid,
                    Stake = collectCycleMember.Stake,
                    Negociatedcomission = collectCycleMember.Negociatedcomission,
                    Cyclesubscriptiondate = DateTime.Now,
                     EventDate = DateTime.Now, 
                    Cycledaycount = collectCycleMember.Cycledaycount,
                    Isclosed = false
                };

                dbcontext.Collectcycle.Add(collectcycle);
                await dbcontext.SaveChangesAsync();

                return new CreateMemberModelResult { IsSuccess = true, Message = "effectué" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateMemberModelResult { IsSuccess = false, Message = "echec", };
            }

        }

        // recupérer les cycles d'un membre
        public async Task<List<Models.CollectCycleMember>> GetMembersCycles(Guid memberid)
        {
            try
            {
                var result = await dbcontext.MemberActivities.Where(e => e.Memberid == memberid)
                    .Select(collectCycleMember => new Models.CollectCycleMember
                    {
                        ActivityId = collectCycleMember.ActivityId,
                        Memberid = collectCycleMember.Memberid
                    }).ToListAsync();

                return result;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new List<Models.CollectCycleMember>();
            }
        }



        // get all member
        public async Task<CreateMemberModelResult> GetMembers()
        {
            try
            {
                var members = await dbcontext.Member
                                     .Select(member => new Models.Member
                                     {
                                         Memberid = member.Memberid,
                                         Name = member.Name,
                                         Membercode = member.Membercode,
                                         Contactpersonlastname = member.Contactpersonlastname,
                                         Contactpersonfirstname = member.Contactpersonfirstname,
                                         FullName = $"{member.Contactpersonlastname} {member.Contactpersonfirstname}",
                                         Gendercode = member.Gendercode,
                                         Contactpersondob = member.Contactpersondob,
                                         Nationnality = member.Nationnality,
                                         IdentityDocument = member.IdentityDocument,
                                         IdentityDocumentReference = member.IdentityDocumentReference,
                                         IdentityDocumentName = member.IdentityDocumentName,
                                         AdditionalIdentityDocument = member.AdditionalIdentityDocument,
                                         AdditionalIdentityDocumentName = member.AdditionalIdentityDocumentName,
                                         Tel1 = member.Tel1,
                                         Tel2 = member.Tel2,
                                         Mustchangepass = member.Mustchangepass,
                                         Photo = member.Photo,
                                         Login = member.Login,
                                         Password = member.Password,
                                         Email = member.Email,
                                         Isactive = member.Isactive,
                                         Creationdate = DateTime.Now,
                                         Createdby = member.Createdby,
                                         Updatedate = DateTime.Now,
                                         Photourl = member.Photourl,
                                         Updatedby = member.Updatedby,
                                         Zonecode = member.Zonecode,
                                         Statut = member.Isactive == true && member.Isaproved == true ? "Activé" : member.Isactive == false && member.Isaproved == true ? "Désactivé": "En attente"
                                     })
                                    .ToListAsync();

                return new CreateMemberModelResult { GetMembers = members, IsSuccess = true, Message = string.Empty };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue.", };
            }
        }

        // recuperer un member par son code
        public async Task<Models.Member> GetMemberByCode(string memberCode)
        {
            try
            {
                var memberExist = dbcontext.Member.Any(m => m.Membercode == memberCode);
                if (memberExist)
                {
                    var member = await dbcontext.Member.Include(m => m.Collectcycle).SingleAsync(m => m.Membercode == memberCode);
                    var resultMember = mapper.Map<Db.Member, Models.Member>(member);
                    return resultMember;
                }
                return null;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return null;
            }
        }
        
        public async Task<Models.Member> GetMemberByLogin(string login)
        {
            try
            {
                var memberExist = dbcontext.Member.Any(m => m.Login == login);
                if (memberExist)
                {
                    var member = await dbcontext.Member.Include(m => m.Collectcycle).SingleAsync(m => m.Login == login);
                    var resultMember = mapper.Map<Db.Member, Models.Member>(member);
                    return resultMember;
                }
                return new Models.Member();
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new Models.Member();
            }
        }


        public async Task<CreateMemberModelResult> CreateMemberMultipl(Models.MembersMultiple membersMultiple)
        {
            try
            {
                List<string> telstring = membersMultiple.Members.Select(e => e.Tel1).ToList();
                List<string> loginstring = membersMultiple.Members.Select(e => e.Login).ToList();
                List<string> emailstring = membersMultiple.Members.Select(e => e.Email).ToList();
                List<Models.Zone> zonelist = membersMultiple.Members.Select(e => new Models.Zone { Zonecode = e.Zonecode }).ToList();

                var zones = await collector.GetZones();
               
                if (zones.Any())
                {
                    List<string> znestring = zones.Select(e => e.Zonecode).ToList();
                    var zone = zonelist.Where(e => !znestring.Contains(e.Zonecode)).FirstOrDefault();
                    if (zone != null) { return (new CreateMemberModelResult { IsSuccess = false, Message = $"La zone avec le code: {zone.Zonecode} n'existe pas. " }); }

                }

                var existmb = await dbcontext.Member.FirstOrDefaultAsync(e => telstring.Contains(e.Tel1));
                if (existmb != null)
                {
                    return (new CreateMemberModelResult { IsSuccess = false, Message = $" Le mobile {existmb.Tel1} existe déjà. " });
                }
                var existlogin = await dbcontext.Member.FirstOrDefaultAsync(e => loginstring.Contains(e.Login));
                if (existlogin != null)
                {
                    return (new CreateMemberModelResult { IsSuccess = false, Message = $" L'identifiant {existlogin.Login} existe déjà. " });
                }
                var existmail = await dbcontext.Member.FirstOrDefaultAsync(e => emailstring.Contains(e.Email));
                if (existmail != null)
                {
                    return (new CreateMemberModelResult { IsSuccess = false, Message = $" L'email {existmail.Email} existe déjà. " });
                }

                List<Db.Member> model = membersMultiple.Members.Select(member => new Db.Member
                {
                    Memberid = Guid.NewGuid(),
                    Name = member.Name,
                    Membercode = GenerateMemberCode(),
                    Contactpersonlastname = member.Contactpersonlastname,
                    Contactpersonfirstname = member.Contactpersonfirstname,
                    Gendercode = member.Gendercode,
                    Contactpersondob = member.Contactpersondob,
                    Nationnality = member.Nationnality,
                    Tel1 = member.Tel1,
                    Login = member.Login,
                    Photourl = member.Photourl,
                    Password = member.Password,
                    Mustchangepass = true,
                    Ididentity = member.Ididentity,
                    IdentityDocument = member.IdentityDocument,
                     IdentityDocumentName = member.IdentityDocumentName,
                     AdditionalIdentityDocument = member.AdditionalIdentityDocument,
                     AdditionalIdentityDocumentName = member.AdditionalIdentityDocumentName,
                    Localisation = string.Empty,
                    IdentityDocumentReference = member.IdentityDocumentReference,
                    Tel2 = member.Tel2,
                    Email = member.Email,
                    Creationdate = DateTime.Now,
                    Createdby = "admin",
                    Photo = member.Photo,
                    Updatedate = DateTime.Now,
                    Updatedby = "admin",
                    Zonecode = member.Zonecode,
                }).ToList();

                dbcontext.Member.AddRange(model);
                await dbcontext.SaveChangesAsync();

                return new CreateMemberModelResult { IsSuccess = true, Message = "Membres créés" };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        // mise a jour  member
        public async Task<CreateMemberModelResult> UpdateMember(Models.Member member)
        {

            try
            {
                var memberExist = await dbcontext.Member.FirstOrDefaultAsync(m => m.Memberid == member.Memberid);
                if (memberExist != null)
                {

                    if (member.Photo != null)
                    {
                        memberExist.Photo = member.Photo;
                        memberExist.Photourl = member.Photourl;
                    }
                    if (member.IdentityDocument != null)
                    {
                        memberExist.IdentityDocument = member.IdentityDocument;
                        memberExist.IdentityDocumentName = member.IdentityDocumentName;
                    }

                    if (member.AdditionalIdentityDocument != null)
                    {
                        memberExist.AdditionalIdentityDocument = member.AdditionalIdentityDocument;
                        memberExist.AdditionalIdentityDocumentName = member.AdditionalIdentityDocumentName;
                    }
                    memberExist.Memberid = member.Memberid;
                    memberExist.Name = member.Name;
                    memberExist.Membercode = member.Membercode;
                    memberExist.IdentityDocumentReference = member.IdentityDocumentReference;
                    memberExist.Contactpersonlastname = member.Contactpersonlastname;
                    memberExist.Contactpersonfirstname = member.Contactpersonfirstname;
                    memberExist.Gendercode = member.Gendercode;
                    memberExist.Contactpersondob = member.Contactpersondob;
                    memberExist.Nationnality = member.Nationnality;
                    memberExist.Tel1 = member.Tel1;
                    memberExist.Mustchangepass = member.Mustchangepass;
                    memberExist.Password = member.Password;
                    memberExist.Tel2 = member.Tel2;
                    memberExist.Email = member.Email;
                    memberExist.Isactive = member.Isactive;
                    memberExist.Creationdate = DateTime.Now;
                    memberExist.Createdby = "admin";
                    memberExist.Updatedate = DateTime.Now;
                    memberExist.Updatedby = "admin";
                    memberExist.Zonecode = member.Zonecode;

                    await dbcontext.SaveChangesAsync();
                    return new CreateMemberModelResult { IsSuccess = true, Member = member, Message = "Effetué" };
                }

                return new CreateMemberModelResult { IsSuccess = false, Message = "Member n'existe pas" };


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue." };

            }
        }
        public async Task<CreateMemberModelResult> ResetPassword(Models.Member member)
        {

            try
            {
                var memberExist = await dbcontext.Member.FirstOrDefaultAsync(m => m.Memberid == member.Memberid);
                if (memberExist != null)
                {

                    if (member.Photo != null)
                    {
                        memberExist.Photo = member.Photo;
                        memberExist.Photourl = member.Photourl;
                    }
                    if (member.IdentityDocument != null)
                    {
                        memberExist.IdentityDocument = member.IdentityDocument;
                        memberExist.IdentityDocumentName = member.IdentityDocumentName;
                    }

                    if (member.AdditionalIdentityDocument != null)
                    {
                        memberExist.AdditionalIdentityDocument = member.AdditionalIdentityDocument;
                        memberExist.AdditionalIdentityDocumentName = member.AdditionalIdentityDocumentName;
                    }

                    memberExist.Mustchangepass = member.Mustchangepass;
                    memberExist.Password = member.Password;
                    memberExist.Creationdate = DateTime.Now;
                    memberExist.Updatedate = DateTime.Now;
                    memberExist.Updatedby = "admin";
                  

                    await dbcontext.SaveChangesAsync();
                    return new CreateMemberModelResult { IsSuccess = true, Member = member, Message = "Effetué" };
                }

                return new CreateMemberModelResult { IsSuccess = false, Message = "Member n'existe pas" };


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue." };

            }
        }


        public async Task<ExpCreatDatesCyclesModel> GetDateExpirationCycle(Guid cycleid)
        {
            try
            {

                var CycleMember = await dbcontext.Collectcycle.FirstOrDefaultAsync(m => m.Collectcycleid == cycleid);

                if (CycleMember == null)
                {
                    return new ExpCreatDatesCyclesModel { IsSuccess = false, Message = "null" };
                }
                var resultCollectCycleMember = mapper.Map<Db.Collectcycle, Models.Collectcycle>(CycleMember);

                DateTime dateTimeDayExpiration = resultCollectCycleMember.Cyclesubscriptiondate.AddDays(resultCollectCycleMember.Cycledaycount);


                return new ExpCreatDatesCyclesModel
                {
                    Cycledaycount = resultCollectCycleMember.Cycledaycount,
                    IsSuccess = true,
                    Message = "Trouvé",
                    SuscribtionDayCycle = resultCollectCycleMember.Cyclesubscriptiondate,
                    DateexpirationCycle = dateTimeDayExpiration,
                    Isclosed = resultCollectCycleMember.Isclosed,
                    Stake = resultCollectCycleMember.Stake
                };


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new ExpCreatDatesCyclesModel { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<List<Models.Collectcycle>> ListCollectcycles(SearchModel searchModel)
        {
            try
            {
                if (searchModel.StartDate == default)
                    searchModel.StartDate = DateTime.Now.Date.AddDays(-1);
                if (searchModel.EndDate == default)
                    searchModel.EndDate = DateTime.Now.Date;
                searchModel.StartDate = searchModel.StartDate.Date;
                searchModel.EndDate = searchModel.EndDate.Date.AddHours(23).AddMinutes(59);


                //var members = await dbcontext.Member.ToListAsync();
                //var collectors = await collector.GetAllCollector();
                var activities = await collects.GetActivities();

                var query = dbcontext.Collectcycle.Include(e=> e.Member)
                           .Where(e => e.Cyclesubscriptiondate >= searchModel.StartDate.Date && e.Cyclesubscriptiondate <= searchModel.EndDate);
                              
                if (searchModel.Memberid != Guid.Empty)
                {
                    query = query.Where(e => e.Memberid.Equals(searchModel.Memberid));
                    //members = members.Where(e => e.Memberid.Equals(searchModel.Memberid)).ToList();
                }

                //if (searchModel.ActivityId != Guid.Empty)
                //{
                //    query = query.Where(e => e.ActivityId.Equals(searchModel.ActivityId));
                //    ac = collectors.Where(e => e.Collectorid.Equals(searchModel.Collectorid)).ToList();
                //}


                var collectcycles = await query
                    .Select(e => new Models.Collectcycle
                    {
                        Collectcycleid = e.Collectcycleid,  
                        Name = e.Name,
                        EventDate = e.EventDate,    
                        Statut = e.Isclosed == true? Const.StatutCollectcycle.Closed : Const.StatutCollectcycle.NotClosed,
                        Type = e.IsTontine == true? Const.CollectcycleType.Tontine: Const.CollectcycleType.Activity,
                        MemberName = $"{e.Member.Contactpersonlastname} {e.Member.Contactpersonfirstname}",
                        CyclesubscriptiondateString = e.Cyclesubscriptiondate.ToString("dd/MM/yyyy")
                    })
                    .ToListAsync();



                return collectcycles;


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Collectcycle>();
            }
        }
        
        public async Task<Models.Collectcycle> SingleCollectcycleByActivityMember(SearchModel searchModel)
        {
            try
            {
                var collectcycle = await dbcontext.Collectcycle.Include(e=> e.Member)
                           .Where(e => e.Memberid == searchModel.Memberid
                           && e.ActivityId == searchModel.ActivityId)
                    .Select(e => new Models.Collectcycle
                    {
                        Collectcycleid = e.Collectcycleid,  
                        Name = e.Name,
                        EventDate = e.EventDate,
                        Statut = e.Isclosed == true? Const.StatutCollectcycle.Closed : Const.StatutCollectcycle.NotClosed,
                        Type = e.IsTontine == true? Const.CollectcycleType.Tontine: Const.CollectcycleType.Activity,
                        MemberName = $"{e.Member.Contactpersonlastname} {e.Member.Contactpersonfirstname}",
                        CyclesubscriptiondateString = e.Cyclesubscriptiondate.ToString("dd/MM/yyyy")
                    })
                    .FirstOrDefaultAsync();
                return collectcycle;


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new Models.Collectcycle();
            }
        }



        // recuperer les genre
        public async Task<CreateMemberModelResult> GetGenders()
        {
            try
            {
                var memberExists = dbcontext.Gender.Any();
                if (memberExists)
                {
                    var memberList = await dbcontext.Gender.ToListAsync();
                    var resultList = mapper.Map<IEnumerable<Db.Gender>, IEnumerable<Models.Gender>>(memberList);
                    return new CreateMemberModelResult { IsSuccess = true, Message = "OK", GetGenders = resultList };
                }
                return new CreateMemberModelResult { IsSuccess = false, Message = "echec", };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateMemberModelResult { IsSuccess = false, Message = "echec", };
            }
        }


        // recuperer les pays
        public async Task<CreateMemberModelResult> GetCountries()
        {
            try
            {
                var memberExists = dbcontext.Country.Any();
                if (memberExists)
                {
                    var memberList = await dbcontext.Country.ToListAsync();
                    var resultList = mapper.Map<IEnumerable<Db.Country>, IEnumerable<Models.Country>>(memberList);
                    return new CreateMemberModelResult { IsSuccess = true, Message = "OK", GetCountries = resultList };
                }
                return new CreateMemberModelResult { IsSuccess = false, Message = "echec", };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateMemberModelResult { IsSuccess = false, Message = "echec", };
            }
        }

        //Créer multiple cycle
        public async Task<CreateMemberModelResult> CreateCycleMemberMulti(List<CollectCycleMember> collectCycleMember)
        {
            try
            {


                var collectcycle = collectCycleMember.Select(c => new Db.Collectcycle
                {
                    Collectcycleid = Guid.NewGuid(),
                    ActivityId = c.ActivityId,
                    Memberid = c.Memberid,
                    Stake = c.Stake,
                    IsTontine = c.IsTontine,
                    EventDate = DateTime.Now,
                    Name = c.Name,
                    Negociatedcomission = c.Negociatedcomission,
                    Cyclesubscriptiondate = DateTime.Now,
                    Cycledaycount = c.Cycledaycount,
                    Isclosed = false
                }).ToList();

                var memactiv = collectCycleMember.Select(e => new Db.MemberActivity { ActivityId = e.ActivityId, Memberid = e.Memberid }).ToList();

                dbcontext.MemberActivities.AddRange(memactiv);
                dbcontext.Collectcycle.AddRange(collectcycle);
                await dbcontext.SaveChangesAsync();

                return new CreateMemberModelResult { IsSuccess = true, Message = "Affiliation" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue.", };
            }
        }

        //Supprimer multiple cycle
        public async Task<CreateMemberModelResult> DeleteActivityMemberMulti(List<Models.MemberActivity> memberActivities)
        {
            try
            {
                Guid membid = memberActivities.Select(e => e.Memberid).FirstOrDefault();
                List<string> myList = memberActivities.Select(e => e.ActivityId.ToString()).ToList();
                var res = await dbcontext.MemberActivities
                    .Where(e => myList.Contains(e.ActivityId.ToString()) && e.Memberid == membid).ToListAsync();

                dbcontext.MemberActivities.RemoveRange(res);
                await dbcontext.SaveChangesAsync();

                return new CreateMemberModelResult { IsSuccess = true, Message = "Activités" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue.", };
            }
        }

        //Affilier membres à une activité

        public async Task<CreateMemberModelResult> CreateMemActivityMulti(List<CollectCycleMember> collectCycleMember)
        {
            try
            {


                var collectcycle = collectCycleMember.Select(c => new Db.Collectcycle
                {
                    Collectcycleid = Guid.NewGuid(),
                    ActivityId = c.ActivityId,
                    Memberid = c.Memberid,
                    Stake = c.Stake,
                    IsTontine = c.IsTontine,
                    Name = c.Name,
                    EventDate = DateTime.Now,
                    Negociatedcomission = c.Negociatedcomission,
                    Cyclesubscriptiondate = DateTime.Now,
                    Cycledaycount = c.Cycledaycount,
                    Isclosed = false
                }).ToList();

                var memactiv = collectCycleMember.Select(e => new Db.MemberActivity { ActivityId = e.ActivityId, Memberid = e.Memberid }).ToList();

                dbcontext.MemberActivities.AddRange(memactiv);
                dbcontext.Collectcycle.AddRange(collectcycle);
                await dbcontext.SaveChangesAsync();

                return new CreateMemberModelResult { IsSuccess = true, Message = "Adhérent(s) affilié(s)" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue.", };
            }
        }


        //Supprimer membres à une activité
        public async Task<CreateMemberModelResult> DeleteMemActivityMulti(List<Models.MemberActivity> memberActivities)
        {
            try
            {

                var memactiv = memberActivities.Select(e => new Db.MemberActivity
                {
                    ActivityId = e.ActivityId,
                    Memberid = e.Memberid
                }).ToList();


                var listcycles = new List<Db.Collectcycle>();


               foreach (var memberActivity in memactiv) {

                    var md = await dbcontext.Collectcycle.FirstOrDefaultAsync(e=> e.ActivityId == memberActivity.ActivityId && e.Memberid == memberActivity.Memberid );
                   if( md != null ) { listcycles.Add(md); }
                }


                dbcontext.MemberActivities.RemoveRange(memactiv);

                if( listcycles.Count > 0 ) { dbcontext.Collectcycle.RemoveRange(listcycles); }               

                await dbcontext.SaveChangesAsync();

                return new CreateMemberModelResult { IsSuccess = true, Message = "Adhérent(s) dissocié(s)" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue.", };
            }
        }

        public async Task<List<Models.Member>> GetActivityMembers(Guid activityid)
        {
            try
            {


                var members = await (from pd in dbcontext.Member
                                     join od in dbcontext.MemberActivities on pd.Memberid equals od.Memberid
                                     orderby pd.Name
                                     select new
                                     {
                                         od.Memberid,
                                         pd.Name,
                                         od.ActivityId,
                                         pd.Contactpersonlastname,
                                         pd.Contactpersonfirstname,
                                         pd.Tel1
                                     })
                             .Where(e => e.ActivityId == activityid)
                             .Select(e =>
                             new Models.Member
                             {
                                 Name = e.Name,
                                 Contactpersonfirstname = e.Contactpersonfirstname,
                                 Contactpersonlastname = e.Contactpersonlastname,
                                 Tel1 = e.Tel1,
                                 Memberid = e.Memberid
                             }).ToListAsync();

                return members;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new List<Models.Member>();
            }
        }

        public async Task<List<Models.Member>> GetNotAffiliatedMembers(Guid activityid)
        {
            try
            {

                var activity = await dbcontext.MemberActivities.Where(e => e.ActivityId == activityid).ToListAsync();
                List<string> memb = activity.Select(r => r.Memberid.ToString()).ToList();

                var members = await dbcontext.Member.Where(e => e.Isactive == true && !memb.Contains(e.Memberid.ToString()))
                             .Select(e =>
                             new Models.Member
                             {
                                 Name = e.Name,
                                 Contactpersonfirstname = e.Contactpersonfirstname,
                                 Contactpersonlastname = e.Contactpersonlastname,
                                 Tel1 = e.Tel1,
                                 Memberid = e.Memberid
                             }).ToListAsync();


                return members;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new List<Models.Member>();
            }
        }

        public async Task<List<Models.Collectcycle>> GetMembersActivities(Guid id)
        {
            try
            {
                
                var query = dbcontext.Collectcycle.Include(e => e.Member).Where(e => e.Memberid == id );
                var collectcycles = await query
                                    .Select(e => new Models.Collectcycle
                                    {
                                        Collectcycleid = e.Collectcycleid,
                                        Name = e.Name,
                                        Statut = e.Isclosed == true ? Const.StatutCollectcycle.Closed : Const.StatutCollectcycle.NotClosed,
                                        Type = e.IsTontine == true ? Const.CollectcycleType.Tontine : Const.CollectcycleType.Activity,
                                        MemberName = $"{e.Member.Contactpersonlastname} {e.Member.Contactpersonfirstname}",
                                        CyclesubscriptiondateString = e.Cyclesubscriptiondate.ToString("dd/MM/yyyy")
                                    })
                                    .ToListAsync();



                return collectcycles;


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Collectcycle>();
            }
        }

        public async Task<CreateMemberModelResult> ClosingCollectCycles(List<string> activityIdstring)
        {

            try
            {
                var collectcycles = await dbcontext.Collectcycle.Where(e=> e.Isclosed == false && activityIdstring.Contains(e.ActivityId.ToString())).ToListAsync(); 

                if(collectcycles.Any() )
                {
                    collectcycles.ForEach(e => { e.Isclosed = true; });
                    await dbcontext.SaveChangesAsync(); 

                }
                return new CreateMemberModelResult { IsSuccess = true, Message = "Cycle(s) fermé(s)." };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<CreateMemberModelResult> CloseMemberCycle(Models.CloseCycleMd collectcycle)
        {
            try
            {
                var collectcycles = await dbcontext.Collectcycle
                    .Where(e => e.Isclosed == false && e.Collectcycleid == collectcycle.Collectcycleid && e.Memberid == collectcycle.Memberid).FirstOrDefaultAsync();

                if (collectcycles != null)
                {
                    collectcycles.Isclosed = true;
                    await dbcontext.SaveChangesAsync();

                }
                return new CreateMemberModelResult { IsSuccess = true, Message = "Cycle fermé." };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new CreateMemberModelResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<List<Models.Member>> GetCollectcycleMembers(Guid activityid)
        {
            try
            {


                var members = await dbcontext.Member.Include(e=> e.Collectcycle)
                               .Where(m => m.Collectcycle
                                   .Any(c => c.ActivityId == activityid && c.Memberid == m.Memberid))
                              .Select(e =>
                             new Models.Member
                             {
                                 Name = e.Name,
                                 Contactpersonfirstname = e.Contactpersonfirstname,
                                 Contactpersonlastname = e.Contactpersonlastname,
                                 Tel1 = e.Tel1,
                                 Memberid = e.Memberid,
                                 Collectcycle = e.Collectcycle.Select(e=> new Models.Collectcycle { ActivityId = e.ActivityId, Collectcycleid = e.Collectcycleid  }).ToList()
                             }).ToListAsync();
               

                return members;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new List<Models.Member>();
            }
        }
    }

}
