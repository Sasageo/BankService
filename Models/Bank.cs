namespace BankTop.Models
{
    public class Bank
    {
        private readonly List<BankAccount> accounts = new();

        public void AddAccount(BankAccount account)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));
            accounts.Add(account);
        }
        public IReadOnlyCollection<BankAccount> GetAllAccounts()
        {
            return accounts;
        }

        public BankAccount? FindAccount(int ownerId)
        {
            //foreach (BankAccount account in accounts)
            //{
            //    if(account.Owner == owner)
            //        return account;
            //}

            //return null;
            return accounts.FirstOrDefault(account => account.AccountId == ownerId); //Лямбда и LINQ, FirstOrDefault - Возвращает либо значение либо значение по умолчанию
        }

        public void Transfer(int from, int to, decimal amount)
        {
            if(amount <= 0)
                throw new ArgumentException("Сумма перевода должна быть больше нуля.");

            BankAccount? sender = FindAccount(from);
            BankAccount? receiver = FindAccount(to);

            if (sender == null || receiver == null)
            {
                throw new InvalidOperationException("Один из счетов не найден.");
            }
            sender.Withdraw(amount);
            receiver.Deposit(amount);
        }
    }
}
