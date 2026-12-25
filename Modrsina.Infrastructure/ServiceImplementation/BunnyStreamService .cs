using Microsoft.Extensions.Configuration;
using Modrsina.Application.Interface;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Modrsina.Infrastructure.ServiceImplementation
{
    public class BunnyStreamService : IBunnyStreamService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public BunnyStreamService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> UploadVideoAsync(
            string title,
            Stream videoStream,
            CancellationToken cancellationToken = default)
        {
            var libraryId = _configuration["BunnyStream:LibraryId"];
            var apiKey = _configuration["BunnyStream:ApiKey"];

            // Step 1: Create Video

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

            // Step 2: Upload Video Content

            using var uploadRequest = new HttpRequestMessage(
                HttpMethod.Put,
                $"library/{libraryId}/videos/{result.Guid}");

            uploadRequest.Headers.Add("AccessKey", apiKey);

            uploadRequest.Content = new StreamContent(videoStream);

            uploadRequest.Content.Headers.ContentType =
                new MediaTypeHeaderValue("application/octet-stream");

            using var uploadResponse = await _httpClient.SendAsync(
                uploadRequest,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            uploadResponse.EnsureSuccessStatusCode();

            return result.Guid;
        }

        private class BunnyCreateVideoResponse
        {
            [JsonPropertyName("guid")]
            public string Guid { get; set; } = null!;
        }
    }
}