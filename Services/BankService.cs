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

        public async Task<BankAccount> CreateAccount(string owner, decimal balance)
        {
            BankAccount account = new(owner,balance);

            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            return account;
        }
        public async Task<IReadOnlyCollection<BankAccount>> GetAccounts()
        {
            return await db.Accounts.ToListAsync();
        }
        public async Task<BankAccount?> FindAccount(int id)
        {
            return await db.Accounts.FindAsync(id);
        }

        public async Task<BankAccount?> DepositAccount(int id, decimal amount)
        {
            BankAccount? account = await db.Accounts.FindAsync(id);

            if (account == null)
            {
                return null;
            }

            account.Deposit(amount);
            await db.SaveChangesAsync();

            return account;
        }
        public async Task<BankAccount?> WithdrawAccount(int id, decimal amount)
        {
            BankAccount? account = await db.Accounts.FindAsync(id);

            if (account == null)
            {
                return null;
            }

            account.Withdraw(amount);
            await db.SaveChangesAsync();

            return account;
        }
        public async Task<List<BankAccount>?> TransferAccount(int from, int to, decimal amount)
        {
            BankAccount? sender = await db.Accounts.FindAsync(from);
            BankAccount? receiver = await db.Accounts.FindAsync(to);

            if (sender == null || receiver == null)
            {
                return null;
            }

            sender.Withdraw(amount);
            receiver.Deposit(amount);

            await db.SaveChangesAsync();

            return new List<BankAccount> { sender, receiver };
        }
    }
}
