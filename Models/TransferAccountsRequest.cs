namespace BankTop.Models
{
    public class TransferAccountsRequest
    {
        public int IdFrom {  get; set; }
        public int IdTo { get; set; } 
        public decimal Amount { get; set; }
    }
}
