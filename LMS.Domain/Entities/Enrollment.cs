using LMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LMS.Domain.Entities
{
    public class Enrollment : BaseEntity
    {
        public Guid UserId { get; set; }
        public User? User { get; set; } 

        public Guid CourseId { get; set; }
        public Course? Course { get; set; } 

        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        public double ProgressPercentage { get; set; }
        public bool IsCompleted { get; set; }
    }
}
