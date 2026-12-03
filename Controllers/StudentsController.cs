using DSWI_T2_VasquezDejoDesiderio.Interfaces;
using DSWI_T2_VasquezDejoDesiderio.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_VasquezDejoDesiderio.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _studentService.GetStudentsAsync();
            return View(lista);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new StudentRegistrationViewModel
            {
                AvailableCourses = await _studentService.GetCoursesAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentRegistrationViewModel model)
        {
            if (model.SelectedCourseIds.Count == 0)
                ModelState.AddModelError("SelectedCourseIds", "Seleccione al menos un curso.");

            if (!ModelState.IsValid)
            {
                model.AvailableCourses = await _studentService.GetCoursesAsync();
                return View(model);
            }

            var resultado = await _studentService.RegisterStudentAsync(model);
            if (!resultado.ok)
            {
                ModelState.AddModelError("", resultado.mensaje);
                model.AvailableCourses = await _studentService.GetCoursesAsync();
                return View(model);
            }

            TempData["Mensaje"] = resultado.mensaje;
            return RedirectToAction(nameof(Index));
        }
    }
}
