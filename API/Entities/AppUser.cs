using System.Text.Json.Serialization;

namespace API.Entities;

public class AppUser
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public required string UserName { get; set; }

    public required string UserEmail { get; set; }

    public DateTime EffectiveDttm { get; set; }

    public DateTime ExpiryDttm { get; set; } = DateTime.UtcNow;

    public required int UserAccountStatusCv { get; set; }

    public string? UserAccountStatusCodeValueId { get; set; }

    public CodeValues? UserAccountStatusCodeValue { get; set; }


    public DateTime LastLoginDttm { get; set; } = DateTime.UtcNow;

    public string? LastLoginIp { get; set; }

    public string? ImageUrl { get; set; }

    public required byte[] PasswordHash { get; set; }

    public required byte[] PasswordSalt { get; set; }

    //Navigation property
    [JsonIgnore]
    public Members Members { get; set; } = null!;
}
