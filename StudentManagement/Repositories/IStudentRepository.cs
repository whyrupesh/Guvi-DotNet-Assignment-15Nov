using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public interface IStudentRepository
    {
        int Add(Student student);
        bool Update(Student student);
        bool Delete(int id);
        IEnumerable<Student> GetAll();
    }
}
