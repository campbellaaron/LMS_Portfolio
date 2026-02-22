using LMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LMS.Domain.Entities
{
    public class Lesson : BaseEntity
    {
        public required string Title { get; set; }

        public LessonType Type { get; set; }

        public string? VideoUrl { get; set; }
        public string? ContentText { get; set; }

        public int OrderIndex { get; set; }

        // --- Relationships ---
        public Guid SectionId { get; set; }
        public Section? Section { get; set; }
    }

    public enum LessonType
    {
        Video,
        Article,
        Quiz
    }
}