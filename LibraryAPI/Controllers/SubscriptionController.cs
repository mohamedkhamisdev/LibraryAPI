using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using LibraryAPI.Data;
using LibraryAPI.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubscriptionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SubscriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe(SubscribeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return Unauthorized();

            decimal price;
            DateTime endDate;

            if (dto.Type == SubscriptionType.Monthly)
            {
                price = 10;
                endDate = DateTime.UtcNow.AddMonths(1);
            }
            else
            {
                price = 100;
                endDate = DateTime.UtcNow.AddYears(1);
            }

            var subscription = new Subscription
            {
                UserId = userId,
                Type = dto.Type,
                StartDate = DateTime.UtcNow,
                EndDate = endDate,
                Price = price
            };

            _context.Subscriptions.Add(subscription);

            user.IsVip = true;

            if (user.SubscriptionExpiry == null || user.SubscriptionExpiry < endDate)
            {
                user.SubscriptionExpiry = endDate;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "You have successfully subscribed",
                subscriptionType = dto.Type.ToString(),
                validUntil = endDate
            });
        }

        [HttpGet("my-status")]
        public async Task<IActionResult> GetMyStatus()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return Unauthorized();

            return Ok(new
            {
                isVip = user.IsVip,
                expiry = user.SubscriptionExpiry,
                remainingDays = user.SubscriptionExpiry.HasValue
                    ? (user.SubscriptionExpiry.Value - DateTime.UtcNow).TotalDays
                    : 0
            });
        }
    }
}