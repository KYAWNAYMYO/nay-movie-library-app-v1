using System;

namespace API.Entities;

public class MemberLike
{

    public required string SourceMemberId { get; set; }

    public Members SourceMember { get; set; } = null!;

    public required string TargetMovieId { get; set; }

    public Movies TargetMovie { get; set; } = null!;
}
