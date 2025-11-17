using StudentManagement.CQRS.Interfaces;

namespace StudentManagement.CQRS.Commands
{
    public class UpdateStudentCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Course { get; set; } = default!;
        public int Marks { get; set; }
    }
}
