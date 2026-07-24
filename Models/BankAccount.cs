namespace BankTop.Models
{
    public class BankAccount
    {
        private static int nextAccountId = 1000;
        public int AccountId { get; }
        public string Owner { get; private set; }
        public decimal Balance { get; private set; }

        public BankAccount(string owner, decimal balance)
        {
            if (string.IsNullOrWhiteSpace(owner))
                throw new ArgumentException("Имя владельца не может быть пустым.");
            if (balance < 0)
                throw new ArgumentException("Начальный баланс не может быть отрицательным.");

            AccountId = ++nextAccountId;
            Owner = owner;
            Balance = balance;

        }
        public override string ToString()
        {
            return $"Id: {AccountId} \nВладелец: {Owner} \nБаланс: {Balance}";
        }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения должна быть больше нуля.");

            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма снятия должна быть больше нуля.");
            }

            if (amount > Balance)
            {
                throw new InvalidOperationException("Нельзя снять больше денег со счета чем есть!");
            }

            Balance -= amount;
        }

        public void ChangeOwner(string newOwner)
        {
            if (string.IsNullOrWhiteSpace(newOwner))
            {
                throw new ArgumentException("Имя владельца не может быть пустым.");
            }

            Owner = newOwner;
        }
    }
}
