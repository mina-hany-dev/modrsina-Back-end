using Modrsina.Application.DTOs;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;

namespace Modrsina.Application.Mappers
{
    public static class VideoMapper
    {
        public static VideoManagementDto ToManagementDto(Vedio video)
        {
            return new VideoManagementDto
            {
                Id = video.Id,
                PublicId = video.PublicId,
                Title = video.Title,
                Description = video.Description,
                VideoId = video.VideoId,
                DurationInSeconds = video.DurationInSeconds,
                Order = video.Order,
                IsActive = video.IsActive,
                Views = video.Views,
                CreatedAt = video.CreatedAt
            };
        }

        public static List<VideoManagementDto> ToManagementDtoList(
            IEnumerable<Vedio> videos)
        {
            return videos.Select(ToManagementDto).ToList();
        }
    }
}
