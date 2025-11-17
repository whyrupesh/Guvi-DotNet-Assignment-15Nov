using StudentManagement.CQRS.Interfaces;
using StudentManagement.Dtos;

namespace StudentManagement.CQRS.Queries
{
    public class GetAllStudentsQuery : IRequest<IEnumerable<StudentDto>>
    {
    }
}
