namespace StudentManagement.Dtos
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Course { get; set; } = default!;
        public int Marks { get; set; }
    }
}
