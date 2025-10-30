using Al_QattawiPoultryAPI.Models;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Interfaces
{
    public interface ISlider
    {
        Task<List<SliderDTO>> GetAllSliders();
        Task<SliderDTO> GetSliderById(int id);
        Task<SliderDTO> GetSliderByKind(int kind);
        Task<bool> AddSlider(SliderDTO slider);
        Task<bool> UpdateSlider(SliderDTO slider);
        Task<bool> DeleteSlider(int id);
    }
}
