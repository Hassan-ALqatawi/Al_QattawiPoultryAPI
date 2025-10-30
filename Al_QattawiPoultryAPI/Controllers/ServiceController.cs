using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Controllers
{
    [Route("api/Service")]
    [ApiController]
    [Authorize]
    public class ServiceController : ControllerBase
    {
        private readonly IService _service;
        public ServiceController(IService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllService()
        {
            var services = await _service.GetAllServices();
            return Ok(services);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetServiceById(int id)
        {
            var service = await _service.GetServiceById(id);
            if (service == null)
            {
                return NotFound($"Service with ID {id} not found");
            }
            return Ok(service);
        }

        [HttpPost]
        public async Task<IActionResult> AddService([FromBody] ServiceDTO service)
        {
            if (service == null)
            {
                return BadRequest();
            }
            var result = await _service.AddService(service);
            if (result)
            {
                return CreatedAtAction(nameof(GetServiceById), new { id = service.ID }, service);
            }
            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateService(int id, [FromBody] ServiceDTO service)
        {
            if (id != service.ID)
            {
                return BadRequest();
            }
            var result = await _service.UpdateService(service);
            if (result)
            {
                return Ok("Updated Successfully");
            }
            return NotFound($"Service with ID {id} not found");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var result = await _service.DeleteService(id);
            if (result)
            {
                return Ok("Deleted Successfully");
            }
            return NotFound($"Service with ID {id} not found");
        }
       

    }
}
