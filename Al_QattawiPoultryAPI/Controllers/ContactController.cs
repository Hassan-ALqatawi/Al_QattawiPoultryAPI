using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Controllers
{
    [Route("api/Contact")]
    [ApiController]
    [Authorize]
    public class ContactController : ControllerBase
    {
        private readonly IContact _contact;
        public ContactController(IContact contact)
        {
            _contact = contact;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllContact()
        {
            var contacts = await _contact.GetAllContacts();
            return Ok(contacts);
        }

        [AllowAnonymous]
        [HttpGet("GetContact")]
        public async Task<IActionResult> GetContact()
        {
            var contacts = await _contact.GetContact();
            return Ok(contacts);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetContactById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var contact = await _contact.GetContactById(id);
            if (contact == null)
            {
                return NotFound($"Slider with ID {id} not found");
            }
            return Ok(contact);
        }


        [HttpPost]
        public async Task<IActionResult> AddContact([FromBody] ContactDTO contact)
        {
            if (contact == null)
            {
                return BadRequest();
            }
            var result = await _contact.AddContact(contact);
            if (result)
            {
                return CreatedAtAction(nameof(GetContactById), new { id = contact.ID }, contact);
            }
            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(int id, [FromBody] ContactDTO contact)
        {
            if (contact == null || id <= 0 || id != contact.ID)
            {
                return BadRequest();
            }
            var result = await _contact.UpdateContact(contact);
            if (result)
            {
                return Ok("Contact updated successfully");
            }
            return BadRequest();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var result = await _contact.DeleteContact(id);
            if (result)
            {
                return Ok("Contact deleted successfully");
            }
            return NotFound();
        }

    }
}
