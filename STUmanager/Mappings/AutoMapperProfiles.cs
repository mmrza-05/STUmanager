using AutoMapper;
using STum.Models.Entities;
using STUmanager.Models.DTO;

namespace STUmanager.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles() 
        {
            CreateMap<Student , StudentDto>().ReverseMap();
            CreateMap<AddStudentDto, Student>().ReverseMap();
            CreateMap<UpdateStudentDto, Student>().ReverseMap();
           
        } 
    }
}
