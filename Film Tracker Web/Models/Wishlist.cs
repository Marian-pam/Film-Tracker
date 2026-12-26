using Microsoft.AspNetCore.Identity;

namespace Film_Tracker_Web.Models;

public class Wishlist
{
    public int Id { get; set; }
    public int TmdbId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }
}