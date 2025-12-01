using Microsoft.AspNetCore.Mvc;
using Refit;
using Sotels.SmartCollect.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.Web.Interfaces
{
    public interface Imember
    {
        [Post("/api/Member/FilterMembers")]
        Task<List<Member>> FilterMembers(Models.SearchModel searchModel);

        [Get("/api/Member/ApproveMember/{code}")]
        Task<StandardResultModel> ApproveMember(string code);

        [Get("/api/Member/GetActivityMembers/{activityid}")]
        Task<List<Member>> GetActivityMembers(Guid activityid);
        
        [Get("/api/Member/ListMembers")]
        Task<List<Member>> GetLisMembers();

        [Get("/api/Member/GetNotAffiliatedMembers/{activityid}")]
        Task<List<Member>> GetNotAffiliatedMembers(Guid activityid);

        [Get("/api/Member/GetListGenders")]
        Task<List<Gender>> GetListGenders();
        
        [Get("/api/Member/GetCountries")]
        Task<List<Country>> GetCountries();

        [Get("/api/Member/GetSingleMember/{code}")]
        Task<Member> GetSingleMember(string code);
        
        [Get("/api/Member/GetMemberByLogin/{login}")]
        Task<Member> GetMemberByLogin(string login);
        
        [Post("/api/Member/CreateMember")]
        Task<StandardResultModel> CreateMember(Models.Member member);
        
        [Post("/api/Member/CreateCycleMember")]
        Task<StandardResultModel> CreateCycleMember(Models.Members.CollectCycleMember collectCycle);

        [Put("/api/Member/PutMember")]
        Task<StandardResultModel> PutMember(Models.Member member);
        
        [Post("/api/Member/ResetPassword")]
        Task<StandardResultModel> ResetPassword(Models.Member member);

        [Get("/api/Member/GetDatesCycles/{id}")]
        Task<Models.Members.ExpCreatDatesCyclesModel> GetDatesCycles(Guid id);      
       
        [Post("/api/Member/CreateCycleMemberMulti")]
        Task<StandardResultModel> CreateCycleMemberMulti(List<Models.Members.CollectCycleMember> collectCycle);
        
        [Post("/api/Member/DeleteActivityMemberMulti")]
        Task<StandardResultModel> DeleteActivityMemberMulti(List<Models.Members.MemberActivity> memberActivities);
        
        [Post("/api/Member/CreateMemActivityMulti")]
        Task<StandardResultModel> CreateMemActivityMulti(List<Models.Members.CollectCycleMember> collectCycle);

        [Post("/api/Member/DeleteMemActivityMulti")]
        Task<StandardResultModel> DeleteMemActivityMulti(List<Models.Members.MemberActivity> memberActivities);

        [Post("/api/Member/ListCollectcycles")]
        Task<List<Models.Collectcycle>> ListCollectcycles(SearchModel searchModel);

        [Get("/api/Member/GetMembersActivities/{id}")]
        Task<List<Models.Collectcycle>> GetMembersCollectcycles(Guid id);

        [Post("/api/Member/CreateMemberMultipl")]
        Task<StandardResultModel> CreateMemberMultipl(Models.MembersMultiple membersMultiple);
    }
}
