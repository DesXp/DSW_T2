using System.ComponentModel.DataAnnotations;

namespace DSWI_T2_VasquezDejoDesiderio.DTOs;

public class CourseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Credit { get; set; }
    public string? Description { get; set; }
}

public class CourseRequestDto
{
    [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 20, ErrorMessage = "Los créditos deben estar entre 1 y 20.")]
    public int Credit { get; set; }

    [StringLength(255, ErrorMessage = "Máximo 255 caracteres.")]
    public string? Description { get; set; }
}
