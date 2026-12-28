using System;
using System.ComponentModel.DataAnnotations;

namespace Modrsina.Domain.Entities
{
    public class Plans
    {
        [Key]
        public int Id { get; private set; }

        public string Title { get; private set; } = null!;
        public double Space { get; private set; }
        public decimal Price { get; private set; }
        public int CountOfStudent {  get; private set; }
        public bool ViewControl { get; private set; }
        public int? ViewsForEachVedio { get; private set; }
        public bool defaultPlan { get; private set; }
        public bool ExamProctoring { get; private set; }
        public bool ExportData { get; private set; }
        public int? DurationInDays { get; private set; }

        // EF Core
        private Plans()
        {
        }

        // Factory Method
        public static Plans Create(
            string title,
            double space,
            decimal price,
            bool viewControl,
            bool exportData,
            int CountofStudents,
            bool defaultPlan = false,
            bool ExamProctoring = false,
            int? viewsForEachVedio = null,
            int? durationInDays = null)
        {
            ValidateTitle(title);
            ValidateSpace(space);
            ValidatePrice(price);
            if (!viewControl && viewsForEachVedio != 0)
            {
                throw new ArgumentException(
                    "Views must be zero when view control is disabled.");
            }

            return new Plans
            {
                Title = title,
                Space = space,
                Price = price,
                ViewControl = viewControl,
                ViewsForEachVedio = viewsForEachVedio,
                ExportData = exportData,
                defaultPlan = defaultPlan,
                CountOfStudent = CountofStudents,
                ExamProctoring = ExamProctoring,
                DurationInDays = durationInDays
            };
        }

        // Business Behavior
        public void UpdateDetails(
            string title,
            double space,
            decimal price)
        {
            ValidateTitle(title);
            ValidateSpace(space);
            ValidatePrice(price);

            Title = title;
            Space = space;
            Price = price;
        }

        public void ConfigureDataExport(bool exportData)
        {
            ExportData = exportData;
        }

        public void UpdateDuration(int days)
        {
            if (days <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(days),
                    "Duration must be greater than zero.");

            DurationInDays = days;
        }

        private static void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException(
                    "Plan title is required.",
                    nameof(title));
            }

            if (title.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Plan title cannot exceed 100 characters.",
                    nameof(title));
            }
        }

        private static void ValidateSpace(double space)
        {
            if (double.IsNaN(space) ||
                double.IsInfinity(space) ||
                space <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(space),
                    "Space must be greater than zero.");
            }
        }

        private static void ValidatePrice(decimal price)
        {
            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(price),
                    "Price cannot be negative.");
            }
        }

        private static void ValidateViews(int views)
        {
            if (views < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(views),
                    "Views cannot be negative.");
            }
        }
    }
}