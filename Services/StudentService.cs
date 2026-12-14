using SchoolManagement.Models;

namespace SchoolManagement.Services
{
    public class StudentService : BaseService<Student>
    {
        public override void Add(Student item)
        {
            list.Add(item);
            Console.WriteLine($"Telebe elave olundu: {item.Name} {item.Surname}");
        }

        public override void Remove(int id)
        {
            var student = list.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                Console.WriteLine($"Telebe tapilmadi (Id: {id})");
                return;
            }

            list.Remove(student);
            Console.WriteLine($"Telebe silindi: {student.Name} {student.Surname}");
        }

        public override void GetAll()
        {
            Console.WriteLine("--- Butun telebeler ---");

            if (list.Count == 0)
            {
                Console.WriteLine("Telebe siyahisi bosdur.");
                return;
            }

            foreach (var student in list)
            {
                Console.WriteLine($"Id: {student.Id} | {student.Name} {student.Surname}");
            }
        }

        public override void GetById(int id)
        {
            var student = list.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                Console.WriteLine($"Telebe tapilmadi (Id: {id})");
                return;
            }

            Console.WriteLine($"Id: {student.Id} | {student.Name} {student.Surname}");
        }
    }
}
