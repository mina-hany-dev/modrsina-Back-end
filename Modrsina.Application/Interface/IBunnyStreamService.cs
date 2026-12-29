using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Interface
{
    public interface IBunnyStreamService
    {
        Task<string> UploadVideoAsync(
               string title,
               Stream videoStream,
               CancellationToken cancellationToken = default);

        Task<int> GetVideoDurationAsync(
               string videoId,
               CancellationToken cancellationToken = default);
    }
}
