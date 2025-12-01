using Microsoft.AspNetCore.Mvc;
using Refit;
using Sotels.SmartCollect.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.Web.Interfaces
{
    public interface Icollector
    {

        [Get("/api/Collector/updateTempPass/{collectorid}")]
        Task<StandardResultModel> updateTempPass(Guid collectorid);

        [Post("/api/Collector/VerifyloginCollector")]
        Task<StandardResultModel> VerifyloginCollector(LoginCollectorMd loginCollectorMd);

        [Get("/api/Collector/GetAllCollectors")]
        Task<List<Collector>> GetListCollectors();

        [Get("/api/Collector/GetCountryList")]
        Task<List<Country>> GetCountryList();

        [Get("/api/Collector/GetGenderList")]
        Task<List<Gender>> GetGenderList();

        [Get("/api/Collector/GetOneCollector/{id}")]
        Task<Collector> GetOneCollector(Guid id);
        
        [Get("/api/Collector/GetCollectorByLogin/{login}")]
        Task<Collector> GetCollectorByLogin(string login);

        [Post("/api/Collector/CreateCollectorMultipl")]
        Task<StandardResultModel> CreateCollectorMultipl(Models.CollectorMultiple collectormultipl);


        [Post("/api/Collector/FilterCollectors")]
        Task<List<Models.Collector>> FilterCollectors(SearchModel searchModel);

        [Post("/api/Collector/CreateCollector")]
        Task<StandardResultModel> CreateCollector(Models.Collector collector);

        [Put("/api/Collector/UpdateCollector")]
        Task<StandardResultModel> UpdateCollector(Models.Collector collector);
        
        [Post("/api/Collector/Passwordchanged")]
        Task<StandardResultModel> Passwordchanged(Models.Collector collector);

        //*********************** Zones **************************
        [Get("/api/Collector/GetCollectZoneList/{collectorid}")]
        Task<List<Zone>> GetCollectZoneList(Guid collectorid);

        [Get("/api/Collector/GetZoneNoAffected/{collectorid}")]
        Task<List<Zone>> GetZoneNoAffected(Guid collectorid);

        [Post("/api/Collector/AffiliationZoneCollector")]
        Task<StandardResultModel> AffiliationZoneCollector(List<Models.CollectorZone> collectorZone);

        [Post("/api/Collector/DeleteZoneCollector")]
        Task<StandardResultModel> DeleteZoneCollector(List<Models.CollectorZone> collectorZone);

      

    }
}
