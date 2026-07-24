using BankTop.Models;
using BankTop.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankTop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly BankService bankService;
        public AccountsController(BankService bankService)
        {
            this.bankService = bankService;
        }

        [HttpGet]
        public IReadOnlyCollection<BankAccount> GetAccounts()
        {
            return bankService.GetAccounts();
        }

        [HttpPost]
        public BankAccount CreateAccount(CreateAccountRequest request)
        {
            return bankService.CreateAccount(request.Owner, request.Balance);
        }

        [HttpGet ("{id}")]
        public ActionResult<BankAccount> FindAccount(int id)
        {
            BankAccount? acc = bankService.FindAccount(id);

            if(acc == null)
            {
                return NotFound();
            }

            return Ok(acc);
        }

        [HttpPost ("{id}/deposit")]
        public ActionResult<BankAccount> DepositAccount(int id, decimal amount)
        {
            BankAccount? acc = bankService.DepositAccount(id, amount);

            if( acc == null)
            {
                return NotFound();
            }

            return Ok(acc);
        }

        [HttpPost ("{id}/withdraw")]
        public ActionResult<BankAccount> WithdrawAccount(int id, WithdrawRequest request)
        {
            BankAccount? acc = bankService.WithdrawAccount(id, request.Amount);

            if (acc == null) 
            { 
                return NotFound(); 
            }
            return Ok(acc);
        }

        [HttpPost ("transfer")]
        public ActionResult<List<BankAccount>> TransferAccount(TransferAccountsRequest request)
        {
            List<BankAccount>? accounts = bankService.TransferAccount(request.IdFrom, request.IdTo, request.Amount);


            if (accounts == null)
            {
                return NotFound();
            }

            return Ok(accounts);
        } 
    }
}
