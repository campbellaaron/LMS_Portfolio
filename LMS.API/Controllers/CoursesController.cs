using LMS.Application.Interfaces;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using LMS.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace LMS.API.Controllers
{
    public class CreateCourseRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ThumbnailUrl { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseRepository _repository;

        // Inject the Repository 
        public CoursesController(ICourseRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
        {
            var courses = await _repository.GetAllCoursesAsync();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(Guid id)
        {
            var course = await _repository.GetCourseByIdAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Course>> CreateCourse(CreateCourseRequest request)
        {
            // 2. IDENTIFY THE USER: Get their ID from the secure token
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized("User ID is missing.");
            }

            // 3. BUILD THE ENTITY: We trust the Token, not the Client
            var newCourse = new Course
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                Price = request.Price,
                ThumbnailUrl = request.ThumbnailUrl,
                IsPublished = true,
                InstructorId = Guid.Parse(userIdString) // <--- MAGIC: Uses the logged-in User's ID
            };

            await _repository.AddCourseAsync(newCourse);

            return CreatedAtAction(nameof(GetCourses), new { id = newCourse.Id }, newCourse);
        }

        [HttpGet("{id}/curriculum")]
        public async Task<ActionResult<CourseCurriculumDto>> GetCurriculum(Guid id)
        {
            var course = await _repository.GetCourseWithCurriculumAsync(id);

            if (course == null) return NotFound();

            // In a big app, we'd use AutoMapper, but this is faster for now.
            var dto = new CourseCurriculumDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Sections = course.Sections.Select(s => new SectionDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    OrderIndex = s.OrderIndex,
                    Lessons = s.Lessons.Select(l => new LessonDto
                    {
                        Id = l.Id,
                        Title = l.Title,
                        Type = l.Type.ToString(),
                        OrderIndex = l.OrderIndex
                    }).ToList()
                }).ToList()
            };

            return Ok(dto);
        }

        [Authorize]
        [HttpPost("{courseId}/sections")]
        public async Task<ActionResult<SectionDto>> AddSection(Guid courseId, CreateSectionDto request)
        {
            Console.WriteLine("--- WHO IS THIS USER? ---");
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"Type: {claim.Type}, Value: {claim.Value}");
            }
            var course = await _repository.GetCourseWithCurriculumAsync(courseId);
            if (course == null) return NotFound("Course not found.");

            // --- DEBUGGING BLOCK START ---
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = Guid.Parse(userIdString!);

            Console.WriteLine($"[SECURITY CHECK] Current User: {userId}");
            Console.WriteLine($"[SECURITY CHECK] Course Owner: {course.InstructorId}");
            Console.WriteLine($"[SECURITY CHECK] Am I Admin? {User.IsInRole("Admin")}");

            // The logic: If IDs don't match AND you aren't an Admin -> Block access
            if (course.InstructorId != userId && !User.IsInRole("Admin"))
            {
                Console.WriteLine("[SECURITY CHECK] ⛔ BLOCKED: User does not own this course.");
                return Forbid();
            }
            // --- DEBUGGING BLOCK END ---

            var newSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                Title = request.Title,
                OrderIndex = course.Sections.Any() ? course.Sections.Max(s => s.OrderIndex) + 1 : 1
            };

            await _repository.AddSectionAsync(newSection);

            return Ok(new SectionDto { Id = newSection.Id, Title = newSection.Title, OrderIndex = newSection.OrderIndex });
        }

        [Authorize]
        [HttpPost("{courseId}/sections/{sectionId}/lessons")]
        public async Task<ActionResult<LessonDto>> AddLesson(Guid courseId, Guid sectionId, CreateLessonDto request)
        {
            var course = await _repository.GetCourseWithCurriculumAsync(courseId);
            if (course == null) return NotFound("Course not found.");
            var section = course.Sections.FirstOrDefault(s => s.Id == sectionId);
            if (section == null) return NotFound("Section not found.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = Guid.Parse(userIdString!);
            if (course.InstructorId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var newLesson = new Lesson
            {
                Id = Guid.NewGuid(),
                SectionId = sectionId,
                Title = request.Title,
                Type = Enum.Parse<LessonType>(request.Type),
                OrderIndex = section.Lessons.Any() ? section.Lessons.Max(l => l.OrderIndex) + 1 : 1
            };
            await _repository.AddLessonAsync(newLesson);
            return Ok(new LessonDto { Id = newLesson.Id, Title = newLesson.Title, Type = newLesson.Type.ToString(), OrderIndex = newLesson.OrderIndex });
        }

        [HttpPut("{courseId}/lessons/{lessonId}")]
        [Authorize]
        public async Task<ActionResult> UpdateLesson(Guid courseId, Guid lessonId, UpdateLessonDto request)
        {
            var course = await _repository.GetCourseWithCurriculumAsync(courseId);
            if (course == null) return NotFound("Course not found.");

            var lesson = course.Sections.SelectMany(s => s.Lessons).FirstOrDefault(l => l.Id == lessonId);
            if (lesson == null) return NotFound("Lesson not found.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = Guid.Parse(userIdString!);
            if (course.InstructorId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            lesson.Title = request.Title;
            lesson.ContentText = request.ContentText;
            lesson.VideoUrl = request.VideoUrl;

            await _repository.UpdateLessonAsync(lesson);
            return NoContent();
        }

        [HttpGet("{courseId}/lessons/{lessonId}")]
        public async Task<ActionResult<LessonDetailDto>> GetLessonDetail(Guid courseId, Guid lessonId)
        {
            var course = await _repository.GetCourseWithCurriculumAsync(courseId);
            if (course == null) return NotFound("Course not found.");

            var lesson = course.Sections.SelectMany(s => s.Lessons).FirstOrDefault(l => l.Id == lessonId);
            if (lesson == null) return NotFound("Lesson not found.");
            var dto = new LessonDetailDto
            {
                Id = lesson.Id,
                Title = lesson.Title,
                Type = lesson.Type.ToString(),
                ContentText = lesson.ContentText,
                VideoUrl = lesson.VideoUrl
            };
            return Ok(dto);
        }
    }
}