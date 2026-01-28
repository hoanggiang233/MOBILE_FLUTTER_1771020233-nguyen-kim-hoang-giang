using Microsoft.EntityFrameworkCore;
using PcmBackend.Core.Entities;
using PcmBackend.Core.Enums;
using PcmBackend.Infrastructure.Data;

namespace PcmBackend.Services;

public interface IBookingService
{
    Task<Booking> CreateBookingAsync(int courtId, int memberId, DateTime startTime, DateTime endTime);
    Task<bool> CancelBookingAsync(int bookingId, int memberId);
    Task<List<Booking>> GetCalendarAsync(DateTime from, DateTime to);
    Task<bool> CheckAvailabilityAsync(int courtId, DateTime startTime, DateTime endTime, int? excludeBookingId = null);
}

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;
    private readonly IWalletService _walletService;

    public BookingService(ApplicationDbContext context, IWalletService walletService)
    {
        _context = context;
        _walletService = walletService;
    }

    public async Task<Booking> CreateBookingAsync(int courtId, int memberId, DateTime startTime, DateTime endTime)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Check availability
            if (!await CheckAvailabilityAsync(courtId, startTime, endTime))
                throw new Exception("Time slot is already booked");

            var court = await _context.Courts.FindAsync(courtId);
            if (court == null || !court.IsActive)
                throw new Exception("Court not available");

            // Calculate price
            var hours = (decimal)(endTime - startTime).TotalHours;
            var totalPrice = court.PricePerHour * hours;

            var booking = new Booking
            {
                CourtId = courtId,
                MemberId = memberId,
                StartTime = startTime,
                EndTime = endTime,
                TotalPrice = totalPrice,
                Status = BookingStatus.PendingPayment,
                CreatedAt = DateTime.Now
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // Charge wallet
            var walletTransaction = await _walletService.ChargeWalletAsync(
                memberId,
                totalPrice,
                TransactionType.Payment,
                $"Đặt sân {court.Name} - {startTime:dd/MM HH:mm}",
                booking.Id.ToString()
            );

            booking.TransactionId = walletTransaction.Id;
            booking.Status = BookingStatus.Confirmed;
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return booking;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> CancelBookingAsync(int bookingId, int memberId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null || booking.MemberId != memberId)
                return false;

            if (booking.Status != BookingStatus.Confirmed)
                return false;

            // Check if can refund (24 hours before)
            var hoursBeforeStart = (booking.StartTime - DateTime.Now).TotalHours;
            var refundAmount = hoursBeforeStart >= 24 ? booking.TotalPrice : booking.TotalPrice * 0.5m;

            // Refund
            await _walletService.RefundWalletAsync(
                memberId,
                refundAmount,
                $"Hoàn tiền hủy đặt sân #{bookingId}",
                bookingId.ToString()
            );

            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<Booking>> GetCalendarAsync(DateTime from, DateTime to)
    {
        return await _context.Bookings
            .Include(b => b.Court)
            .Include(b => b.Member)
            .Where(b => b.StartTime >= from && b.StartTime <= to && b.Status != BookingStatus.Cancelled)
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }

    public async Task<bool> CheckAvailabilityAsync(int courtId, DateTime startTime, DateTime endTime, int? excludeBookingId = null)
    {
        var overlapping = await _context.Bookings
            .Where(b => b.CourtId == courtId &&
                        b.Status != BookingStatus.Cancelled &&
                        b.Id != (excludeBookingId ?? 0) &&
                        (
                            (b.StartTime < endTime && b.EndTime > startTime) // Overlap check
                        ))
            .AnyAsync();

        return !overlapping;
    }
}
