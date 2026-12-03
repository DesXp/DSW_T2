using DSWI_T2_VasquezDejoDesiderio.Data;
using DSWI_T2_VasquezDejoDesiderio.DTOs;
using DSWI_T2_VasquezDejoDesiderio.Interfaces;
using DSWI_T2_VasquezDejoDesiderio.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_VasquezDejoDesiderio.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;

        public CourseService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CourseDto>> GetAllAsync()
        {
            return await _context.Courses
                .AsNoTracking()
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Credit = c.Credit,
                    Description = c.Description
                })
                .ToListAsync();
        }

        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Credit = c.Credit,
                    Description = c.Description
                })
                .FirstOrDefaultAsync();
        }

        public async Task<CourseDto> CreateAsync(CourseRequestDto dto)
        {
            var course = new Course
            {
                Name = dto.Name.Trim(),
                Credit = dto.Credit,
                Description = dto.Description?.Trim()
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return new CourseDto
            {
                Id = course.Id,
                Name = course.Name,
                Credit = course.Credit,
                Description = course.Description
            };
        }

        public async Task<CourseDto?> UpdateAsync(int id, CourseRequestDto dto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return null;

            course.Name = dto.Name.Trim();
            course.Credit = dto.Credit;
            course.Description = dto.Description?.Trim();

            await _context.SaveChangesAsync();

            return new CourseDto
            {
                Id = course.Id,
                Name = course.Name,
                Credit = course.Credit,
                Description = course.Description
            };
        }
    }
}
