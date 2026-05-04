using Microsoft.EntityFrameworkCore;
using Beauty.Data;
using Beauty.Models;

namespace Beauty.Services
{
    public class ClientService
    {
        private readonly BeautyContext _context;

        public ClientService(BeautyContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetAllClientsAsync()
        {
            return await _context.Clients
                .Include(c => c.Appointments)
                .Include(c => c.Preferences)
                .OrderBy(c => c.LastName)
                .ToListAsync();
        }

        public async Task<Client?> GetClientByIdAsync(int clientId)
        {
            return await _context.Clients
                .Include(c => c.Appointments)
                .Include(c => c.Preferences)
                .FirstOrDefaultAsync(c => c.Id == clientId);
        }

        public async Task<Client?> GetClientByPhoneAsync(string phoneNumber)
        {
            return await _context.Clients
                .FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);
        }

        public async Task<Client> CreateClientAsync(string firstName, string lastName, string phoneNumber, string email)
        {
            var existingClient = await GetClientByPhoneAsync(phoneNumber);
            if (existingClient != null)
                throw new InvalidOperationException("Client with this phone number already exists");

            var client = new Client
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                Email = email,
                RegistrationDate = DateTime.Now,
                LoyaltyPoints = 0
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return client;
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            _context.Clients.Update(client);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteClientAsync(int clientId)
        {
            var client = await _context.Clients.FindAsync(clientId);
            if (client == null)
                return false;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task AddPreferenceAsync(int clientId, string key, string value)
        {
            var preference = new ClientPreference
            {
                ClientId = clientId,
                PreferenceKey = key,
                PreferenceValue = value
            };

            _context.ClientPreferences.Add(preference);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Appointment>> GetClientVisitHistoryAsync(int clientId)
        {
            return await _context.Appointments
                .Where(a => a.ClientId == clientId && a.Status == AppointmentStatus.Completed)
                .Include(a => a.Master)
                .Include(a => a.Service)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync();
        }
    }
}
