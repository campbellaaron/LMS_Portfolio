using LMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LMS.Domain.Entities
{
    public class Course : BaseEntity
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string ThumbnailUrl { get; set; }
        public decimal Price { get; set; }
        public bool IsPublished { get; set; }

        public Guid InstructorId { get; set; }

        public User? Instructor { get; set; }

        public ICollection<Section> Sections { get; set; } = new List<Section>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
