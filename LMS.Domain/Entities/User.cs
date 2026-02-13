using LMS.Domain.Common;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace LMS.Domain.Entities
{
    public class User : IdentityUser<Guid>
    {
        // IdentityUser already has: Id, UserName, Email, PhoneNumber, etc.
        // We ONLY add what is missing.

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        // Later we can use the fancy IdentityRoles table. 
        // Let's keep this for simplicity for now.
        public int Role { get; set; } // 0 = Student, 1 = Instructor

        // Initialize lists to prevent null reference errors
        public ICollection<Course> AuthoredCourses { get; set; } = new List<Course>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
