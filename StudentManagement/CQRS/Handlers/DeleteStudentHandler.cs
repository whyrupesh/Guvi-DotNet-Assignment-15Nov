using StudentManagement.CQRS.Interfaces;
using StudentManagement.CQRS.Commands;
using StudentManagement.Repositories;

namespace StudentManagement.CQRS.Handlers
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, bool>
    {
        private readonly IStudentRepository _repo;
        public DeleteStudentHandler(IStudentRepository repo) => _repo = repo;

        public Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken = default)
        {
            var ok = _repo.Delete(request.Id);
            return Task.FromResult(ok);
        }
    }
}
