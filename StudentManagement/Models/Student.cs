namespace StudentManagement.Models
{
    public class Student
    {
        public int Id { get; set; }         // unique id
        public string Name { get; set; } = default!;
        public string Course { get; set; } = default!;
        public int Marks { get; set; }
    }
}
