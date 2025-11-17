using StudentManagement.CQRS.Interfaces;

namespace StudentManagement.CQRS.Commands
{
    public class AddStudentCommand : IRequest<int>
    {
        public string Name { get; set; } = default!;
        public string Course { get; set; } = default!;
        public int Marks { get; set; }
    }
}
