using StudentManagement.CQRS.Interfaces;
using StudentManagement.CQRS.Queries;
using StudentManagement.Repositories;
using StudentManagement.Dtos;

namespace StudentManagement.CQRS.Handlers
{
    public class GetAllStudentsHandler : IRequestHandler<GetAllStudentsQuery, IEnumerable<StudentDto>>
    {
        private readonly IStudentRepository _repo;
        public GetAllStudentsHandler(IStudentRepository repo) => _repo = repo;

        public Task<IEnumerable<StudentDto>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken = default)
        {
            var list = _repo.GetAll()
                           .Select(s => new StudentDto
                           {
                               Id = s.Id,
                               Name = s.Name,
                               Course = s.Course,
                               Marks = s.Marks
                           });

            return Task.FromResult(list);
        }
    }
}
