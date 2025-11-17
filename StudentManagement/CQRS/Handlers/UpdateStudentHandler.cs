using StudentManagement.CQRS.Interfaces;
using StudentManagement.CQRS.Commands;
using StudentManagement.Repositories;
using StudentManagement.Models;

namespace StudentManagement.CQRS.Handlers
{
    public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, bool>
    {
        private readonly IStudentRepository _repo;
        public UpdateStudentHandler(IStudentRepository repo) => _repo = repo;

        public Task<bool> Handle(UpdateStudentCommand request, CancellationToken cancellationToken = default)
        {
            var student = new Student
            {
                Id = request.Id,
                Name = request.Name,
                Course = request.Course,
                Marks = request.Marks
            };
            var ok = _repo.Update(student);
            return Task.FromResult(ok);
        }
    }
}
