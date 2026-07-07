using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STum.Data;
using STum.Models.Entities;
using STUmanager.Models;
using STUmanager.Models.DTO;
using STUmanager.Repository;

namespace STUmanager.Controllers
{
    public class AdminController : Controller
    {
        private readonly STUmanagerDbContext dbContext;
        private readonly IAdminRepository adminRepository;
        private readonly IMapper mapper;

        public AdminController(STUmanagerDbContext dbContext , IAdminRepository adminRepository , IMapper mapper)
        {
            this.dbContext = dbContext;
            this.adminRepository = adminRepository;
            this.mapper = mapper;
        }

        [HttpGet]
        public IActionResult Add()
        {
          
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Add(AddStudentDto addStudentDto)
        {
            var StuDomainModel = mapper.Map<Student>(addStudentDto);
            StuDomainModel = await adminRepository.AddAsync(StuDomainModel);
            return View(mapper.Map<AddStudentDto>(StuDomainModel));
        }



        [HttpGet]
        public async Task<IActionResult> List(string searchString, string sortOrder , int? ageFrom , int? ageTo , int? age)
        {
            var students = await adminRepository.ListAsync(searchString , ageFrom , ageTo , age ,sortOrder );
            return View(mapper.Map<List<StudentDto>>(students));
        }



        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var student = await adminRepository.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            var studentDto = mapper.Map<UpdateStudentDto>(student);
            return View(studentDto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id , UpdateStudentDto updateStudentDto)
        {
            var studentDomainModel = mapper.Map<Student>(updateStudentDto);
            studentDomainModel = await adminRepository.EditAsync(id, studentDomainModel);
            if (studentDomainModel == null)
            {
                return NotFound();
            }
               await dbContext.SaveChangesAsync();
            var studentDto = mapper.Map<UpdateStudentDto>(studentDomainModel);
            return RedirectToAction("List", "Admin");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
           var StuDomainModel = await adminRepository.DeleteAsync(id);
            if (StuDomainModel == null)
            {
                return NotFound("student not found ");
            }
            var stuDto = mapper.Map<StudentDto>(StuDomainModel);
            return RedirectToAction("List", "Admin");
        }
    }
}
