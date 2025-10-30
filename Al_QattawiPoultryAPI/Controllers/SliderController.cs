
using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Controllers
{
    [Route("api/Slider")]
    [ApiController]
    [Authorize]
    public class SliderController : ControllerBase
    {
        private readonly ISlider _sliderService;
       

        public SliderController(ISlider sliderService)
        {
            _sliderService = sliderService;
        }

        [HttpPost("AddSlider")]
        public async Task<IActionResult> AddSlider([FromBody] SliderDTO slider)
        {
            if (slider == null)
            {
                return BadRequest("Slider cannot be null");
            }
            var result = await _sliderService.AddSlider(slider);
            if (result)
            {
                return Ok("Slider added successfully");
            }
            else
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [AllowAnonymous]
        [HttpGet("GetAllSliders")]
        public async Task<IActionResult> GetAllSliders()
        {
            var sliders = await _sliderService.GetAllSliders();
            if (sliders == null)
            {
                return NotFound("No sliders found");
            }
            return Ok(sliders);
        }

        [AllowAnonymous]
        [HttpGet("GetSliderById/{id}")]
        public async Task<IActionResult> GetSliderById(int id)
        {
            var slider = await _sliderService.GetSliderById(id);
            if (slider == null)
            {
                return NotFound($"Slider with ID {id} not found");
            }
            return Ok(slider);
        }
        [AllowAnonymous]
        [HttpGet("GetSliderByKind/{kind}")]
        public async Task<IActionResult> GetSliderByKind(int kind)
        {
            var slider = await _sliderService.GetSliderByKind(kind);
            if (slider == null)
            {
                return NotFound($"Slider with Kind {kind} not found");
            }
            return Ok(slider);
        }

        [HttpPut("UpdateSlider")]
        public async Task<IActionResult> UpdateSlider([FromBody] SliderDTO slider)
        {
            if (slider == null)
            {
                return BadRequest("Slider cannot be null");
            }
            var result = await _sliderService.UpdateSlider(slider);
            if (result)
            {
                return Ok("Slider updated successfully");
            }
            else
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("DeleteSlider/{id}")]
        public async Task<IActionResult> DeleteSlider(int id)
        {
            var result = await _sliderService.DeleteSlider(id);
            if (result)
            {
                return Ok("Slider deleted successfully");
            }
            else
            {
                return NotFound($"Slider with ID {id} not found");
            }
        }

    }
}
