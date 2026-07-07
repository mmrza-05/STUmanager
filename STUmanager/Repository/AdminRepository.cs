using Microsoft.EntityFrameworkCore;
using STum.Data;
using STum.Models.Entities;

namespace STUmanager.Repository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly STUmanagerDbContext dbContext;

        public AdminRepository(STUmanagerDbContext dbContext )
        {
            this.dbContext = dbContext;
        }

       public async Task<Student> AddAsync(Student student)
        { 
            await dbContext.students.AddAsync( student );
            await dbContext.SaveChangesAsync();
            return student;
          
        }

        public async Task<Student?> DeleteAsync(Guid id)
        {
            var existStudent = await dbContext.students.FirstOrDefaultAsync(x => x.Id == id);
            if (existStudent == null) 
            {
                return null;
            }

            dbContext.students.Remove( existStudent );
            await dbContext.SaveChangesAsync();
            return existStudent;
        }

        public async Task<Student?> EditAsync(Guid id, Student student)
        {
            var existStudent = await dbContext.students.FirstOrDefaultAsync(x => x.Id == id);
            if (existStudent == null)
            {
                return null;
            }

            existStudent.Name = student.Name;
            existStudent.Age = student.Age;
            existStudent.Email = student.Email;
            existStudent.Phone = student.Phone;
            existStudent.Subscribed = student.Subscribed;  
            await dbContext.SaveChangesAsync();
            return existStudent;

        }

        public async Task<List<Student>> ListAsync(string searchString,int? ageTo , int? ageFrom,int? age ,  string sortOrder)
        {
            //fillter
            var query = dbContext.students.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.Name.Contains(searchString));
            }
            if(ageFrom.HasValue)
            {
                query = query.Where(s => s.Age <= ageFrom.Value);
            }
            if (ageTo.HasValue)
            {
                query = query.Where(s => s.Age >= ageTo.Value);
            }
            //sorting
            query = sortOrder switch
            {
                "age_asc" => query.OrderBy(s => s.Age),
                _=> query.OrderBy(s => s.Name)
            };
        return await query.ToListAsync();
        }

       public async Task<Student?> GetByIdAsync(Guid id)
        {
           return await dbContext.students.FirstOrDefaultAsync(x=> x.Id == id);   
        }
    }
}
