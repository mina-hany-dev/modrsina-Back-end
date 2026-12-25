using Modrsina.Domain.enums;
using System.ComponentModel.DataAnnotations;

namespace Modrsina.Domain.Entities
{
    public class AcYear
    {
        [Key]
        public int Id { get; private set; }

        public string Title { get; private set; } = null!;

        public Level Level { get; private set; }

        protected AcYear()
        {
        }

        public AcYear(string name, Level level)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Academic year name is required.");

            if (!Enum.IsDefined(typeof(Level), level))
                throw new ArgumentException("Invalid academic level.");

            Title = name.Trim();
            Level = level;
        }

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Academic year name is required.");

            Title = name.Trim();
        }

        public void UpdateLevel(Level level)
        {
            if (!Enum.IsDefined(typeof(Level), level))
                throw new ArgumentException("Invalid academic level.");

            Level = level;
        }
    }
}