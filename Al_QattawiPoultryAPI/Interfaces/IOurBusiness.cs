using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Interfaces
{
    public interface IOurBusiness
    {
        Task<bool> AddNewOurBusiness(OurBusinessDTO ourBusiness);
        Task<bool> UpdateOurBusiness(OurBusinessDTO ourBusiness);
        Task<bool> DeleteOurBusiness(int id);
        Task<OurBusinessDTO> GetOurBusinessById(int id);
        Task<List<OurBusinessDTO>> GetAllOurBusiness();
    }
}
