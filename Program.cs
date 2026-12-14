using SchoolManagement.Models;
using SchoolManagement.Services;


namespace SchoolManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Service obyektleri
            StudentService studentService = new StudentService();
            TeacherService teacherService = new TeacherService();
            GroupService groupService = new GroupService();
            ScheduleService scheduleService = new ScheduleService();

            // Test melumatlari
            Student student1 = new Student(1, "Cingiz", "Aliyev");
            Student student2 = new Student(2, "Leyla", "Mammadova");
            Student student3 = new Student(3, "Murad", "Huseynov");

            Teacher teacher1 = new Teacher(1, "Elchin", "Qasimov");
            Teacher teacher2 = new Teacher(2, "Aysel", "Rzayeva");
            Teacher teacher3 = new Teacher(3, "Kamran", "Ismayilov");

            Group group1 = new Group(1, "CS-101");
            Group group2 = new Group(2, "CS-102");

            // Her qrupa en azi 1 telebe
            group1.Students.Add(student1);
            group1.Students.Add(student2);
            group2.Students.Add(student3);

            Schedule schedule1 = new Schedule(1, 101, group1, teacher1);
            Schedule schedule2 = new Schedule(2, 202, group2, teacher2);

            // 1. Student elave etmek
            Console.WriteLine("=== 1. Student elave etmek ===");
            studentService.Add(student1);
            studentService.Add(student2);
            studentService.Add(student3);

            // 2. Teacher elave etmek
            Console.WriteLine("\n=== 2. Teacher elave etmek ===");
            teacherService.Add(teacher1);
            teacherService.Add(teacher2);
            teacherService.Add(teacher3);

            // 3. Group elave etmek
            Console.WriteLine("\n=== 3. Group elave etmek ===");
            groupService.Add(group1);
            groupService.Add(group2);

            // 4. Schedule elave etmek
            Console.WriteLine("\n=== 4. Schedule elave etmek ===");
            scheduleService.Add(schedule1);
            scheduleService.Add(schedule2);

            // 5. Butun telebeleri gostermek
            Console.WriteLine("\n=== 5. Butun telebeler ===");
            studentService.GetAll();

            // 6. Butun muellimleri gostermek
            Console.WriteLine("\n=== 6. Butun muellimler ===");
            teacherService.GetAll();

            // 7. Butun qruplari ve telebelerini gostermek
            Console.WriteLine("\n=== 7. Butun qruplar ve telebeleri ===");
            groupService.GetAll();

            // 8. Qrupdaki telebe sayini gostermek
            Console.WriteLine("\n=== 8. Qrupdaki telebe sayi ===");
            groupService.GetStudentCountById(1);
            groupService.GetStudentCountById(2);

            // 9. Butun ders cedvellerini gostermek
            Console.WriteLine("\n=== 9. Butun ders cedvelleri ===");
            scheduleService.GetAll();

            // 10. Id ile axtaris
            Console.WriteLine("\n=== 10. Id ile axtaris ===");
            studentService.GetById(2);
            teacherService.GetById(3);
            groupService.GetById(1);
            scheduleService.GetById(2);
            studentService.GetById(99); // movcud olmayan Id

            // 11. Id ile silme emeliyyati
            Console.WriteLine("\n=== 11. Id ile silme ===");
            studentService.Remove(3);
            teacherService.Remove(3);
            scheduleService.Remove(2);
            groupService.Remove(2);
            studentService.Remove(99); // movcud olmayan Id

            Console.WriteLine("\n=== Silmeden sonra ===");
            studentService.GetAll();
            teacherService.GetAll();
            groupService.GetAll();
            scheduleService.GetAll();




        }
    }
}
