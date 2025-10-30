using Al_QattawiPoultryAPI.Data;
using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Models
{
    public class Slider : ISlider
    {
        private readonly AppDbContext _appDbContext;

        public Slider(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<bool> AddSlider(SliderDTO slider)
        {
            try
            {
                using (_appDbContext)
                {
                   

                   await _appDbContext.Sliders.AddAsync(slider);
                   if(await _appDbContext.SaveChangesAsync() >0)
                       return true;
                    else
                        return false;
                }
            }
            catch (Exception)
            {
                // Log the exception
                return false;
            }
        }

        public async Task<bool> DeleteSlider(int id)
        {
            try
            {
                using (_appDbContext)
                {
                    var slider = await _appDbContext.Sliders.FindAsync(id);
                    if (slider != null)
                    {
                        _appDbContext.Sliders.Remove(slider);
                      if(await  _appDbContext.SaveChangesAsync() >0)
                        return true ;
                    }
                    return false;
                }
            }
            catch (Exception)
            {
                // Log the exception
                return false;
            }
        }

        public async Task<List<SliderDTO>> GetAllSliders()
        {
            try
            {
                using (_appDbContext)
                {
                    var sliders = await _appDbContext.Sliders.ToListAsync();
                    return sliders;
                }
            }
            catch (Exception)
            {
                // Log the exception
                return new List<SliderDTO>();
            }
        }

        public async Task<SliderDTO> GetSliderById(int id)
        {
            try
            {
                using (_appDbContext)
                {
                    var slider = await _appDbContext.Sliders.FindAsync(id);
                    if (slider == null)
                    {
                        return new SliderDTO();
                    }
                   
                    return slider;
                }
            }
            catch (Exception)
            {
                // Log the exception
                return new SliderDTO ();
            }
        }
        public async Task<SliderDTO> GetSliderByKind(int kind)
        {
            try
            {
                using (_appDbContext)
                {
                    var slider = await _appDbContext.Sliders
                        .AsNoTracking()
                        .Where(s => s.Kind == kind)
                        .FirstOrDefaultAsync();
                    if (slider == null)
                    {
                        return new SliderDTO();
                    }
                   
                    return slider;
                }
            }
            catch (Exception)
            {
                // Log the exception
                return new SliderDTO();
            }
        }

        public async Task<bool> UpdateSlider(SliderDTO slider)
        {
            try
            {
                using (_appDbContext)
                {
                   _appDbContext.Sliders.Update(slider);
                   if(await _appDbContext.SaveChangesAsync() > 0)
                       return  true;
                   else
                        return false;
                }

               
            }
            catch (Exception)
            {
                // Log the exception
                return false;
            }
        }
    }
}
