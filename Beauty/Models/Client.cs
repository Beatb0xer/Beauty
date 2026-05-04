namespace Beauty.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public int LoyaltyPoints { get; set; }
        public string? Notes { get; set; }

        public string FullName => $"{FirstName} {LastName}".Trim();

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<ClientPreference> Preferences { get; set; } = new List<ClientPreference>();
    }
}
