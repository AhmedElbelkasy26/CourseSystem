using CourseSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.; Initial Catalog= CourseSystem;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Enrollment>()
                .HasKey(e => new { e.CourseId, e.StudentId });


            modelBuilder.Entity<Course>()
                .HasData(
               
                    new Course { Id = 1, Title = "Introduction to Programming", Description = "Learn the basics of programming with hands-on coding exercises.", ImgUrl = "1.jpg" },
                    new Course { Id = 2, Title = "Web Development Basics", Description = "A beginner-friendly introduction to building websites.", ImgUrl = "2.jpg" },
                    new Course { Id = 3, Title = "Data Science Fundamentals", Description = "Explore the fundamentals of data science and analysis.", ImgUrl = "3.jpg" },
                    new Course { Id = 4, Title = "Artificial Intelligence", Description = "Understand AI concepts and applications.", ImgUrl = "4.jpg" },
                    new Course { Id = 5, Title = "Machine Learning", Description = "Dive into machine learning algorithms and models.", ImgUrl = "5.jpg" },
                    new Course { Id = 6, Title = "Cloud Computing", Description = "Get started with cloud computing technologies.", ImgUrl = "6.jpg" },
                    new Course { Id = 7, Title = "Database Design", Description = "Design and implement efficient databases.", ImgUrl = "7.jpg" },
                    new Course { Id = 8, Title = "Cybersecurity Essentials", Description = "Learn the essentials of cybersecurity.", ImgUrl = "8.jpg" },
                    new Course { Id = 9, Title = "Mobile App Development", Description = "Create mobile apps for Android and iOS platforms.", ImgUrl = "9.jpg" },
                    new Course { Id = 10, Title = "Game Development", Description = "Discover how to build games from scratch.", ImgUrl = "10.jpg" },
                    new Course { Id = 11, Title = "Digital Marketing", Description = "Master digital marketing strategies and tools.", ImgUrl = "11.jpg" },
                    new Course { Id = 12, Title = "UX/UI Design", Description = "Design intuitive user interfaces and experiences.", ImgUrl = "12.jpg" },
                    new Course { Id = 13, Title = "Business Analytics", Description = "Analyze business data for informed decision-making.", ImgUrl = "13.jpg" },
                    new Course { Id = 14, Title = "Project Management", Description = "Manage projects effectively using modern methodologies.", ImgUrl = "14.jpg" },
                    new Course { Id = 15, Title = "Computer Networks", Description = "Understand how computer networks function.", ImgUrl = "15.jpg" },
                    new Course { Id = 16, Title = "Operating Systems", Description = "Study the core functions of operating systems.", ImgUrl = "16.jpg" },
                    new Course { Id = 17, Title = "Software Testing", Description = "Learn software testing principles and practices.", ImgUrl = "17.jpg" },
                    new Course { Id = 18, Title = "API Design", Description = "Design scalable and efficient APIs.", ImgUrl = "1.jpg" },
                    new Course { Id = 19, Title = "Internet of Things (IoT)", Description = "Get introduced to IoT and its real-world applications.", ImgUrl = "2.jpg" },
                    new Course { Id = 20, Title = "Blockchain Technology", Description = "Explore blockchain technology and smart contracts.", ImgUrl = "3.jpg" },
                    new Course { Id = 21, Title = "Big Data Analysis", Description = "Work with large datasets and big data tools.", ImgUrl = "4.jpg" },
                    new Course { Id = 22, Title = "Ethical Hacking", Description = "Understand ethical hacking and penetration testing.", ImgUrl = "5.jpg" },
                    new Course { Id = 23, Title = "Robotics", Description = "Intro to robotics and automation.", ImgUrl = "6.jpg" },
                    new Course { Id = 24, Title = "Natural Language Processing", Description = "Process and analyze human language with NLP.", ImgUrl = "7.jpg" },
                    new Course { Id = 25, Title = "Full Stack Development", Description = "Build full stack web applications from front to back.", ImgUrl = "8.jpg" }
                

                );
        }



    }

    
}
