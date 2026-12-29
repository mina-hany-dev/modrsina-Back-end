using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Interface
{
    public interface IBunnyStreamService
    {
        Task<string> CreateVideoAsync(
               string title,
               CancellationToken cancellationToken = default);

        BunnyUploadCredentials CreateUploadCredentials(
               string videoId,
               DateTimeOffset expireAt);

        Task<string> UploadVideoAsync(
               string title,
               Stream videoStream,
               CancellationToken cancellationToken = default);

        Task<int> GetVideoStatusAsync(
               string videoId,
               CancellationToken cancellationToken = default);

        Task<int> GetVideoDurationAsync(
               string videoId,
               CancellationToken cancellationToken = default);
    }

    public class BunnyUploadCredentials
    {
        public string LibraryId { get; set; } = string.Empty;
        public string TusEndpoint { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
        public DateTimeOffset ExpireAt { get; set; }
    }
}
