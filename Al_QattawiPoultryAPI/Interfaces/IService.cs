using Al_QattawiPoultryAPI.Models;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Interfaces
{
    public interface IService
    {
        Task<List<ServiceDTO>> GetAllServices();
        Task<ServiceDTO> GetServiceById(int id);
        Task<bool> AddService(ServiceDTO service);
        Task<bool> UpdateService(ServiceDTO service);
        Task<bool> DeleteService(int id);

    }
}
