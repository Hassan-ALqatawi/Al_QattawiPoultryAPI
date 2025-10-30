using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Controllers
{
    [Route("api/OurBusiness")]
    [ApiController]
    [Authorize]
    public class OurBusinessController : ControllerBase
    {
        private readonly IOurBusiness _IourBusiness;

        public OurBusinessController(IOurBusiness ourBusiness)
        {
            _IourBusiness = ourBusiness;
        }

        [HttpPost("AddNewOurBusiness")]
        public async Task<IActionResult> AddNewOurBusiness([FromBody] OurBusinessDTO ourBusiness)
        {
            if (ourBusiness == null)
            {
                return BadRequest("Invalid data.");
            }
            var result = await _IourBusiness.AddNewOurBusiness(ourBusiness);
            if (result)
            {
                return Ok("Added successfully.");
            }
            return BadRequest("Failed to add.");
        }

        [HttpDelete("DeleteOurBusiness/{id}")]
        public async Task<IActionResult> DeleteOurBusiness(int id)
        {
            var result = await _IourBusiness.DeleteOurBusiness(id);
            if (result)
            {
                return Ok("Deleted successfully.");
            }
            return BadRequest("Failed to delete.");
        }

        [HttpPut("UpdateOurBusiness")]
        public async Task<IActionResult> UpdateOurBusiness([FromBody] OurBusinessDTO ourBusiness)
        {
            if (ourBusiness == null)
            {
                return BadRequest("Invalid data.");
            }
            var result = await _IourBusiness.UpdateOurBusiness(ourBusiness);
            if (result)
            {
                return Ok("Updated successfully.");
            }
            return BadRequest("Failed to update.");
        }

        [AllowAnonymous]
        [HttpGet("GetAllOurBusiness")]
        public async Task<IActionResult> GetAllOurBusiness()
        {
            var result = await _IourBusiness.GetAllOurBusiness();
            if (result == null)
            {
                return NotFound("No data found.");
            }
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetOurBusinessById/{id}")]
        public async Task<IActionResult> GetOurBusinessById(int id)
        {
            var result = await _IourBusiness.GetOurBusinessById(id);
            if (result == null)
            {
                return NotFound("No data found.");
            }
            return Ok(result);
        }
    }
}
