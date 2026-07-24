namespace BankTop.Models
{
    public class CreateAccountRequest
    {
        public string Owner { get; set; }
        public decimal Balance { get; set; }
    }
}
