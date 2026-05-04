using Microsoft.EntityFrameworkCore;
using Beauty.Data;
using Beauty.Models;

namespace Beauty.Services
{
    public class AppointmentService
    {
        private readonly BeautyContext _context;

        public AppointmentService(BeautyContext context)
        {
            _context = context;
        }

        public async Task CompletePastAppointmentsAsync()
        {
            var now = DateTime.Now;
            var potentiallyPastAppointments = await _context.Appointments
                .Where(a => a.Status == AppointmentStatus.Scheduled && a.AppointmentDateTime <= now)
                .ToListAsync();

            bool hasChanges = false;
            foreach (var appointment in potentiallyPastAppointments)
            {
                if (appointment.AppointmentDateTime.AddMinutes(appointment.DurationMinutes) <= now)
                {
                    appointment.Status = AppointmentStatus.Completed;
                    var client = await _context.Clients.FindAsync(appointment.ClientId);
                    if (client != null)
                    {
                        client.LoyaltyPoints += (int)(appointment.TotalPrice / 100);
                        _context.Clients.Update(client);
                    }
                    hasChanges = true;
                }
            }

            if (hasChanges)
            {
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Appointment>> GetAppointmentsAsync(DateTime startDate, DateTime endDate)
        {
            await CompletePastAppointmentsAsync();

            return await _context.Appointments
                .Where(a => a.AppointmentDateTime >= startDate && a.AppointmentDateTime <= endDate)
                .Include(a => a.Client)
                .Include(a => a.Master)
                .Include(a => a.Service)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetMasterAppointmentsAsync(int masterId, DateTime date)
        {
            await CompletePastAppointmentsAsync();

            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1).AddTicks(-1);

            return await _context.Appointments
                .Where(a => a.MasterId == masterId 
                    && a.AppointmentDateTime >= startOfDay 
                    && a.AppointmentDateTime <= endOfDay
                    && a.Status == AppointmentStatus.Scheduled)
                .Include(a => a.Client)
                .Include(a => a.Service)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();
        }

        public async Task<bool> CheckAvailabilityAsync(int masterId, DateTime appointmentTime, int durationMinutes)
        {
            var endTime = appointmentTime.AddMinutes(durationMinutes);

            var conflictingAppointments = await _context.Appointments
                .Where(a => a.MasterId == masterId 
                    && a.Status == AppointmentStatus.Scheduled
                    && ((a.AppointmentDateTime < endTime && a.AppointmentDateTime.AddMinutes(a.DurationMinutes) > appointmentTime)))
                .AnyAsync();

            return !conflictingAppointments;
        }

        public async Task<Appointment> CreateAppointmentAsync(int clientId, int masterId, int serviceId, DateTime appointmentDateTime)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null)
                throw new InvalidOperationException("Service not found");

            var isAvailable = await CheckAvailabilityAsync(masterId, appointmentDateTime, service.DurationMinutes);
            if (!isAvailable)
                throw new InvalidOperationException("Master is not available at this time");

            var appointment = new Appointment
            {
                ClientId = clientId,
                MasterId = masterId,
                ServiceId = serviceId,
                AppointmentDateTime = appointmentDateTime,
                DurationMinutes = service.DurationMinutes,
                TotalPrice = service.Price,
                Status = AppointmentStatus.Scheduled
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return appointment;
        }

        public async Task<bool> CancelAppointmentAsync(int appointmentId)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment == null)
                return false;

            appointment.Status = AppointmentStatus.Cancelled;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CompleteAppointmentAsync(int appointmentId)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment == null)
                return false;

            appointment.Status = AppointmentStatus.Completed;
            
            // Add loyalty points
            var client = await _context.Clients.FindAsync(appointment.ClientId);
            if (client != null)
            {
                client.LoyaltyPoints += (int)(appointment.TotalPrice / 100);
                _context.Clients.Update(client);
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
