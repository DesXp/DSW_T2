using DSWI_T2_VasquezDejoDesiderio.DTOs;

namespace DSWI_T2_VasquezDejoDesiderio.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetAllAsync();
        Task<CourseDto?> GetByIdAsync(int id);
        Task<CourseDto> CreateAsync(CourseRequestDto dto);
        Task<CourseDto?> UpdateAsync(int id, CourseRequestDto dto);
    }
}
