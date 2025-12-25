using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.Dto;
using NZWalks.API.Repositories;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository walkRepository;
        private readonly ILogger<WalksController> logger;

        //DI mapper
        public WalksController(IMapper mapper, IWalkRepository walkRepository,
            ILogger<WalksController> logger)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
            this.logger = logger;
        }
        //Creat Method
        //httppost 
        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles ="Writer")]
        public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addWalkRequestDto)
        {
            //Map Dto To Walk Domain Model
            var walkDomainModel = mapper.Map<Walk>(addWalkRequestDto);

            await walkRepository.CreatAsync(walkDomainModel);
            //Map walkDomainModel to WalkDto
            var walkDto = mapper.Map<WalkDto>(walkDomainModel);
            return Ok(walkDto);
        }
        //get all values
        [HttpGet]
        //[Authorize(Roles ="Reader")]//临时注释，test logger
        public async Task<IActionResult> GetAll()
        {
            //Add logging to Text File or Console
            //logger.LogInformation("GetAll Method of WalksController was invoked");
            //logger.LogWarning("this is warning log");
            //logger.LogError("this is error log");

            //Use Global Exception Handling
            //throw new Exception("this is a new Exception");
            List<Walk> walks = await walkRepository.GetWalkAllAsync();
            logger.LogInformation($"Finished GetAll Method of WalksController request with data: " +
                $"{JsonSerializer.Serialize(walks)}");
            //Map walk Domain model to Dto
            return Ok(mapper.Map<List<WalkDto>>(walks));
        }
        // get by Id
        [HttpGet]
        [Route("{id:Guid}")]
        //[Authorize(Roles ="Reader")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var walkDomainModel = await walkRepository.GetWalkByIdAsync(id);
            if (walkDomainModel == null)
            {
                return NotFound();
            }
            //Map Domain Model to Dto
            var walkDto = mapper.Map<WalkDto>(walkDomainModel);
            return Ok(walkDto);
        }
        //update value
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles ="Writer")]
        public async Task<IActionResult> UpdateWalkAsync(UpdateWalkRequestDto updateWalkRequestDto, Guid id)
        {
            //Map addWalkRequestDto to walkDomainModel
            var walkDomainmodel = mapper.Map<Walk>(updateWalkRequestDto);
            walkDomainmodel = await walkRepository.UpdateWalkAsync(walkDomainmodel, id);
            if (walkDomainmodel == null)
            {
                return NotFound();
            }
            // Map walkDomainModel to DTO
            var walkDto = mapper.Map<WalkDto>(walkDomainmodel);
            return Ok(walkDto);
        }
        //delete a value
        [HttpDelete]
        [Route("{id:Guid}")]
        //[Authorize(Roles ="Writer")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedWalkDomainModel = await walkRepository.DeleteWalkByIdAsync(id);
            if (deletedWalkDomainModel == null)
            {
                return NotFound();
            }
            //Map walkDomainModel to DTO
            var walkDto = mapper.Map<WalkDto> (deletedWalkDomainModel);
            return Ok(walkDto);
        }
    }
}
