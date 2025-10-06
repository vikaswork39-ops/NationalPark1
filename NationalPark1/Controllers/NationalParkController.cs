using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NationalPark1.Models;
using NationalPark1.Models.DTOs;
using NationalPark1.Repository.IRepository;

namespace NationalPark1.Controllers
{
    [Route("api/NationalPark")]
    [ApiController]
    public class NationalParkController : Controller
    {
        private readonly INationalParkRepository _nationalparkRepository;
        private readonly IMapper _mapper;
        public NationalParkController(INationalParkRepository nationalParkRepository,IMapper mapper)
        {
           _nationalparkRepository = nationalParkRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GetNationalParks()
        {
            var nationalParkDto = _nationalparkRepository.GetNationalParks().Select(_mapper.Map<NationalPark, NationalParkDto>);
            return Ok(nationalParkDto);//200
        }
        [HttpGet("{nationalParkId:int}",Name ="GetNationalPark")]
        public IActionResult GetNationalPark(int nationalParkId)
        {
            var nationalPark=_nationalparkRepository.GetNationalPark(nationalParkId);
            if (nationalPark == null) return NotFound();//404
            var nationalParkDto = _mapper.Map<NationalParkDto>(nationalPark);
            return Ok(nationalParkDto);

        }
        [HttpPost]
        public IActionResult CreateNationalPark([FromBody]NationalParkDto nationalParkDto)
        {
            if(nationalParkDto == null) return BadRequest();
            if (_nationalparkRepository.NationalParkExists(nationalParkDto.Name))
            {
                ModelState.AddModelError("", "National Park in use!!");
                return StatusCode(StatusCodes.Status404NotFound);
            }
            if (!ModelState.IsValid) return BadRequest();
            var nationalPark = _mapper.Map<NationalParkDto, NationalPark>(nationalParkDto);
            if (!_nationalparkRepository.CreateNationalPark(nationalPark))
            {
                ModelState.AddModelError("", "something want worng While create national Park!!!");
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return CreatedAtRoute("GetNationalPark", new {nationalParkId=nationalPark.Id},nationalPark);
        }
        [HttpPut]
        public IActionResult UpdateNationalPark([FromBody]NationalParkDto nationalParkDto)
        {
            if(nationalParkDto == null)return BadRequest();
            if(!ModelState.IsValid)return BadRequest();
            var nationalPark = _mapper.Map<NationalPark>(nationalParkDto);
            if (!_nationalparkRepository.UpdateNationalPark(nationalPark))
            {
                ModelState.AddModelError("", "something want wrong while delete National park!!");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return NoContent();

        }
        [HttpDelete("{nationalParkId:int}")]
        public IActionResult DeleteNationalPark(int nationalParkId)
        {
            if(!_nationalparkRepository.NationalParkExists(nationalParkId))return BadRequest();
            var nationalPark=_nationalparkRepository.GetNationalPark(nationalParkId);
            if(nationalPark == null)return NotFound();
            if (!_nationalparkRepository.DeleteNationalPark(nationalPark))
            {
                ModelState.AddModelError("", "something want wrong while delete national park!!");
                return StatusCode(StatusCodes.Status500InternalServerError) ;
            }
            return Ok();
        }
    }
}
