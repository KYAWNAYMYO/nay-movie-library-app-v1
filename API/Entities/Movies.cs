using System.Text.Json.Serialization;
namespace API.Entities;

public class Movies
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public required string MovieTitle { get; set; }

    public string? ImdbId { get; set; }

    public required string DirectorId { get; set; }

    public required string GenreId { get; set; }

    public required Genres Genres { get; set; }

    public required string Language { get; set; }

    public string? Overview { get; set; }

    public string? PosterPath { get; set; }

    public DateOnly ReleaseDate { get; set; }

    public bool IsAdult { get; set; } = false;

    public double Popularity { get; set; }

    public string? CreateUserId { get; set; }

    public string? UpdtUserId { get; set; }

    public DateTime CreateDtTm { get; set; } = DateTime.UtcNow;

    public DateTime UpdtDtTm { get; set; } = DateTime.UtcNow;

    public int ActiveInd { get; set; } = 1; 

    //Navigation property
    [JsonIgnore]
    public List<MemberLike> LikedByMembers { get; set; } = [];
}
