using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PcmBackend.Infrastructure.Data;
using PcmBackend.Services;
using System.Security.Claims;
using PcmBackend.Core.Enums;

namespace PcmBackend.API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class WalletController : ControllerBase
{
    private readonly IWalletService _walletService;
    private readonly ApplicationDbContext _context;

    public WalletController(IWalletService walletService, ApplicationDbContext context)
    {
        _walletService = walletService;
        _context = context;
    }

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        if (member == null)
            return NotFound();

        var balance = await _walletService.GetBalanceAsync(member.Id);
        return Ok(new { balance, tier = member.Tier.ToString() });
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> CreateDepositRequest([FromBody] DepositRequestDto model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        if (member == null)
            return NotFound();

        var transaction = await _walletService.CreateDepositRequestAsync(
            member.Id,
            model.Amount,
            model.Method,
            model.ProofImageUrl
        );

        return Ok(new { message = "Yêu cầu nạp tiền đã được tạo", transactionId = transaction.Id });
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions([FromQuery] int page = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        if (member == null)
            return NotFound();

        var transactions = await _walletService.GetTransactionHistoryAsync(member.Id, page, 20);
        return Ok(transactions.Select(t => new
        {
            t.Id,
            t.Amount,
            type = t.Type.ToString(),
            status = t.Status.ToString(),
            t.Description,
            t.CreatedDate,
            t.ProofImageUrl
        }));
    }

    [Authorize(Roles = "Admin,Treasurer")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingDeposits()
    {
        var pending = await _context.WalletTransactions
            .Include(t => t.Member)
            .Where(t => t.Type == Core.Enums.TransactionType.Deposit && t.Status == Core.Enums.TransactionStatus.Pending)
            .OrderByDescending(t => t.CreatedDate)
            .Select(t => new
            {
                t.Id,
                t.MemberId,
                memberName = t.Member.FullName,
                t.Amount,
                t.Description,
                t.ProofImageUrl,
                t.CreatedDate
            })
            .ToListAsync();

        return Ok(pending);
    }

    [Authorize(Roles = "Admin,Treasurer")]
    [HttpPut("approve/{id}")]
    public async Task<IActionResult> ApproveDeposit(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _walletService.ApproveDepositAsync(id, userId!);
        
        if (!result)
            return BadRequest(new { message = "Không thể duyệt giao dịch này" });

        return Ok(new { message = "Đã duyệt nạp tiền thành công" });
    }

    [Authorize(Roles = "Admin,Treasurer")]
    [HttpPut("reject/{id}")]
    public async Task<IActionResult> RejectDeposit(int id, [FromBody] RejectDto model)
    {
        var result = await _walletService.RejectDepositAsync(id, model.Reason);
        
        if (!result)
            return BadRequest(new { message = "Không thể từ chối giao dịch này" });

        return Ok(new { message = "Đã từ chối yêu cầu nạp tiền" });
    }
}

public record DepositRequestDto(decimal Amount, PaymentMethod Method, string? ProofImageUrl);
public record RejectDto(string Reason);
