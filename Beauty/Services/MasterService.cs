using Microsoft.EntityFrameworkCore;
using Beauty.Data;
using Beauty.Models;

namespace Beauty.Services
{
    public class MasterService
    {
        private readonly BeautyContext _context;

        public MasterService(BeautyContext context)
        {
            _context = context;
        }

        public async Task<List<Master>> GetAllMastersAsync()
        {
            return await _context.Masters
                .Include(m => m.Schedules)
                .OrderBy(m => m.LastName)
                .ToListAsync();
        }

        public async Task<Master?> GetMasterByIdAsync(int masterId)
        {
            return await _context.Masters
                .Include(m => m.Schedules)
                .Include(m => m.Appointments)
                .FirstOrDefaultAsync(m => m.Id == masterId);
        }

        public async Task<Master> CreateMasterAsync(string firstName, string lastName, 
            string phoneNumber, string email, string specialization, decimal hourlyRate)
        {
            var master = new Master
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                Email = email,
                Specialization = specialization,
                HourlyRate = hourlyRate,
                IsActive = true,
                HireDate = DateTime.Now
            };

            _context.Masters.Add(master);
            await _context.SaveChangesAsync();

            return master;
        }

        public async Task<bool> UpdateMasterAsync(Master master)
        {
            _context.Masters.Update(master);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task SetMasterScheduleAsync(int masterId, List<(DayOfWeek day, TimeSpan start, TimeSpan end)> schedule)
        {
            var existingSchedules = _context.MasterSchedules.Where(s => s.MasterId == masterId);
            _context.MasterSchedules.RemoveRange(existingSchedules);

            foreach (var (day, start, end) in schedule)
            {
                var masterSchedule = new MasterSchedule
                {
                    MasterId = masterId,
                    DayOfWeek = day,
                    StartTime = start,
                    EndTime = end,
                    IsWorking = true
                };

                _context.MasterSchedules.Add(masterSchedule);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<MasterSchedule>> GetMasterScheduleAsync(int masterId)
        {
            return await _context.MasterSchedules
                .Where(s => s.MasterId == masterId)
                .OrderBy(s => s.DayOfWeek)
                .ToListAsync();
        }

        public async Task<decimal> CalculateMasterPerformanceAsync(int masterId, DateTime startDate, DateTime endDate)
        {
            var completedAppointments = await _context.Appointments
                .Where(a => a.MasterId == masterId 
                    && a.Status == AppointmentStatus.Completed
                    && a.AppointmentDateTime >= startDate 
                    && a.AppointmentDateTime <= endDate)
                .ToListAsync();

            if (completedAppointments.Count == 0)
                return 0;

            var totalRevenue = completedAppointments.Sum(a => a.TotalPrice);
            return totalRevenue;
        }
    }
}
