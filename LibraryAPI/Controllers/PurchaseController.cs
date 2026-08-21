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
    public class PurchaseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PurchaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("{bookId}")]
        public async Task<IActionResult> BuyBook(int bookId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("User not authenticated.");

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Invalid user identifier.");

            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
                return NotFound("Book not found.");

            var alreadyPurchased = await _context.Purchases
                .AnyAsync(p => p.UserId == userId && p.BookId == bookId);
            if (alreadyPurchased)
                return BadRequest("You have already purchased this book.");

            if (book.IsFree)
            {
                var freePurchase = new Purchase
                {
                    UserId = userId,
                    BookId = bookId,
                    AmountPaid = 0
                };
                _context.Purchases.Add(freePurchase);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Free book added to your library." });
            }

            var purchase = new Purchase
            {
                UserId = userId,
                BookId = bookId,
                AmountPaid = book.Price
            };
            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Purchase completed successfully.",
                purchaseId = purchase.Id
            });
        }

        [HttpGet("my-purchases")]
        public async Task<IActionResult> GetMyPurchases()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("User not authenticated.");

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Invalid user identifier.");

            var purchases = await _context.Purchases
                .Where(p => p.UserId == userId)
                .Include(p => p.Book)
                .Select(p => new
                {
                    p.Id,
                    p.PurchaseDate,
                    p.AmountPaid,
                    BookTitle = p.Book.Title,
                    BookAuthor = p.Book.Author
                })
                .ToListAsync();

            return Ok(purchases);
        }
    }
}