using SchoolManagement.Models;

namespace SchoolManagement.Services
{
    public class ScheduleService : BaseService<Schedule>
    {
        public override void Add(Schedule item)
        {
            list.Add(item);
            Console.WriteLine($"Ders cedveli elave olundu (Id: {item.Id})");
        }

        public override void Remove(int id)
        {
            var schedule = list.FirstOrDefault(s => s.Id == id);

            if (schedule == null)
            {
                Console.WriteLine($"Ders cedveli tapilmadi (Id: {id})");
                return;
            }

            list.Remove(schedule);
            Console.WriteLine($"Ders cedveli silindi (Id: {schedule.Id})");
        }

        public override void GetAll()
        {
            Console.WriteLine("--- Butun ders cedvelleri ---");

            if (list.Count == 0)
            {
                Console.WriteLine("Ders cedveli siyahisi bosdur.");
                return;
            }

            foreach (var schedule in list)
            {
                PrintSchedule(schedule);
            }
        }

        public override void GetById(int id)
        {
            var schedule = list.FirstOrDefault(s => s.Id == id);

            if (schedule == null)
            {
                Console.WriteLine($"Ders cedveli tapilmadi (Id: {id})");
                return;
            }

            PrintSchedule(schedule);
        }

        private void PrintSchedule(Schedule schedule)
        {
            Console.WriteLine($"Schedule Id: {schedule.Id} | Otaq: {schedule.RoomNumber} | Qrup: {schedule.Group.GroupName} | Muellim: {schedule.Teacher.Name} {schedule.Teacher.Surname}");
        }
    }
}
