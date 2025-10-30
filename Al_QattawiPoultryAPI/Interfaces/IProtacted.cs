using Al_QattawiPoultryAPI.Models;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Interfaces
{
    public interface IProtacted
    {
        Task<List<ProtactedDTO>> GetAllProtected();
        Task<List<ProtactedDTO>> GetAllChicks();
        Task<List<ProtactedDTO>> GetTopSixChicks();
        Task<List<ProtactedDTO>> GetAllMedicines();
        Task<List<ProtactedDTO>> GetTopFiveMedicines();
        Task<List<ProtactedDTO>> GetAllGuidance();
        Task<ProtactedDTO> GetProtectedById(int id);
        Task<bool> AddProtected(ProtactedDTO protacted);
        Task<bool> UpdateProtected(ProtactedDTO protacted);
        Task<bool> UpdatePriceProtected(UpdatePriceProtacted updatePriceProtacted);
        Task<bool> DeleteProtected(int id);
    }
}
