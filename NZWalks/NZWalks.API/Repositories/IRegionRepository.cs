using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.Dto;

namespace NZWalks.API.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Region>> GetAllAsync(string?filterOn =null,string?filterQuery=null,
            string? sortBy = null, bool isAScending = true, int pageNum = 1, int pageSzie = 10);
        Task<Region?> GetByIdAsync([FromRoute] Guid id);
        Task<Region> CreatAsync(Region region);
        Task<Region?> UpdateAsync(Region region, Guid id);
        Task<Region?> DeleteAsync(Guid id);
    }
}
