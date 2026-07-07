using STum.Models.Entities;

namespace STUmanager.Repository
{
    public interface IAdminRepository
    {
    Task<Student> AddAsync(Student student);
    Task<List<Student>> ListAsync(string searchString, int? ageFrom, int? ageTo, int? age ,  string sortOrder);
    Task<Student?> EditAsync(Guid id , Student student);
    Task<Student?> DeleteAsync(Guid id);
    Task<Student?> GetByIdAsync(Guid id);

    }
}
