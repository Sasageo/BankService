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
        private BankAccountResponse ToResponse(BankAccount acc)
        {
            return new BankAccountResponse
            {
                Id = acc.Id,
                Owner = acc.Owner,
                Balance = acc.Balance
            };
        }

        private readonly BankService bankService;
        public AccountsController(BankService bankService)
        {
            this.bankService = bankService;
        }

        [HttpGet]
        public async Task<IReadOnlyCollection<BankAccount>> GetAccounts()
        {
            return await bankService.GetAccounts();
        }

        [HttpPost]
        public async Task<ActionResult<BankAccountResponse>> CreateAccount(CreateAccountRequest request)
        {
            BankAccount acc = await bankService.CreateAccount(request.Owner, request.Balance);

            return CreatedAtAction(
                nameof(FindAccount), 
                new {id = acc.Id}, 
                ToResponse(acc));
        }

        [HttpGet ("{id}")]
        public async Task<ActionResult<BankAccount>> FindAccount(int id)
        {
            BankAccount? acc = await bankService.FindAccount(id);

            if(acc == null)
            {
                return NotFound();
            }

            return Ok(ToResponse(acc));
        }

        [HttpPost ("{id}/deposit")]
        public async Task<ActionResult<BankAccount>> DepositAccount(int id, DepositRequest request)
        {
            BankAccount? acc = await bankService.DepositAccount(id, request.Amount);

            if( acc == null)
            {
                return NotFound();
            }

            return Ok(acc);
        }

        [HttpPost ("{id}/withdraw")]
        public async Task<ActionResult<BankAccount>> WithdrawAccount(int id, WithdrawRequest request)
        {
            BankAccount? acc = await bankService.WithdrawAccount(id, request.Amount);

            if (acc == null) 
            { 
                return NotFound(); 
            }
            return Ok(acc);
        }

        [HttpPost ("transfer")]
        public async Task<ActionResult<List<BankAccount>>> TransferAccount(TransferAccountsRequest request)
        {
            List<BankAccount>? accounts = await bankService.TransferAccount(request.IdFrom, request.IdTo, request.Amount);


            if (accounts == null)
            {
                return NotFound();
            }

            return Ok(accounts);
        } 
    }
}
