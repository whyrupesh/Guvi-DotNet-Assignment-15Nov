using StudentManagement.CQRS.Interfaces;
using StudentManagement.CQRS.Commands;
using StudentManagement.Repositories;
using StudentManagement.Models;

namespace StudentManagement.CQRS.Handlers
{
    public class AddStudentHandler : IRequestHandler<AddStudentCommand, int>
    {
        private readonly IStudentRepository _repo;
        public AddStudentHandler(IStudentRepository repo) => _repo = repo;

        public Task<int> Handle(AddStudentCommand request, CancellationToken cancellationToken = default)
        {
            var student = new Student
            {
                Name = request.Name,
                Course = request.Course,
                Marks = request.Marks
            };
            var id = _repo.Add(student);
            return Task.FromResult(id);
        }
    }
}
