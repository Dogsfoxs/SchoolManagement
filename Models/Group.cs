namespace SchoolManagement.Models
{
    public class Group : BaseEntity
    {
        public string GroupName { get; set; }
        public List<Student> Students { get; set; }

        public Group(int id, string groupName)
        {
            Id = id;
            GroupName = groupName;
            Students = new List<Student>();
        }
    }
}
