using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Sotels.SmartCollect.CollectService.Db;
using Sotels.SmartCollect.CollectService.Interfaces;
using Sotels.SmartCollect.CollectService.Models;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Sotels.SmartCollect.CollectService.Services
{
    public class ActivityService : IActivity
    {
        private readonly IMember _member;
        private readonly sc_collectContext _context;
        public ActivityService(sc_collectContext dbcontext, IMember member)
        {
            _member = member;
            _context = dbcontext;
        }

        public async Task<ResultModel> ClosingCollectCycles(List<string> activityIdstring)
        {
            try
            {
                var result = await _member.ClosingCollectCycles(activityIdstring);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new ResultModel { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<ResultModel> CreateActivity(Models.Activity activity)
        {
            try
            {
                var md = new Db.Activity
                {
                    ActivityId = Guid.NewGuid(),
                    Amount = activity.Amount,
                    CreateBy = activity.CreateBy,
                    MemberCount = activity.MemberCount,
                    Description = activity.Description,
                    Isactive = true,
                    EndDate = (DateTime)activity.EndDate,
                    IsPeriodic = activity.IsPeriodic,
                    IsTontine = activity.IsTontine,
                    Name = activity.Name,
                    PaymentCount = activity.PaymentCount,
                    StartDate = (DateTime)activity.StartDate,
                    UpdateBy = activity.UpdateBy,
                    UpdateDate = DateTime.Now
                };

               

                if (activity.Photo == null && activity.Photourl != string.Empty && activity.Photourl != null)
                {
                    md.Photo = Encoding.UTF8.GetBytes(activity.Photourl);
                    md.Photourl = activity.Photourl;
                }

                if (activity.Photo != null)
                {
                    md.Photo = activity.Photo;
                    md.Photourl = activity.Photourl;
                }

                _context.Activities.Add(md);
                await _context.SaveChangesAsync();
                return new ResultModel { IsSuccess = true, Message = "Enregistrement effectué." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new ResultModel { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<ResultModel> DesableActivities(List<string> activityIdstring)
        {
            try
            {
                var activities = await _context.Activities.Where(e => activityIdstring.Contains(e.ActivityId.ToString())).ToListAsync();
                if (activities.Any())
                {
                    activities.ForEach(activity => { activity.Isactive = false; activity.UpdateDate = DateTime.Now; activity.UpdateBy = "System"; });
                    await _context.SaveChangesAsync();  
                }
                return new ResultModel { IsSuccess = true, Message="Activités désactivées!!" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new ResultModel { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<List<Models.Activity>> GetActivities()
        {
            try
            {
                NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat; nfi.NumberGroupSeparator = " ";

                var activities = await _context.Activities.Select(activity =>
                                                                    new Models.Activity
                                                                    {
                                                                        ActivityId = activity.ActivityId,
                                                                        Amount = activity.Amount,
                                                                        CreateBy = activity.CreateBy,
                                                                        Isactive = activity.Isactive,
                                                                        Statut = activity.Isactive == true ? "Activé":"Désactivé",
                                                                        MemberCount = activity.MemberCount,
                                                                        Description = activity.Description,
                                                                        AmountString = Convert.ToInt64(activity.Amount).ToString("N0", nfi),
                                                                        EndDate = activity.EndDate,
                                                                        EndDateString = activity.EndDate.ToString("dd/MM/yyyy"),
                                                                        StartDateString = activity.StartDate.ToString("dd/MM/yyyy"),
                                                                        IsPeriodic = activity.IsPeriodic,
                                                                        IsTontine = activity.IsTontine,
                                                                        Name = activity.Name,
                                                                        PaymentCount = activity.PaymentCount,
                                                                        StartDate = activity.StartDate,
                                                                        UpdateBy = activity.UpdateBy,
                                                                        UpdateDate = activity.UpdateDate,
                                                                        Photo = activity.Photo,
                                                                        Photourl = activity.Photourl
                                                                    }).ToListAsync();

                return activities;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Activity>();
            }
        }

        public async Task<List<Models.Activity>> GetActivitiesExpireded()
        {
            try
            {
                NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat; nfi.NumberGroupSeparator = " ";

                var activities = await _context.Activities.Where(e=> e.Isactive == true && e.EndDate < DateTime.Now)
                                                          .Select(activity =>
                                                                    new Models.Activity
                                                                    {
                                                                        ActivityId = activity.ActivityId,
                                                                        Isactive = activity.Isactive,
                                                                        EndDate = activity.EndDate,
                                                                        IsTontine = activity.IsTontine,
                                                                        Name = activity.Name,
                                                                        StartDate = activity.StartDate
                                                                    }).ToListAsync();

                return activities;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Activity>();
            }
        }

        public async Task<List<Models.Activity>> GetAllActivitiesPending(Guid memberid)
        {
            try
            {
                NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat; nfi.NumberGroupSeparator = " ";
                List<Db.Activity> activities = new(); 
                List<Models.Activity> activitiesresult = new(); 
                var cycles = await _member.GetMembersCycles(memberid);

                if (cycles.Any())
                {
                    List<string> cyclestring = cycles.Select(s => s.ActivityId.ToString()).ToList();

                    activities = await _context.Activities.Where(e => e.Isactive == true && !cyclestring.Contains(e.ActivityId.ToString())).ToListAsync();


                }
                else
                {
                    activities = await _context.Activities.Where(e =>  e.Isactive == true).ToListAsync();
                }


                    activitiesresult = activities.Select(activity =>
                                                                   new Models.Activity
                                                                   {
                                                                       ActivityId = activity.ActivityId,
                                                                       Amount = activity.Amount,
                                                                       MemberCount = activity.MemberCount,
                                                                       CreateBy = activity.CreateBy,
                                                                       Description = activity.Description,
                                                                       EndDate = activity.EndDate,
                                                                       EndDateString = activity.EndDate.ToString("dd/MM/yyyy"),
                                                                       StartDateString = activity.StartDate.ToString("dd/MM/yyyy"),
                                                                       IsPeriodic = activity.IsPeriodic,
                                                                       IsTontine = activity.IsTontine,
                                                                       Name = activity.Name,
                                                                       AmountString = Convert.ToInt64(activity.Amount).ToString("N0", nfi),
                                                                       PaymentCount = activity.PaymentCount,
                                                                       StartDate = activity.StartDate,
                                                                       UpdateBy = activity.UpdateBy
                                                                   }).ToList();
                

                

                return activitiesresult;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Activity>();
            }
        }

        public async Task<List<Models.Activity>> GetMembersActivities(Guid memberid)
        {
            try
            {
                NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat; nfi.NumberGroupSeparator = " ";
                List<Db.Activity> activities = new();
                List<Models.Activity> activitiesresult = new();
                var cycles = await _member.GetMembersCycles(memberid);
                List<string> cyclestring = new();


                if (cycles.Any())
                {
                     cyclestring = cycles.Select(s => s.ActivityId.ToString()).ToList();

                    activities = await _context.Activities.Where(e => cyclestring.Contains(e.ActivityId.ToString())).ToListAsync();
                }
                //else
                //{
                //    activities = await _context.Activities.Where(e => e.EndDate > DateTime.Now).ToListAsync();
                //}

                activitiesresult = activities.Select(activity =>
                                                               new Models.Activity
                                                               {
                                                                   ActivityId = activity.ActivityId,
                                                                   Amount = activity.Amount,
                                                                   MemberCount = activity.MemberCount,
                                                                   CreateBy = activity.CreateBy,
                                                                   Description = activity.Description,
                                                                   EndDate = activity.EndDate,
                                                                   IsPeriodic = activity.IsPeriodic,
                                                                   AmountString = Convert.ToInt64(activity.Amount).ToString("N0", nfi),
                                                                   IsTontine = activity.IsTontine,
                                                                   EndDateString = activity.EndDate.ToString("dd/MM/yyyy"),
                                                                   StartDateString = activity.StartDate.ToString("dd/MM/yyyy"),
                                                                   Name = activity.Name,
                                                                   PaymentCount = activity.PaymentCount,
                                                                   StartDate = activity.StartDate,
                                                                   UpdateBy = activity.UpdateBy
                                                               }).ToList();




                return activitiesresult;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.Activity>();
            }
        }

        public async Task<Models.Activity> GetSingleActivity(Guid id)
        {
            try
            {
                var activity = await _context.Activities.Where(activity => activity.ActivityId == id)
                                                        .Select(activity => new Models.Activity
                                                        {
                                                            ActivityId = activity.ActivityId,
                                                            Amount = activity.Amount,
                                                            CreateBy = activity.CreateBy,
                                                            Description = activity.Description,
                                                            EndDate = activity.EndDate,
                                                            Isactive = activity.Isactive,
                                                            MemberCount = activity.MemberCount,
                                                            EndDateString = activity.EndDate.ToString("dd/MM/yyyy"),
                                                            StartDateString = activity.StartDate.ToString("dd/MM/yyyy"),
                                                            IsPeriodic = activity.IsPeriodic,
                                                            IsTontine = activity.IsTontine,
                                                            Name = activity.Name,
                                                            PaymentCount = activity.PaymentCount,
                                                            StartDate = activity.StartDate,
                                                            UpdateBy = activity.UpdateBy,
                                                            UpdateDate = activity.UpdateDate,
                                                            Photo = activity.Photo,
                                                            Photourl = activity.Photourl
                                                        }).FirstOrDefaultAsync();
                return activity;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
        }

        public async Task<ResultModel> UpdateActivity(Models.Activity activity)
        {
            try
            {
                var activit = await _context.Activities.FirstOrDefaultAsync(e => e.ActivityId == activity.ActivityId);
                if (activit == null) { return new ResultModel { IsSuccess = false, Message = "Cette activité n'existe pas." }; }

                if (activity.Photo != null)
                {
                    activit.Photo = activity.Photo;
                    activit.Photourl = activity.Photourl;
                }



                
                activit.Amount = activity.Amount;
                activit.Description = activity.Description;
                activit.EndDate = (DateTime)activity.EndDate;
                activit.MemberCount = activity.MemberCount;
                activit.IsPeriodic = activity.IsPeriodic;
                activit.IsTontine = activity.IsTontine;
                activit.Isactive = activity.Isactive;
                activit.Name = activity.Name;
                activit.PaymentCount = activity.PaymentCount;
                activit.StartDate = (DateTime)activity.StartDate;
                activit.UpdateBy = activity.UpdateBy;
                activit.UpdateDate = DateTime.Now;







                await _context.SaveChangesAsync();

                return new ResultModel { IsSuccess = true, Message = "Modification effectuée" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new ResultModel { IsSuccess = false, Message = "Erreur survenue." };
            }
        }
    }
}
