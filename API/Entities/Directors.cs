namespace API.Entities;

public class Directors
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public required string DirectorName { get; set; }

    public DateOnly DateOfBirth { get; set; }

    public string? ImageUrl { get; set; }

    public string? Nationality { get; set; }

    public string? Address { get; set; }

    public string? CreateUserId { get; set; }

    public string? UpdtUserId { get; set; }

    public DateTime CreateDtTm { get; set; } = DateTime.UtcNow;

    public DateTime UpdtDtTm { get; set; } = DateTime.UtcNow;

    public int ActiveInd { get; set; } = 1; 

    //Navigation property
}
