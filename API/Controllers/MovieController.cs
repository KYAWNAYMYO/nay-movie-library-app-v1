using API.DTOs;
using API.Entities;
using API.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace API.Controllers
{
    public class MovieController(IOptions<TmdbApiSettings> apiConfig) : BaseApiController
    {
        private HttpClient? httpClient;
        private readonly string baseUrl = apiConfig.Value.BaseUrl;
        private readonly string apiKey = apiConfig.Value.APIKey;

        private readonly string readAccessToken = apiConfig.Value.APIReadAccessToken;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<MovieResponse>>> GetMovies([FromQuery] MovieParams movieParams)
        {
            MovieResponse movieResponse = new();
            httpClient = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"{baseUrl}{movieParams.MovieFilter}?language=en-US&page={movieParams.PageNumber}"),
                Headers =
                {
                    { "accept", "application/json" },
                    { "Authorization", $"Bearer {readAccessToken}" },
                },
            };

            string? jsonResponse = null;
            try
            {
                HttpResponseMessage response = await httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();
                jsonResponse = await response.Content.ReadAsStringAsync();
                if (jsonResponse != null)
                {
                    movieResponse = JsonConvert.DeserializeObject<MovieResponse>(jsonResponse)!;      
                }                          
            }
            catch (HttpRequestException ex)
            {
                return BadRequest(ex.Message);                    
            }
            return Ok(movieResponse);
        }
        
    }
}
