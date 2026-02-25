using System;

namespace API.Entities;

public class Genres
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public required string GenreName { get; set; }

    public string? CreateUserId { get; set; }

    public string? UpdtUserId { get; set; }

    public DateTime CreateDtTm { get; set; } = DateTime.UtcNow;

    public DateTime UpdtDtTm { get; set; } = DateTime.UtcNow;

    public int ActiveInd { get; set; } = 1; 

    //Navigation property
}
