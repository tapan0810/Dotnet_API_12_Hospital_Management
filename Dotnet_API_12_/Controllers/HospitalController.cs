using Dotnet_API_12_.Entities.Dtos.HospitalDtos;
using Dotnet_API_12_.Services.HospitalServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Dotnet_API_12_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HospitalController(IHospitalService hospitalService) : ControllerBase
    {
        [HttpGet("All")]
        public async Task<ActionResult<List<GetAllHospitalDto>>> GetAllHospital(int pageNumber = 1, int pageSize=10)
        {
            var hospital = await hospitalService.GetAllHospital(pageNumber,pageSize);

            if(hospital is null ||  hospital.Count == 0)
            {
                return BadRequest("No Hospital Found");
            }

            return Ok(hospital);    
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GetHospitalByIdDto>> GetHospitalById(int id)
        {
            var hospital = await hospitalService.GetHospitalById(id);

            if(hospital is null)
            {
                return BadRequest("No Hospital is present with this ID");
            }

            return Ok(hospital);
        }

        [HttpPost]
        public async Task<ActionResult<GetHospitalByIdDto>> CreateHospital(CreateHospitalDto create)
        {
            var hospital = await hospitalService.CreateHospital(create);

            if (hospital is null)
                return BadRequest("Invalid object");

            return CreatedAtAction(nameof(GetHospitalById), new { id = hospital.HospitalId }, hospital);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> DeleteStudent(int id)
        {
            var hospital = await hospitalService.DeleteHospital(id);

            if (!hospital)
                return BadRequest("No Student with this ID is present");

            return NoContent();

        }

    }
}
