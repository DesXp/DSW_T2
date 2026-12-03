using DSWI_T2_VasquezDejoDesiderio.Data;
using DSWI_T2_VasquezDejoDesiderio.Interfaces;
using DSWI_T2_VasquezDejoDesiderio.Models;
using DSWI_T2_VasquezDejoDesiderio.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_VasquezDejoDesiderio.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentSummaryViewModel>> GetStudentsAsync()
        {
            return await _context.Students
                .AsNoTracking()
                .OrderByDescending(s => s.Id)
                .Select(s => new StudentSummaryViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    DateOfBirth = s.DateOfBirth,
                    Email = s.Email,
                    Courses = s.StudentCourses
                        .OrderBy(sc => sc.Course.Name)
                        .Select(sc => sc.Course.Name + " (" + sc.Course.Credit + " cr.)")
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<List<CourseCheckboxViewModel>> GetCoursesAsync()
        {
            return await _context.Courses
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CourseCheckboxViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Credit = c.Credit,
                    Description = c.Description
                })
                .ToListAsync();
        }

        public async Task<(bool ok, string mensaje)> RegisterStudentAsync(StudentRegistrationViewModel model)
        {
            var courseIds = model.SelectedCourseIds.Distinct().ToList();
            if (courseIds.Count == 0)
                return (false, "Debe seleccionar al menos un curso.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var student = new Student
                {
                    Name = model.Name.Trim(),
                    DateOfBirth = model.DateOfBirth,
                    Email = model.Email.Trim()
                };

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                var cursosValidos = await _context.Courses.CountAsync(c => courseIds.Contains(c.Id));
                if (cursosValidos != courseIds.Count)
                    throw new Exception("Uno o mas cursos no existen.");

                foreach (var courseId in courseIds)
                {
                    _context.StudentCourses.Add(new StudentCourse
                    {
                        StudentId = student.Id,
                        CourseId = courseId
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, "Estudiante registrado correctamente.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();
                return (false, "No se pudo registrar: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }
    }
}
