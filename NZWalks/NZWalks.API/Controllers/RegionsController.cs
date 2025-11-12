using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.Dto;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext _dbContext;
        public RegionsController(NZWalksDbContext dbContext) {
            _dbContext = dbContext;
        }
        /*
        [HttpGet]
        public IActionResult GetAll() {
            var Regions = _dbContext.Regions.ToList();
            return Ok(Regions);
        }*/
        //Map domain to Dto
        [HttpGet]
        public async Task <IActionResult> GetAll()
        {
            //get data from domain models
            var regionsDomain = await _dbContext.Regions.ToListAsync();
            //map domain models to dto-models
            var regionsDto = new List<RegionDto>();
            foreach (var regionDomain in regionsDomain)
            {
                regionsDto.Add(new RegionDto()
                {
                    Id = regionDomain.Id,
                    Name = regionDomain.Name,
                    Code = regionDomain.Code,
                    RegionImageUrl = regionDomain.RegionImageUrl

                });
            }
            return Ok(regionsDto);
        }


        //GET SINGLE REGION BY ID
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //var Region = _dbContext.Regions.Find(id);
            // Get regions Domain-Model from database
            var regionDomain = await _dbContext.Regions.FirstOrDefaultAsync(x=>x.Id==id);
            if (regionDomain == null)
            {
                return NotFound();
            }
            //Map region domain-model to region dto
            var regionsDto = new RegionDto()
            {
                Id = regionDomain.Id,
                Name = regionDomain.Name,
                Code = regionDomain.Code,
                RegionImageUrl = regionDomain.RegionImageUrl
            };
            return Ok(regionsDto);
        }
        //use post Creat a Region 
        [HttpPost]
        public async Task<IActionResult> Creat([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            //Map Region Dto to Region Domain Model
            var regionDomainModel = new Region()
            {
                Code = addRegionRequestDto.Code,
                Name = addRegionRequestDto.Name,
                RegionImageUrl = addRegionRequestDto.RegionImageUrl
            };

            //Use Domain Model to Creat Region
            await _dbContext.Regions.AddAsync(regionDomainModel);
            await _dbContext.SaveChangesAsync();
            //Map Domain Model back to Dto
            var regionsDto = new RegionDto()
            {
                Id = regionDomainModel.Id,
                Name = regionDomainModel.Name,
                Code = regionDomainModel.Code,
                RegionImageUrl = regionDomainModel.RegionImageUrl
            };
            return CreatedAtAction(nameof(GetById), new { id = regionsDto.Id }, regionsDto);
        }
        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Update([FromBody]UpdateRegionReqestDto updateRegionReqestDto, [FromRoute] Guid id)
        {
            //Check Region Domain Model by ID
            var regionDomainModel = await _dbContext.Regions.FirstOrDefaultAsync(x=>x.Id==id);
            if(regionDomainModel == null)
            {
                return NotFound();
            }
            //Update Region Domain Model 
            regionDomainModel.Name = updateRegionReqestDto.Name;
            regionDomainModel.Code = updateRegionReqestDto.Code;
            regionDomainModel.RegionImageUrl = updateRegionReqestDto.RegionImageUrl;
            await _dbContext.SaveChangesAsync();
            //Map Region Domain Model to Dto
            var regionDto = new RegionDto()
            {
                Id = regionDomainModel.Id,
                Name = regionDomainModel.Name,
                Code = regionDomainModel.Code,
                RegionImageUrl = regionDomainModel.RegionImageUrl
            };
            return Ok(regionDto);//TODO
        }
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            //Check if Region Exist
            var regionDomainModel = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if (regionDomainModel == null)
            {
                return NotFound();
            }
            _dbContext.Regions.Remove(regionDomainModel);
            await _dbContext.SaveChangesAsync();
            //If you want return deleted items back to Dto,do following:
            var regionDto = new RegionDto()
            {
                Id = regionDomainModel.Id,
                Name = regionDomainModel.Name,
                Code = regionDomainModel.Code,
                RegionImageUrl = regionDomainModel.RegionImageUrl
            };
            return Ok(regionDto);
            //If NOT,Just Return OK();
        }

        /*public IActionResult GetAllRegions()
        {
            var Regions = new List<Region>()
            {
                new Region() {
                    Id = Guid.NewGuid(),
                    Name = "Auckland Region",
                    Code = "AKL",
                    RegionImageUrl="",
                },
                new Region() {
                    Id = Guid.NewGuid(),
                    Name = "Auckland Region",
                    Code = "AKL",
                    RegionImageUrl="",
                }
            };
        return Ok(Regions);

        } */
    }
}
