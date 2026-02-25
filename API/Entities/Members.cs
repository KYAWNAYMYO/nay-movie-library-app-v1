using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace API.Entities;

public class Members
{
    public string Id { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string? ImageUrl { get; set; }

    public required string DisplayName { get; set; }

    public DateTime Created { get; set; } = DateTime.UtcNow;

    public DateTime LastActive { get; set; } = DateTime.UtcNow;

    public required string Gender { get; set; }

    public string? Description { get; set; }

    public required string City { get; set; }

    public required string Country { get; set; }

    public string? CreateUserId { get; set; }

    public string? UpdtUserId { get; set; }

    public DateTime CreateDtTm { get; set; } = DateTime.UtcNow;

    public DateTime UpdtDtTm { get; set; } = DateTime.UtcNow;

    public int ActiveInd { get; set; } = 1; 

    //Navigation property
    [JsonIgnore]
    public List<MemberLike> LikedMovies { get; set; } = [];
    
    [JsonIgnore]
    [ForeignKey(nameof(Id))]
    public AppUser User { get; set; } = null!;    
}
