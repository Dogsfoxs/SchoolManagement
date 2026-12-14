using SchoolManagement.Models;

namespace SchoolManagement.Services
{
    public class GroupService : BaseService<Group>
    {
        public override void Add(Group item)
        {
            list.Add(item);
            Console.WriteLine($"Qrup elave olundu: {item.GroupName}");
        }

        public override void Remove(int id)
        {
            var group = list.FirstOrDefault(g => g.Id == id);

            if (group == null)
            {
                Console.WriteLine($"Qrup tapilmadi (Id: {id})");
                return;
            }

            list.Remove(group);
            Console.WriteLine($"Qrup silindi: {group.GroupName}");
        }

        public override void GetAll()
        {
            Console.WriteLine("--- Butun qruplar ---");

            if (list.Count == 0)
            {
                Console.WriteLine("Qrup siyahisi bosdur.");
                return;
            }

            foreach (var group in list)
            {
                Console.WriteLine($"Id: {group.Id} | Qrup: {group.GroupName}");

                if (group.Students.Count == 0)
                {
                    Console.WriteLine("   (Bu qrupda telebe yoxdur)");
                }

                foreach (var student in group.Students)
                {
                    Console.WriteLine($"   - {student.Name} {student.Surname}");
                }
            }
        }

        public override void GetById(int id)
        {
            var group = list.FirstOrDefault(g => g.Id == id);

            if (group == null)
            {
                Console.WriteLine($"Qrup tapilmadi (Id: {id})");
                return;
            }

            Console.WriteLine($"Id: {group.Id} | Qrup: {group.GroupName}");

            foreach (var student in group.Students)
            {
                Console.WriteLine($"   - {student.Name} {student.Surname}");
            }
        }

        public void GetStudentCountById(int id)
        {
            var group = list.FirstOrDefault(g => g.Id == id);

            if (group == null)
            {
                Console.WriteLine($"Qrup tapilmadi (Id: {id})");
                return;
            }

            Console.WriteLine($"{group.GroupName} qrupunda telebe sayi: {group.Students.Count}");
        }
    }
}
