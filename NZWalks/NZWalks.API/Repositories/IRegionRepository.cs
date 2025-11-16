using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.Dto;

namespace NZWalks.API.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Region>> GetAllAsync();
        Task<Region?> GetByIdAsync([FromRoute] Guid id);
        Task<Region> CreatAsync(Region region);
        Task<Region?> UpdateAsync(Region region, Guid id);
        Task<Region?> DeleteAsync(Guid id);
    }
}
