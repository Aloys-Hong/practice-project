using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public class SQLWalkRepository : IWalkRepository
    {
        private readonly NZWalksDbContext _dbContext;
        public SQLWalkRepository(NZWalksDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Walk> CreatAsync(Walk walk)
        {
            await _dbContext.Walks.AddAsync(walk);
            await _dbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk?> DeleteWalkByIdAsync(Guid id)
        {
            var walkDomainModel = _dbContext.Walks.FirstOrDefault(x=>x.Id==id);
            if (walkDomainModel == null)
            {
                return null; 
            }
            _dbContext.Walks.Remove(walkDomainModel);
            await _dbContext.SaveChangesAsync();
            return walkDomainModel;
        }

        public async Task<List<Walk>> GetWalkAllAsync()
        {
            var walks= await _dbContext.Walks.Include("Difficulty").Include("Region").ToListAsync();
            return walks;
        }

        public async Task<Walk?> GetWalkByIdAsync(Guid id)
        {
            var walkDomainModel = await _dbContext.Walks.Include("Difficulty").Include("Region").FirstOrDefaultAsync(x=>x.Id==id);
            
            return walkDomainModel;
        }

        public async Task<Walk?> UpdateWalkAsync(Walk walk, Guid id)
        {
            var walkDomainModel = await _dbContext.Walks.FirstOrDefaultAsync(x=>x.Id==id);
            if(walkDomainModel == null)
            {
                return null;
            }
            walkDomainModel.DifficultyId = walk.DifficultyId;
            walkDomainModel.WalkImageUrl = walk.WalkImageUrl;
            walkDomainModel.LengthInKm = walk.LengthInKm;
            walkDomainModel.Description = walk.Description;
            walkDomainModel.Name = walk.Name;
            walkDomainModel.RegionId = walk.RegionId;

            await _dbContext.SaveChangesAsync();
            return walkDomainModel;
        }
    }
}
