namespace SchoolManagement.Models
{
    public class Schedule : BaseEntity
    {
        public int RoomNumber { get; set; }
        public Group Group { get; set; }
        public Teacher Teacher { get; set; }

        public Schedule(int id, int roomNumber, Group group, Teacher teacher)
        {
            Id = id;
            RoomNumber = roomNumber;
            Group = group;
            Teacher = teacher;
        }
    }
}
