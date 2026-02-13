using LMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LMS.Domain.Entities
{
    public class Section : BaseEntity
    {

        public required string Title { get; set; } // 'required' needs C# 11+ (NET 7/8/9)
        public int OrderIndex { get; set; } // To keep chapters in order

        // --- Relationships ---
        public Guid CourseId { get; set; }
        public Course? Course { get; set; }

        public List<Lesson> Lessons { get; set; } = new();
    }
}
