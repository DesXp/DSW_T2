using System.ComponentModel.DataAnnotations;

namespace DSWI_T2_VasquezDejoDesiderio.ViewModels;

public class StudentRegistrationViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Nombre completo")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de nacimiento")]
    public DateOnly DateOfBirth { get; set; } = new DateOnly(2002, 1, 1);

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Correo electrónico")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Cursos a matricular")]
    public List<int> SelectedCourseIds { get; set; } = new();

    public List<CourseCheckboxViewModel> AvailableCourses { get; set; } = new();
}

public class CourseCheckboxViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Credit { get; set; }
    public string? Description { get; set; }
}

public class StudentSummaryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public List<string> Courses { get; set; } = new();
}
