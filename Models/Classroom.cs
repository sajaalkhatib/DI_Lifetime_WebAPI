namespace DI_Lifetime_WebAPI.Models
{
    public class Student
    {
        public string Name { get; set; }
    }

    public class Classroom
    {
        public List<Student> Students { get; set; } = new List<Student>();
    }
}
