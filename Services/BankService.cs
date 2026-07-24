using BankTop.Models;
using Microsoft.AspNetCore.Mvc;
namespace BankTop.Services
{
    public class BankService
    {
        private readonly Bank bank = new Bank();

        public BankAccount CreateAccount(string owner, decimal balance)
        {
            BankAccount account = new(owner,balance);

            bank.AddAccount(account);

            return account;
        }
        public IReadOnlyCollection<BankAccount> GetAccounts()
        {
            return bank.GetAllAccounts();
        }
        public BankAccount? FindAccount(int id)
        {
            return bank.FindAccount(id);
        }

        public BankAccount? DepositAccount(int id, decimal amount)
        {
            BankAccount? account = bank.FindAccount(id);

            if (account == null)
            {
                return null;
            }

            account.Deposit(amount);

            return account;
        }
        public BankAccount? WithdrawAccount(int id, decimal amount)
        {
            BankAccount? account = bank.FindAccount(id);

            if (account == null)
            {
                return null;
            }

            account.Withdraw(amount);

            return account;
        }
        public List<BankAccount>? TransferAccount(int from, int to, decimal amount)
        {
            BankAccount? sender = bank.FindAccount(from);
            BankAccount? receiver = bank.FindAccount(to);

            if (sender == null || receiver == null)
            {
                return null;
            }

            bank.Transfer(from, to, amount);

            return new List<BankAccount> { sender, receiver };
        }
    }
}
