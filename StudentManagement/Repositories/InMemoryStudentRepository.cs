using System.Collections.Concurrent;
using System.Threading;
using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public class InMemoryStudentRepository : IStudentRepository
    {
        private readonly ConcurrentDictionary<int, Student> _storage = new();
        private int _idCounter = 0;

        public int Add(Student student)
        {
            var id = Interlocked.Increment(ref _idCounter);
            student.Id = id;
            _storage[id] = student;
            return id;
        }

        public bool Update(Student student)
        {
            if (!_storage.ContainsKey(student.Id)) return false;
            _storage[student.Id] = student;
            return true;
        }

        public bool Delete(int id) => _storage.TryRemove(id, out _);

        public IEnumerable<Student> GetAll() => _storage.Values.OrderBy(s => s.Id);
    }
}
