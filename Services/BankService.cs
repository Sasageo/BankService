using BankTop.Data;
using BankTop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BankTop.Services
{
    public class BankService
    {
        //private readonly Bank bank = new Bank();
        private readonly AppDbContext db;
        public BankService(AppDbContext db)
        {
            this.db = db;
        }

        public BankAccount CreateAccount(string owner, decimal balance)
        {
            BankAccount account = new(owner,balance);

            db.Accounts.Add(account);
            db.SaveChanges();

            return account;
        }
        public IReadOnlyCollection<BankAccount> GetAccounts()
        {
            return db.Accounts.ToList();
        }
        public BankAccount? FindAccount(int id)
        {
            return db.Accounts.Find(id);
        }

        public BankAccount? DepositAccount(int id, decimal amount)
        {
            BankAccount? account = db.Accounts.Find(id);

            if (account == null)
            {
                return null;
            }

            account.Deposit(amount);
            db.SaveChanges();

            return account;
        }
        public BankAccount? WithdrawAccount(int id, decimal amount)
        {
            BankAccount? account = db.Accounts.Find(id);

            if (account == null)
            {
                return null;
            }

            account.Withdraw(amount);
            db.SaveChanges();

            return account;
        }
        public List<BankAccount>? TransferAccount(int from, int to, decimal amount)
        {
            BankAccount? sender = db.Accounts.Find(from);
            BankAccount? receiver = db.Accounts.Find(to);

            if (sender == null || receiver == null)
            {
                return null;
            }

            sender.Withdraw(amount);
            receiver.Deposit(amount);

            db.SaveChanges();

            return new List<BankAccount> { sender, receiver };
        }
    }
}
