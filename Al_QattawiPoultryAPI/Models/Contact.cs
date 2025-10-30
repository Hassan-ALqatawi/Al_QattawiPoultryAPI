using Al_QattawiPoultryAPI.Data;
using Al_QattawiPoultryAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Models
{
    public class Contact : IContact
    {

        private readonly AppDbContext _context;
        public Contact(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddContact(ContactDTO contact)
        {
            try
            {
                if (contact == null)
                {
                    return false;
                }
                using (_context)
                {
                    await _context.Contacts.AddAsync(contact);
                    if (await _context.SaveChangesAsync() > 0)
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

        public async Task<bool> DeleteContact(int id)
        {
            try
            {
                if (id == 0 || id < 0)
                {
                    return false;
                }
                using (_context)
                {
                    var contact = await _context.Contacts.FindAsync(id);
                    if (contact != null)
                    {
                        _context.Contacts.Remove(contact);
                        if (await _context.SaveChangesAsync() > 0)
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

        public async Task<List<ContactDTO>> GetAllContacts()
        {
            try
            {
                using (_context)
                {
                    var contacts = await _context.Contacts.ToListAsync();
                    return contacts;
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new List<ContactDTO>();
            }
        }

        public async Task<ContactDTO> GetContact()
        {
            try
            {

                using (_context)
                {
                    var contact = await _context.Contacts.FirstOrDefaultAsync();
                    if (contact != null)
                    {
                        return contact;
                    }
                    return new ContactDTO();
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new ContactDTO();
            }
        }
        public async Task<ContactDTO> GetContactById(int id)
        {
            try
            {
                if (id == 0 || id < 0)
                {
                    return new ContactDTO();
                }
                using (_context)
                {
                    var contact = await _context.Contacts.FindAsync(id);
                    if (contact != null)
                    {
                        return contact;
                    }
                    return new ContactDTO();
                }
            }
            catch (Exception)
            {
                // Handle exception
                return new ContactDTO();
            }
        }

        public async Task<bool> UpdateContact(ContactDTO contact)
        {
            try
            {
                if (contact == null)
                {
                    return false;
                }
                using (_context)
                {
                    var existingContact = await _context.Contacts.FindAsync(contact.ID);
                    if (existingContact != null)
                    {
                        existingContact.Address = contact.Address;
                        existingContact.PhoneNamber = contact.PhoneNamber;
                        existingContact.Facebook = contact.Facebook;
                        existingContact.WhatsApp = contact.WhatsApp;
                        if (await _context.SaveChangesAsync() > 0)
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
