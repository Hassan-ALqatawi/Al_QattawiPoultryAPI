using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Controllers
{
    [Route("api/Protacted")]
    [ApiController]
    [Authorize]
    public class ProtactedController : ControllerBase
    {
        private readonly IProtacted _protacted;
        public ProtactedController(IProtacted protacted)
        {
            _protacted = protacted;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllProtacted()
        {
            var protacteds = await _protacted.GetAllProtected();
            if(protacteds == null)
            {
               return NotFound("Not Found Protacted");
            }
            return Ok(protacteds);
        } 
        
        [AllowAnonymous]
        [HttpGet("GetAllChicks")]
        public async Task<IActionResult> GetAllChicks()
        {
            var protacteds = await _protacted.GetAllChicks();
            if(protacteds == null)
            {
               return NotFound("Not Found Protacted");
            }
            return Ok(protacteds);
        }
          
        [AllowAnonymous]
        [HttpGet("GetTopSixChicks")]
        public async Task<IActionResult> GetTopSixChicks()
        {
            var protacteds = await _protacted.GetTopSixChicks();
            if(protacteds == null)
            {
               return NotFound("Not Found Protacted");
            }
            return Ok(protacteds);
        }

         [AllowAnonymous]
        [HttpGet("GetAllMedicine")]
        public async Task<IActionResult> GetAllMedicine()
        {
            var protacteds = await _protacted.GetAllMedicines();
            if(protacteds == null)
            {
               return NotFound("Not Found Protacted");
            }
            return Ok(protacteds);
        }
        
        [AllowAnonymous]
        [HttpGet("GetTopFiveMedicine")]
        public async Task<IActionResult> GetTopFiveMedicine()
        {
            var protacteds = await _protacted.GetTopFiveMedicines();
            if(protacteds == null)
            {
               return NotFound("Not Found Protacted");
            }
            return Ok(protacteds);
        }

        [AllowAnonymous]
        [HttpGet("GetAllGuidance")]
        public async Task<IActionResult> GetAllGuidance()
        {
            var protacteds = await _protacted.GetAllGuidance();
            if(protacteds == null)
            {
               return NotFound("Not Found Protacted");
            }
            return Ok(protacteds);
        }


        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProtactedById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var protacted = await _protacted.GetProtectedById(id);
            if (protacted == null)
            {
                return NotFound($"Protacted with ID {id} not found"); 
            }
            return Ok(protacted);
        }

        
        [HttpPost("AddProtact")]
        public async Task<IActionResult> AddProtacted([FromBody] ProtactedDTO protacted)
        {
            if (protacted == null)
            {
                return BadRequest();
            }
            var result = await _protacted.AddProtected(protacted);
            if (result)
            {
                return CreatedAtAction(nameof(GetProtactedById), new { id = protacted.ID }, protacted);
            }
            return BadRequest();
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateProtacted( [FromBody] ProtactedDTO protacted)
        {
            if (protacted == null )
            {
                return BadRequest();
            }
           

            var result = await _protacted.UpdateProtected(protacted);
            if (result)
            {
                return Ok("Updated Successfully");
            }
            return NotFound($"Protacted with ID {protacted.ID } not found");
        }

        [HttpPut("UpdatePrice/{id}")]
        public async Task<IActionResult> UpdatePriceProtacted(int id, UpdatePriceProtacted updatePriceProtacted)
        {
            if (id <= 0 || updatePriceProtacted.Id <= 0 || updatePriceProtacted.Id != id)
            {
                return BadRequest();
            }
            var result = await _protacted.UpdatePriceProtected(updatePriceProtacted);
            if (result)
            {
                return Ok("Updated Successfully");
            }
            return NotFound($"Protacted with ID {id} not found");
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProtacked(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var result = await _protacted.DeleteProtected(id);
            if (result)
            {
                return Ok("Deleted Successfully");
            }
            return NotFound($"Protacted with ID {id} not found");
        }
    }
}
