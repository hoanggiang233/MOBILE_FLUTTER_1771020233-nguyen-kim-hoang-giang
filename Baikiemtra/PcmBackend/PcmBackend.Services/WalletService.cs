using Microsoft.EntityFrameworkCore;
using PcmBackend.Core.Entities;
using PcmBackend.Core.Enums;
using PcmBackend.Infrastructure.Data;

namespace PcmBackend.Services;

public interface IWalletService
{
    Task<WalletTransaction> CreateDepositRequestAsync(int memberId, decimal amount, PaymentMethod method, string? proofImageUrl);
    Task<bool> ApproveDepositAsync(int transactionId, string approverId);
    Task<bool> RejectDepositAsync(int transactionId, string reason);
    Task<WalletTransaction> ChargeWalletAsync(int memberId, decimal amount, TransactionType type, string description, string? relatedId = null);
    Task<WalletTransaction> RefundWalletAsync(int memberId, decimal amount, string description, string? relatedId = null);
    Task<List<WalletTransaction>> GetTransactionHistoryAsync(int memberId, int page = 1, int pageSize = 20);
    Task<decimal> GetBalanceAsync(int memberId);
}

public class WalletService : IWalletService
{
    private readonly ApplicationDbContext _context;

    public WalletService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<WalletTransaction> CreateDepositRequestAsync(int memberId, decimal amount, PaymentMethod method, string? proofImageUrl)
    {
        var transaction = new WalletTransaction
        {
            MemberId = memberId,
            Amount = amount,
            Type = TransactionType.Deposit,
            Status = TransactionStatus.Pending,
            Method = method,
            ProofImageUrl = proofImageUrl,
            Description = $"Yêu cầu nạp {amount:N0} VND ({method})",
            CreatedDate = DateTime.Now
        };

        _context.WalletTransactions.Add(transaction);
        await _context.SaveChangesAsync();

        return transaction;
    }

    public async Task<bool> ApproveDepositAsync(int transactionId, string approverId)
    {
        var hasTransaction = _context.Database.CurrentTransaction != null;
        Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction = null;

        if (!hasTransaction)
            transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var walletTransaction = await _context.WalletTransactions
                .Include(t => t.Member)
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            if (walletTransaction == null || walletTransaction.Status != TransactionStatus.Pending || walletTransaction.Type != TransactionType.Deposit)
                return false;

            // Update transaction status
            walletTransaction.Status = TransactionStatus.Completed;
            walletTransaction.Description += $" - Được duyệt lúc {DateTime.Now:dd/MM/yyyy HH:mm}";

            // Add balance to member
            walletTransaction.Member.WalletBalance += walletTransaction.Amount;

            await _context.SaveChangesAsync();
            
            if (transaction != null)
                await transaction.CommitAsync();

            return true;
        }
        catch
        {
            if (transaction != null)
                await transaction.RollbackAsync();
            throw;
        }
        finally
        {
            transaction?.Dispose();
        }
    }

    public async Task<bool> RejectDepositAsync(int transactionId, string reason)
    {
        var transaction = await _context.WalletTransactions.FindAsync(transactionId);
        if (transaction == null || transaction.Status != TransactionStatus.Pending)
            return false;

        transaction.Status = TransactionStatus.Rejected;
        transaction.Description += $" - Từ chối: {reason}";

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<WalletTransaction> ChargeWalletAsync(int memberId, decimal amount, TransactionType type, string description, string? relatedId = null)
    {
        var hasTransaction = _context.Database.CurrentTransaction != null;
        Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction = null;

        if (!hasTransaction)
            transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var member = await _context.Members.FindAsync(memberId);
            if (member == null)
                throw new Exception("Member not found");

            if (member.WalletBalance < amount)
                throw new Exception("Insufficient balance");

            // Deduct from wallet
            member.WalletBalance -= amount;
            member.TotalSpent += amount;

            // Update tier based on total spent
            member.Tier = member.TotalSpent switch
            {
                >= 10000000 => MemberTier.Diamond,
                >= 5000000 => MemberTier.Gold,
                >= 2000000 => MemberTier.Silver,
                _ => MemberTier.Standard
            };

            // Create transaction record
            var walletTransaction = new WalletTransaction
            {
                MemberId = memberId,
                Amount = -amount, // Negative for payment
                Type = type,
                Status = TransactionStatus.Completed,
                RelatedId = relatedId,
                Description = description,
                CreatedDate = DateTime.Now
            };

            _context.WalletTransactions.Add(walletTransaction);
            await _context.SaveChangesAsync();
            
            if (transaction != null)
                await transaction.CommitAsync();

            return walletTransaction;
        }
        catch
        {
            if (transaction != null)
                await transaction.RollbackAsync();
            throw;
        }
        finally
        {
            transaction?.Dispose();
        }
    }

    public async Task<WalletTransaction> RefundWalletAsync(int memberId, decimal amount, string description, string? relatedId = null)
    {
        var hasTransaction = _context.Database.CurrentTransaction != null;
        Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction = null;

        if (!hasTransaction)
            transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var member = await _context.Members.FindAsync(memberId);
            if (member == null)
                throw new Exception("Member not found");

            member.WalletBalance += amount;

            var walletTransaction = new WalletTransaction
            {
                MemberId = memberId,
                Amount = amount,
                Type = TransactionType.Refund,
                Status = TransactionStatus.Completed,
                RelatedId = relatedId,
                Description = description,
                CreatedDate = DateTime.Now
            };

            _context.WalletTransactions.Add(walletTransaction);
            await _context.SaveChangesAsync();

            if (transaction != null)
                await transaction.CommitAsync();

            return walletTransaction;
        }
        catch
        {
            if (transaction != null)
                await transaction.RollbackAsync();
            throw;
        }
        finally
        {
            transaction?.Dispose();
        }
    }

    public async Task<List<WalletTransaction>> GetTransactionHistoryAsync(int memberId, int page = 1, int pageSize = 20)
    {
        return await _context.WalletTransactions
            .Where(t => t.MemberId == memberId)
            .OrderByDescending(t => t.CreatedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<decimal> GetBalanceAsync(int memberId)
    {
        var member = await _context.Members.FindAsync(memberId);
        return member?.WalletBalance ?? 0;
    }
}
