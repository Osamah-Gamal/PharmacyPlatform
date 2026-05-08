using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Enums;
using PharmacySystem.Infrastructure.Data;
using System.Threading.Tasks;

namespace PharmacySystem.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[IgnoreAntiforgeryToken]
public class InteractiveController : ControllerBase
{
    private readonly PharmacyDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public InteractiveController(PharmacyDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public class FavoriteRequest
    {
        public EntityType EntityType { get; set; }
        public int EntityId { get; set; }
    }

    [HttpPost("favorite")]
    public async Task<IActionResult> ToggleFavorite([FromBody] FavoriteRequest req)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Unauthorized();

        var existing = await _context.UserFavorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.EntityType == req.EntityType && f.EntityId == req.EntityId);

        if (existing != null)
        {
            // Remove favorite
            _context.UserFavorites.Remove(existing);
            await _context.SaveChangesAsync();
            return Ok(new { isFavorite = false });
        }
        else
        {
            // Add favorite
            var fav = new UserFavorite
            {
                UserId = userId,
                EntityType = req.EntityType,
                EntityId = req.EntityId,
                CreatedAt = DateTime.Now
            };
            _context.UserFavorites.Add(fav);
            await _context.SaveChangesAsync();
            return Ok(new { isFavorite = true });
        }
    }

    public class RatingRequest
    {
        public EntityType EntityType { get; set; }
        public int EntityId { get; set; }
        public int Score { get; set; }
        public string? Comment { get; set; }
    }

    [HttpPost("rate")]
    public async Task<IActionResult> SubmitRating([FromBody] RatingRequest req)
    {
        if (req.Score < 1 || req.Score > 5) return BadRequest("Score must be between 1 and 5.");

        var userId = _userManager.GetUserId(User);
        if (userId == null) return Unauthorized();

        var existing = await _context.UserRatings
            .FirstOrDefaultAsync(f => f.UserId == userId && f.EntityType == req.EntityType && f.EntityId == req.EntityId);

        if (existing != null)
        {
            existing.Score = req.Score;
            existing.Comment = req.Comment;
            existing.CreatedAt = DateTime.Now;
            _context.UserRatings.Update(existing);
        }
        else
        {
            var rating = new UserRating
            {
                UserId = userId,
                EntityType = req.EntityType,
                EntityId = req.EntityId,
                Score = req.Score,
                Comment = req.Comment,
                CreatedAt = DateTime.Now
            };
            _context.UserRatings.Add(rating);
        }

        await _context.SaveChangesAsync();

        // Calculate new stats
        var allRatings = await _context.UserRatings
            .Where(r => r.EntityType == req.EntityType && r.EntityId == req.EntityId)
            .ToListAsync();

        var avg = allRatings.Any() ? allRatings.Average(r => r.Score) : 0;
        
        return Ok(new { averageRating = Math.Round(avg, 1), totalRatings = allRatings.Count, userScore = req.Score });
    }
}
