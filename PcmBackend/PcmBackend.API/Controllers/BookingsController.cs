using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PcmBackend.Infrastructure.Data;
using PcmBackend.Services;
using System.Security.Claims;

namespace PcmBackend.API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly ApplicationDbContext _context;

    public BookingsController(IBookingService bookingService, ApplicationDbContext context)
    {
        _bookingService = bookingService;
        _context = context;
    }

    [HttpGet("calendar")]
    public async Task<IActionResult> GetCalendar([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var bookings = await _bookingService.GetCalendarAsync(from, to);
        return Ok(bookings.Select(b => new
        {
            b.Id,
            b.CourtId,
            courtName = b.Court.Name,
            b.MemberId,
            memberName = b.Member.FullName,
            b.StartTime,
            b.EndTime,
            b.TotalPrice,
            status = b.Status.ToString()
        }));
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        if (member == null)
            return NotFound();

        var bookings = await _context.Bookings
            .Include(b => b.Court)
            .Where(b => b.MemberId == member.Id)
            .OrderByDescending(b => b.CreatedAt)
            .Take(50)
            .ToListAsync();

        return Ok(bookings.Select(b => new
        {
            b.Id,
            courtName = b.Court.Name,
            b.StartTime,
            b.EndTime,
            b.TotalPrice,
            status = b.Status.ToString(),
            b.CreatedAt
        }));
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto model)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
            if (member == null)
                return NotFound();

            var booking = await _bookingService.CreateBookingAsync(
                model.CourtId,
                member.Id,
                model.StartTime,
                model.EndTime
            );

            return Ok(new
            {
                message = "Đặt sân thành công",
                bookingId = booking.Id,
                totalPrice = booking.TotalPrice
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
            if (member == null)
                return NotFound();

            var result = await _bookingService.CancelBookingAsync(id, member.Id);
            if (!result)
                return BadRequest(new { message = "Không thể hủy đặt sân này" });

            return Ok(new { message = "Hủy đặt sân thành công" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public record CreateBookingDto(int CourtId, DateTime StartTime, DateTime EndTime);
