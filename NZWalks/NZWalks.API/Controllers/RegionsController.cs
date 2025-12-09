using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.Dto;
using NZWalks.API.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext _dbContext;
        private readonly IRegionRepository _regionRepository;
        private readonly IMapper _mapper;

        public RegionsController(NZWalksDbContext dbContext, IRegionRepository regionRepository, IMapper mapper) 
        {
            _dbContext = dbContext;
            _regionRepository = regionRepository;
            _mapper = mapper;
        }
        /*
        [HttpGet]
        public IActionResult GetAll() {
            var Regions = _dbContext.Regions.ToList();
            return Ok(Regions);
        }*/
        
        //Get Regions 
        //GET:/api/Regions?filterOn=Name&filterQuery=Track&&sortBy=Name&isAscending=true
        [HttpGet]
        [Authorize(Roles ="Reader")]
        public async Task <IActionResult> GetAll([FromQuery] string?filterOn, [FromQuery] string? filterQuery, 
            [FromQuery] string? sortBy, [FromQuery]bool?isAscending, [FromQuery] int pageNum, [FromQuery]int pageSize)
        {

            //get data from domain models
            var regionsDomain = await _regionRepository.GetAllAsync(filterOn,filterQuery,sortBy,
                isAscending??true,pageNum,pageSize);
            //var regionsDomain =  _dbContext.Regions.ToList();
            //map domain models to dto-models
            var regionsDto = _mapper.Map<List<RegionDto>>(regionsDomain);
            
            return Ok(regionsDto);
            
        }

        //GET SINGLE REGION BY ID
        [HttpGet]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //var Region = _dbContext.Regions.Find(id);
            // Get regions Domain-Model from database
            var regionDomain = await _regionRepository.GetByIdAsync(id);
            if (regionDomain == null)
            {
                return NotFound();
            }
            //Map region domain-model to region dto
            var regionsDto = _mapper.Map<RegionDto>(regionDomain);
            /*var regionsDto = new RegionDto()
            {
                Id = regionDomain.Id,
                Name = regionDomain.Name,
                Code = regionDomain.Code,
                RegionImageUrl = regionDomain.RegionImageUrl
            };*/
            return Ok(regionsDto);
        }
        //use post Creat a Region 
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles ="Writer")]
        public async Task<IActionResult> Creat([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            //Map Region Dto to Region Domain Model

            var regionDomainModel = _mapper.Map<Region>(addRegionRequestDto);
            /*var regionDomainModel = new Region()
            {
                Code = addRegionRequestDto.Code,
                Name = addRegionRequestDto.Name,
                RegionImageUrl = addRegionRequestDto.RegionImageUrl
            };*/

            //Use Domain Model to Creat Region
            await _regionRepository.CreatAsync(regionDomainModel);
            //Map Domain Model back to Dto
            var regionsDto = _mapper.Map<RegionDto>(regionDomainModel);
            //var regionsDto = new RegionDto()
            //{
            //    Id = regionDomainModel.Id,
            //    Name = regionDomainModel.Name,
            //    Code = regionDomainModel.Code,
            //    RegionImageUrl = regionDomainModel.RegionImageUrl
            //};
            return CreatedAtAction(nameof(GetById), new { id = regionsDto.Id }, regionsDto);
        }
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        [Authorize(Roles ="Writer")]
        public async Task<IActionResult> Update([FromBody]UpdateRegionRequestDto updateRegionReqestDto, [FromRoute] Guid id)
        {
            //Update Region Domain Model 
            //TODO
            var regionDomainModel = _mapper.Map<Region>(updateRegionReqestDto);
            /*var regionDomainModel =  new Region()
            {
                Name = updateRegionReqestDto.Name,
                Code = updateRegionReqestDto.Code,
                RegionImageUrl = updateRegionReqestDto.RegionImageUrl
            };*/
            //Check Region Domain Model by ID
            await _regionRepository.UpdateAsync(regionDomainModel, id);

            //Map Region Domain Model to Dto
            var regionDto = _mapper.Map<RegionDto>(regionDomainModel);
            /*var regionDto = new RegionDto()
            {
                Id = regionDomainModel.Id,
                Name = regionDomainModel.Name,
                Code = regionDomainModel.Code,
                RegionImageUrl = regionDomainModel.RegionImageUrl
            };*/
            return Ok(regionDto);//TODO
        }
        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles ="Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            //Check if Region Exist
            var regionDomainModel = await _regionRepository.DeleteAsync(id);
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
