namespace Beauty.Models
{
    public class Master
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public decimal HourlyRate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime HireDate { get; set; } = DateTime.Now;

        public string FullName => $"{FirstName} {LastName}".Trim();

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<MasterSchedule> Schedules { get; set; } = new List<MasterSchedule>();
    }
}
