using Al_QattawiPoultryAPI.Data;
using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Models
{
    public class Service : IService
    {

       private readonly AppDbContext _context;

        public Service(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddService(ServiceDTO service)
        {
            try
            {
                if (service == null)
                {
                    return false;
                }
                // Add service logic here
                using (_context)
                {
                   await _context.Catogres.AddAsync(service);
                   if(await _context.SaveChangesAsync() > 0)
                       return true;
                   else
                        return false;
                }
               
            }
            catch (Exception)
            {
                // Handle exception
                return false;
            }
        }

        public async Task<bool> DeleteService(int id)
        {
            try
            {
                if (id == 0 || id < 0)
                {
                    return false;
                }
                using (_context)
                {
                    var service = await _context.Catogres.FindAsync(id);
                    if (service != null)
                    {
                        _context.Catogres.Remove(service);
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

        public async Task<List<ServiceDTO>> GetAllServices()
        {
            try
            {
                using (_context)
                {
                    var services = await _context.Catogres.ToListAsync();
                    return services;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new List<ServiceDTO>();
            }
        }

        public async Task<ServiceDTO> GetServiceById(int id)
        {
            try
            {
                if (id == 0 || id < 0)
                {
                    return new ServiceDTO();
                }
                using (_context)
                {
                    var service = await _context.Catogres.Where(item => item.ID == id).FirstOrDefaultAsync();
                    return service!;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new ServiceDTO();
            }
        }

        public async Task<bool> UpdateService(ServiceDTO service)
        {
            try
            {
                if (service == null)
                {
                    return false;
                }
                using (_context)
                {
                    var existingService = await _context.Catogres.FindAsync(service.ID);
                    if (existingService != null)
                    {
                        existingService.Title = service.Title;
                        existingService.Descriptionn = service.Descriptionn;
                        existingService.Image = service.Image;
                      if(await  _context.SaveChangesAsync() > 0)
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
