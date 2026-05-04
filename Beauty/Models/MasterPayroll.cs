namespace Beauty.Models
{
    public class MasterPayroll
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public DateTime PaymentPeriodStart { get; set; }
        public DateTime PaymentPeriodEnd { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetAmount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }

        public Master? Master { get; set; }
    }
}
