namespace Beauty.Models
{
    public class ClientPreference
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string PreferenceKey { get; set; } = string.Empty;
        public string PreferenceValue { get; set; } = string.Empty;

        public Client? Client { get; set; }
    }
}
