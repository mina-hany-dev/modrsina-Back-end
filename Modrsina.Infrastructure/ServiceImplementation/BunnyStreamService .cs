using Microsoft.Extensions.Configuration;
using Modrsina.Application.Interface;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace Modrsina.Infrastructure.ServiceImplementation
{
    public class BunnyStreamService : IBunnyStreamService
    {
        private const string TusUploadEndpoint =
            "https://video.bunnycdn.com/tusupload";

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public BunnyStreamService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> CreateVideoAsync(
            string title,
            CancellationToken cancellationToken = default)
        {
            var libraryId = _configuration["BunnyStream:LibraryId"];
            var apiKey = _configuration["BunnyStream:ApiKey"];

            using var createRequest = new HttpRequestMessage(
                HttpMethod.Post,
                $"library/{libraryId}/videos");

            createRequest.Headers.Add("AccessKey", apiKey);

            createRequest.Content = JsonContent.Create(new
            {
                title = title
            });

            using var createResponse = await _httpClient.SendAsync(
                createRequest,
                cancellationToken);

            createResponse.EnsureSuccessStatusCode();

            var result = await createResponse.Content
                .ReadFromJsonAsync<BunnyCreateVideoResponse>(
                    cancellationToken: cancellationToken);

            if (result == null || string.IsNullOrWhiteSpace(result.Guid))
                throw new Exception("Failed to create Bunny video.");

            return result.Guid;
        }

        public BunnyUploadCredentials CreateUploadCredentials(
            string videoId,
            DateTimeOffset expireAt)
        {
            var libraryId = _configuration["BunnyStream:LibraryId"];
            var apiKey = _configuration["BunnyStream:ApiKey"];

            var expireAtUnix = expireAt.ToUnixTimeSeconds();

            var signature = Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(
                        $"{libraryId}{apiKey}{expireAtUnix}{videoId}")))
                .ToLowerInvariant();

            return new BunnyUploadCredentials
            {
                LibraryId = libraryId!,
                TusEndpoint = TusUploadEndpoint,
                Signature = signature,
                ExpireAt = expireAt
            };
        }

        public async Task<string> UploadVideoAsync(
            string title,
            Stream videoStream,
            CancellationToken cancellationToken = default)
        {
            var libraryId = _configuration["BunnyStream:LibraryId"];
            var apiKey = _configuration["BunnyStream:ApiKey"];

            // Step 1: Create Video

            var videoId = await CreateVideoAsync(title, cancellationToken);

            // Step 2: Upload Video Content

            using var uploadRequest = new HttpRequestMessage(
                HttpMethod.Put,
                $"library/{libraryId}/videos/{videoId}");

            uploadRequest.Headers.Add("AccessKey", apiKey);

            uploadRequest.Content = new StreamContent(videoStream);

            uploadRequest.Content.Headers.ContentType =
                new MediaTypeHeaderValue("application/octet-stream");

            using var uploadResponse = await _httpClient.SendAsync(
                uploadRequest,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            uploadResponse.EnsureSuccessStatusCode();

            return videoId;
        }

        public async Task<int> GetVideoStatusAsync(
            string videoId,
            CancellationToken cancellationToken = default)
        {
            var result = await GetVideoAsync(videoId, cancellationToken);

            return result.Status;
        }

        public async Task<int> GetVideoDurationAsync(
            string videoId,
            CancellationToken cancellationToken = default)
        {
            var result = await GetVideoAsync(videoId, cancellationToken);

            return result.Length;
        }

        private async Task<BunnyVideoResponse> GetVideoAsync(
            string videoId,
            CancellationToken cancellationToken)
        {
            var libraryId = _configuration["BunnyStream:LibraryId"];
            var apiKey = _configuration["BunnyStream:ApiKey"];

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"library/{libraryId}/videos/{videoId}");

            request.Headers.Add("AccessKey", apiKey);

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<BunnyVideoResponse>(
                    cancellationToken: cancellationToken);

            if (result == null)
                throw new Exception("Failed to read Bunny video.");

            return result;
        }

        private class BunnyVideoResponse
        {
            [JsonPropertyName("length")]
            public int Length { get; set; }

            [JsonPropertyName("status")]
            public int Status { get; set; }
        }

        private class BunnyCreateVideoResponse
        {
            [JsonPropertyName("guid")]
            public string Guid { get; set; } = null!;
        }
    }
}
