namespace OnlineBankingAPI.Models
{
    public class PaymentAccountViewModel
    {
        public string Username { get; set; }
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string PaymentType { get; set; }
    }
}
