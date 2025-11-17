using StudentManagement.CQRS.Interfaces;

namespace StudentManagement.CQRS.Commands
{
    public class DeleteStudentCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
