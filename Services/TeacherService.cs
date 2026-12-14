using SchoolManagement.Models;

namespace SchoolManagement.Services
{
    public class TeacherService : BaseService<Teacher>
    {
        public override void Add(Teacher item)
        {
            list.Add(item);
            Console.WriteLine($"Muellim elave olundu: {item.Name} {item.Surname}");
        }

        public override void Remove(int id)
        {
            var teacher = list.FirstOrDefault(t => t.Id == id);

            if (teacher == null)
            {
                Console.WriteLine($"Muellim tapilmadi (Id: {id})");
                return;
            }

            list.Remove(teacher);
            Console.WriteLine($"Muellim silindi: {teacher.Name} {teacher.Surname}");
        }

        public override void GetAll()
        {
            Console.WriteLine("--- Butun muellimler ---");

            if (list.Count == 0)
            {
                Console.WriteLine("Muellim siyahisi bosdur.");
                return;
            }

            foreach (var teacher in list)
            {
                Console.WriteLine($"Id: {teacher.Id} | {teacher.Name} {teacher.Surname}");
            }
        }

        public override void GetById(int id)
        {
            var teacher = list.FirstOrDefault(t => t.Id == id);

            if (teacher == null)
            {
                Console.WriteLine($"Muellim tapilmadi (Id: {id})");
                return;
            }

            Console.WriteLine($"Id: {teacher.Id} | {teacher.Name} {teacher.Surname}");
        }
    }
}
