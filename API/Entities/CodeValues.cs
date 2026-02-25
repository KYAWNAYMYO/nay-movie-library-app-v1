
namespace API.Entities;

public class CodeValues
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public required int CodeValue { get; set; }

    public required int CodeSet { get; set; }

    public required string CodeValueDisplay { get; set; }
    
    public string? CodeValueDesc { get; set; }

    public string? CreateUserId { get; set; }

    public string? UpdtUserId { get; set; }

    public DateTime CreateDtTm { get; set; } = DateTime.UtcNow;

    public DateTime UpdtDtTm { get; set; } = DateTime.UtcNow;

    public int ActiveInd { get; set; } = 1; 
}
