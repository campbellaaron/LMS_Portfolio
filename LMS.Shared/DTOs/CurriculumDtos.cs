using System;
using System.Collections.Generic;

namespace LMS.Shared.DTOs
{
    public class CourseCurriculumDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<SectionDto> Sections { get; set; } = new();
    }

    public class SectionDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
        public List<LessonDto> Lessons { get; set; } = new();
    }

    public class LessonDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = "Video";
        public int OrderIndex { get; set; }
    }

    public class CreateLessonDto
    {
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = "Video"; // Default to Video for now
    }

    public class CreateSectionDto
    {
        public string Title { get; set; } = string.Empty;
    }

    public class UpdateLessonDto
    {
        public string Title { get; set; } = string.Empty;
        public string? ContentText { get; set; } // For Articles
        public string? VideoUrl { get; set; }    // For Videos
    }

    public class LessonDetailDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? ContentText { get; set; }
        public string? VideoUrl { get; set; }
    }
}