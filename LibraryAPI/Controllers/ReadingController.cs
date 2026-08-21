using LibraryAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using LibraryAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReadingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReadingController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{bookId}/access")]
        public async Task<IActionResult> GetBookAccess(int bookId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
                return NotFound();

            if (book.IsFree)
            {
                return Ok(new { pdfUrl = book.PdfUrl, message = "Free Book" });
            }

            var purchased = await _context.Purchases
                .AnyAsync(p => p.UserId == userId && p.BookId == bookId);
            if (purchased)
            {
                return Ok(new { pdfUrl = book.PdfUrl, message = "Already purchased" });
            }

            var user = await _context.Users.FindAsync(userId);
            if (user != null && user.IsVip && user.SubscriptionExpiry >= DateTime.UtcNow)
            {
                return Ok(new { pdfUrl = book.PdfUrl, message = "VIP Member - You Can Read" });
            }

            return StatusCode(403, new { message = "Reading this book is not permitted. Purchase it or subscribe to VIP." });
        }

        [HttpPost("{bookId}/progress")]
        public async Task<IActionResult> UpdateProgress(int bookId, [FromBody] int lastPage)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);

            var activity = await _context.ReadingActivities
                .FirstOrDefaultAsync(r => r.UserId == userId && r.BookId == bookId);

            if (activity == null)
            {
                activity = new ReadingActivity
                {
                    UserId = userId,
                    BookId = bookId,
                    LastPage = lastPage
                };
                _context.ReadingActivities.Add(activity);
            }
            else
            {
                activity.LastPage = lastPage;
                activity.LastRead = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}