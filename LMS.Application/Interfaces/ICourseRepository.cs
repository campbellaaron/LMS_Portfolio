using LMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LMS.Application.Interfaces
{
    public interface ICourseRepository
    {
        Task<Course> GetCourseByIdAsync(Guid courseId);
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task AddCourseAsync(Course course);
        Task UpdateCourseAsync(Course course);
        Task DeleteCourseAsync(Guid courseId);

        Task<IEnumerable<Course>> GetCoursesByInstructorIdAsync(Guid instructorId);
        Task<Course?> GetCourseWithCurriculumAsync(Guid courseId);
        Task AddSectionAsync(Section section);
        Task AddLessonAsync(Lesson lesson);
        Task UpdateLessonAsync(Lesson lesson);
    }
}
