using Al_QattawiPoultryAPI.Data;
using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Models
{
    public class OurBusinees: IOurBusiness
    {
       private readonly AppDbContext _context;
        public OurBusinees(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> AddNewOurBusiness(OurBusinessDTO ourBusiness)
        {
            try
            {
                using (_context) { 
                    _context.OurBusiness.Add(ourBusiness);
                    var rusalt = await _context.SaveChangesAsync();
                    if (rusalt > 0)
                    {
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception )
            {
                // Handle exception
                return false;
            }
        }
        public async Task<bool> DeleteOurBusiness(int id)
        {
            try
            {
                if (id == 0 || id < 0)
                {
                    return false;
                }
                using (_context)
                {
                    var ourBusiness = await _context.OurBusiness.FindAsync(id);
                    if (ourBusiness != null)
                    {
                        _context.OurBusiness.Remove(ourBusiness);
                       if( await _context.SaveChangesAsync() > 0)
                          return true;
                    }
                    return false;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return false;
            }
        }
        public async Task<List<OurBusinessDTO>> GetAllOurBusiness()
        {
            try
            {
                using (_context)
                {
                    var services = await _context.OurBusiness.ToListAsync();
                    return services;
                }
            }
            catch (Exception )
            {
                // Handle exception
                return new List<OurBusinessDTO>();
            }
        }
        public async Task<OurBusinessDTO> GetOurBusinessById(int id)
        {
            try
            {
                if (id == 0 || id < 0)
                {
                    return new OurBusinessDTO();
                }
                using (_context)
                {
                    var service = await _context.OurBusiness.Where(item => item.Id == id).FirstOrDefaultAsync();
                    return service!;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new OurBusinessDTO();
            }
        }
        public async Task<bool> UpdateOurBusiness(OurBusinessDTO ourBusiness)
        {
            try
            {
                if (ourBusiness == null)
                {
                    return false;
                }
                using (_context)
                {
                    var existingService = await _context.OurBusiness.FindAsync(ourBusiness.Id);
                    if (existingService != null)
                    {
                        existingService.Path = ourBusiness.Path;
                        
                      
                       if(await _context.SaveChangesAsync() > 0)
                          return true;
                    }
                    return false;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return false;
            }
        }
    }
    
}
