namespace CourseSystem.Models
{
    public class Course
    {
        public int Id { get; set; }
        public String Title { get; set; } = string.Empty;
        public string ImgUrl { get; set; } = string.Empty;
        public String Description { get; set; } = string.Empty;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
