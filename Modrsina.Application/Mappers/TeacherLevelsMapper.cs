using Modrsina.Application.DTOs;
using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Mappers
{
    public class TeacherLevelsMapper
    {
        public static TeacherLevelsdto ToDto(TeacherLevels entity)
        {
            return new TeacherLevelsdto
            {
                Level = entity.Level,
                CountOfCourses = entity.CountOfCourses,
            };
        }

        // DTO -> Entity
        public static TeacherLevels ToEntity(
            TeacherLevelsdto dto,
            int teacherId)
        {
            return new TeacherLevels(dto.Level, teacherId);
        }

        // List<Entity> -> List<DTO>
        public static List<TeacherLevelsdto> ToDtoList(
            IEnumerable<TeacherLevels> entities)
        {
            return entities.Select(ToDto).ToList();
        }

        // List<DTO> -> List<Entity>
        public static List<TeacherLevels> ToEntityList(
            IEnumerable<TeacherLevelsdto> dtos,
            int teacherId)
        {
            return dtos
                .Select(dto => ToEntity(dto, teacherId))
                .ToList();
        }
    }
}
