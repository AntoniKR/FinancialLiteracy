using FinancialLiteracy.DTOs.Banks;
using FinancialLiteracy.Services.Banks;
using FinancialLiteracy.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinancialLiteracy.Services.CurrentUser;

namespace FinancialLiteracy.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/banks")]
    public class BankController : ControllerBase
    {
        private readonly IBankService _bankService;
        private readonly ICurrentUserService _currentUserService;

        public BankController(IBankService bankService, ICurrentUserService currentUserService)
        {
            _bankService = bankService;
            _currentUserService = currentUserService;
        }
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<BankResponse>>> GetAll()
        {
            var userId = _currentUserService.UserId; 

            IReadOnlyList<BankResponse> banksList = await _bankService
                .GetBanksAsync(userId);
            return Ok(banksList);
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BankResponse>> GetById(Guid id)
        {
            var userId = _currentUserService.UserId;

            var result = await _bankService
                    .GetBankByIdAsync(userId, id);
            return result is null ? NotFound() : Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<BankResponse>> Create(BankRequest request)
        {
            var userId = _currentUserService.UserId;

            CreateBankResult result = await _bankService
                    .CreateBankAsync(userId, request);

            return result.Status switch
            {
                CreateBankStatus.AlreadyExists => Conflict(),
                CreateBankStatus.Restored => Ok(result.Bank),
                CreateBankStatus.Created => CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Bank!.Id },
                    result.Bank),

                _ => throw new InvalidOperationException()
            };
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Archive(Guid id)
        {
            var userId = _currentUserService.UserId;

            var result = await _bankService
                    .ArchiveBankAsync(userId, id);
            return result ? NoContent() : NotFound();
        }
    }
}
