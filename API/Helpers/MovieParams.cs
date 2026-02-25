using System;

namespace API.Helpers;

public class MovieParams : PagingParams
{
    public string? MovieFilter { get; set; } = "top_rated";
}
