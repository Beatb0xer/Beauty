using Microsoft.EntityFrameworkCore;
using Beauty.Data;
using Beauty.Models;

namespace Beauty.Services
{
    public class PayrollService
    {
        private readonly BeautyContext _context;

        public PayrollService(BeautyContext context)
        {
            _context = context;
        }

        public async Task<MasterPayroll> CalculatePayrollAsync(int masterId, DateTime periodStart, DateTime periodEnd)
        {
            var master = await _context.Masters.FindAsync(masterId);
            if (master == null)
                throw new InvalidOperationException("Master not found");

            var completedAppointments = await _context.Appointments
                .Where(a => a.MasterId == masterId
                    && a.Status == AppointmentStatus.Completed
                    && a.AppointmentDateTime >= periodStart
                    && a.AppointmentDateTime <= periodEnd)
                .ToListAsync();

            var baseAmount = completedAppointments.Sum(a => a.TotalPrice) * 0.5m; // 50% commission
            var bonus = 0m;
            var deductions = 0m;

            // Bonus if completed more than 50 appointments
            if (completedAppointments.Count > 50)
                bonus = 5000m;

            var netAmount = baseAmount + bonus - deductions;

            var payroll = new MasterPayroll
            {
                MasterId = masterId,
                PaymentPeriodStart = periodStart,
                PaymentPeriodEnd = periodEnd,
                BaseAmount = baseAmount,
                Bonus = bonus,
                Deductions = deductions,
                NetAmount = netAmount,
                IsPaid = false
            };

            _context.MasterPayrolls.Add(payroll);
            await _context.SaveChangesAsync();

            return payroll;
        }

        public async Task<List<MasterPayroll>> GetMasterPayrollHistoryAsync(int masterId)
        {
            return await _context.MasterPayrolls
                .Where(p => p.MasterId == masterId)
                .OrderByDescending(p => p.PaymentPeriodEnd)
                .ToListAsync();
        }

        public async Task<bool> MarkPayrollAsPaidAsync(int payrollId)
        {
            var payroll = await _context.MasterPayrolls.FindAsync(payrollId);
            if (payroll == null)
                return false;

            payroll.IsPaid = true;
            payroll.PaidDate = DateTime.Now;
            _context.MasterPayrolls.Update(payroll);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
