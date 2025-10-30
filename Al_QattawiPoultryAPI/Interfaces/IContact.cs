using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Interfaces
{
    public interface IContact
    {
        Task<List<ContactDTO>> GetAllContacts();
        Task<ContactDTO> GetContact();
        Task<ContactDTO> GetContactById(int id);
        Task<bool> AddContact(ContactDTO contact);
        Task<bool> UpdateContact(ContactDTO contact);
        Task<bool> DeleteContact(int id);
    }
}
