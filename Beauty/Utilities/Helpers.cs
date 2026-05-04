namespace Beauty.Utilities
{
    /// <summary>
    /// Helps format currency values for display
    /// </summary>
    public static class CurrencyHelper
    {
        public static string FormatPrice(decimal price)
        {
            return price.ToString("C2", new System.Globalization.CultureInfo("ru-RU"));
        }

        public static string FormatCurrency(decimal amount)
        {
            return $"{amount:N2} ₽";
        }
    }

    /// <summary>
    /// Helps format date and time values
    /// </summary>
    public static class DateTimeHelper
    {
        public static string GetDayName(DayOfWeek day)
        {
            return day switch
            {
                DayOfWeek.Monday => "Понедельник",
                DayOfWeek.Tuesday => "Вторник",
                DayOfWeek.Wednesday => "Среда",
                DayOfWeek.Thursday => "Четверг",
                DayOfWeek.Friday => "Пятница",
                DayOfWeek.Saturday => "Суббота",
                DayOfWeek.Sunday => "Воскресенье",
                _ => "Неизвестно"
            };
        }

        public static string FormatTime(TimeSpan time)
        {
            return time.ToString(@"hh\:mm");
        }

        public static string FormatDateTime(DateTime dateTime)
        {
            return dateTime.ToString("dd.MM.yyyy HH:mm");
        }

        public static string FormatDate(DateTime date)
        {
            return date.ToString("dd.MM.yyyy");
        }

        public static bool IsWorkingDay(DayOfWeek day)
        {
            return day != DayOfWeek.Sunday;
        }
    }

    /// <summary>
    /// Helps with appointment scheduling logic
    /// </summary>
    public static class AppointmentHelper
    {
        public static List<TimeSpan> GenerateAvailableTimeSlots(
            TimeSpan startTime, 
            TimeSpan endTime, 
            int slotDurationMinutes)
        {
            var slots = new List<TimeSpan>();
            var current = startTime;

            while (current.Add(TimeSpan.FromMinutes(slotDurationMinutes)) <= endTime)
            {
                slots.Add(current);
                current = current.Add(TimeSpan.FromMinutes(slotDurationMinutes));
            }

            return slots;
        }

        public static int GetDurationInMinutes(TimeSpan startTime, TimeSpan endTime)
        {
            return (int)(endTime - startTime).TotalMinutes;
        }
    }

    /// <summary>
    /// Helps with financial calculations
    /// </summary>
    public static class FinancialHelper
    {
        public static decimal CalculateCommission(decimal revenue, decimal commissionPercent)
        {
            return revenue * (commissionPercent / 100);
        }

        public static decimal CalculateBonus(int completedAppointments, decimal bonusThreshold = 50, decimal bonusAmount = 5000)
        {
            return completedAppointments >= bonusThreshold ? bonusAmount : 0;
        }

        public static decimal CalculateProfitMargin(decimal revenue, decimal cost)
        {
            if (revenue == 0) return 0;
            return ((revenue - cost) / revenue) * 100;
        }
    }

    /// <summary>
    /// Helps with inventory management calculations
    /// </summary>
    public static class InventoryHelper
    {
        public static bool IsLowStock(int currentQuantity, int minimumQuantity)
        {
            return currentQuantity <= minimumQuantity;
        }

        public static decimal CalculateInventoryValue(int quantity, decimal pricePerUnit)
        {
            return quantity * pricePerUnit;
        }

        public static int GetDaysSinceRestock(DateTime lastRestockDate)
        {
            return (int)(DateTime.Now - lastRestockDate).TotalDays;
        }
    }

    /// <summary>
    /// Validation helpers
    /// </summary>
    public static class ValidationHelper
    {
        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            // Simple validation for Russian phone numbers
            return phoneNumber.Length >= 10 && phoneNumber.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == ' ');
        }

        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidPrice(decimal price)
        {
            return price > 0 && price < 1000000;
        }

        public static bool IsValidAppointmentTime(DateTime appointmentTime)
        {
            return appointmentTime > DateTime.Now;
        }
    }
}
