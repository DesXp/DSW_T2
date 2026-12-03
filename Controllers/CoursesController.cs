using DSWI_T2_VasquezDejoDesiderio.DTOs;
using DSWI_T2_VasquezDejoDesiderio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_VasquezDejoDesiderio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cursos = await _courseService.GetAllAsync();
            return Ok(cursos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var curso = await _courseService.GetByIdAsync(id);
            if (curso == null)
                return NotFound(new { mensaje = "Curso no encontrado" });

            return Ok(curso);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CourseRequestDto dto)
        {
            var creado = await _courseService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CourseRequestDto dto)
        {
            var actualizado = await _courseService.UpdateAsync(id, dto);
            if (actualizado == null)
                return NotFound(new { mensaje = "Curso no encontrado" });

            return Ok(actualizado);
        }
    }
}
