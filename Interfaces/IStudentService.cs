using DSWI_T2_VasquezDejoDesiderio.ViewModels;

namespace DSWI_T2_VasquezDejoDesiderio.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentSummaryViewModel>> GetStudentsAsync();
        Task<List<CourseCheckboxViewModel>> GetCoursesAsync();
        Task<(bool ok, string mensaje)> RegisterStudentAsync(StudentRegistrationViewModel model);
    }
}
