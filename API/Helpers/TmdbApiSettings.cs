using System;

namespace API.Helpers;

public class TmdbApiSettings
{
    public required string BaseUrl { get; set; }

    public required string APIKey { get; set; }

    public required string APIReadAccessToken { get; set; }
}
