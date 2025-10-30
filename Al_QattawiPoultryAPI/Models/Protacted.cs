using Al_QattawiPoultryAPI.Data;
using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Models
{
    public class Protacted : IProtacted
    {
       
        private readonly AppDbContext _context;
        public Protacted(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> AddProtected(ProtactedDTO protacted)
        {
            try
            {
                if (protacted == null)
                {
                    return false;
                }
                using (_context)
                {
                   await _context.Protacteds.AddAsync(protacted);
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


        public async Task<bool> DeleteProtected(int id)
        {
            try
            {
                if (id == 0 || id < 0)
                {
                    return false;
                }
                using (_context)
                {
                    var protacted = await _context.Protacteds.FindAsync(id);
                    if (protacted != null)
                    {
                        _context.Protacteds.Remove(protacted);
                       if(await _context.SaveChangesAsync() > 0)
                        return true;
                       else
                            return false;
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

        public async Task<List<ProtactedDTO>> GetAllProtected()
        {
            try
            {
                using (_context)
                {
                    var protectedList = await _context.Protacteds.ToListAsync();
                    return protectedList;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new List<ProtactedDTO>();
            }
        } 
        public async Task<List<ProtactedDTO>> GetAllChicks()
        {
            try
            {
                using (_context)
                {
                    var protectedList = await _context.Protacteds.Where(item => item.ServiceId == 1) .ToListAsync();
                    return protectedList;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new List<ProtactedDTO>();
            }
        }
        public async Task<List<ProtactedDTO>> GetTopSixChicks()
        {
            try
            {
                using (_context)
                {
                    var protectedList = await _context.Protacteds.
                        Where(item => item.ServiceId == 1)
                        .Take(6)
                        .ToListAsync();
                    return protectedList;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new List<ProtactedDTO>();
            }
        }
        public async Task<List<ProtactedDTO>> GetAllMedicines()
        {
            try
            {
                using (_context)
                {
                    var protectedList = await _context.Protacteds.Where(item => item.ServiceId == 2) .ToListAsync();
                    return protectedList;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new List<ProtactedDTO>();
            }
        }
        public async Task<List<ProtactedDTO>> GetTopFiveMedicines()
        {
            try
            {
                using (_context)
                {
                    var protectedList = await _context.Protacteds
                        .Where(item => item.ServiceId == 2)
                        .Take(5)
                        .ToListAsync();
                    return protectedList;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new List<ProtactedDTO>();
            }
        }
        public async Task<List<ProtactedDTO>> GetAllGuidance()
        {
            try
            {
                using (_context)
                {
                    var protectedList = await _context.Protacteds.Where(item => item.ServiceId == 3) .ToListAsync();
                    return protectedList;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new List<ProtactedDTO>();
            }
        }

        public async Task<ProtactedDTO> GetProtectedById(int id)
        {
            try
            {
                if (id == 0 || id < 0)
                {
                    return new ProtactedDTO();
                }
                using (_context)
                {
                    var protacted = await _context.Protacteds.FindAsync(id);
                    if (protacted != null)
                    {
                        return protacted;
                    }
                    return new ProtactedDTO();
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new ProtactedDTO();
            }
        }

        public async Task<bool> UpdatePriceProtected(UpdatePriceProtacted updatePriceProtacted)
        {
            try
            {
                if (updatePriceProtacted.Price <= 0 || updatePriceProtacted.Id <= 0)
                {
                    return false;
                }
                using (_context)
                {
                    var protacted = await _context.Protacteds.Where(p => p.ID == updatePriceProtacted.Id).FirstOrDefaultAsync();
                    if (protacted != null)
                    {
                        protacted.Price = updatePriceProtacted.Price;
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

        public async Task<bool> UpdateProtected(ProtactedDTO protacted)
        {
            try
            {
                if (protacted == null)
                {
                    return false;
                }
                using (_context)
                {
                    var newProtacted = await _context.Protacteds.FindAsync(protacted.ID);
                    if (newProtacted == null)
                    {
                        return false;
                    }

                    newProtacted.Name = protacted.Name;
                    newProtacted.Price = protacted.Price;
                    newProtacted.Descriptionn = protacted.Descriptionn;
                    newProtacted.ServiceId = protacted.ServiceId;
                    newProtacted.Image = protacted.Image;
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

      
    }
   
}
