namespace task
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region debartment
            public Department()
            {
                this.Students = new HashSet<Student>();
            }

    public int DepartmentId { get; set; }
        public string Name { get; set; }
        public string OfficeLocation { get; set; }
        public Nullable<int> HeadOfDepartmentId { get; set; }

        public virtual ICollection<Student> Students { get; set; }
    }
    #endregion

    #region student
    public partial class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; 
        public string Email { get; set; }
        public string Phone { get; set; }
        public System.DateTime BirthDate { get; set; }
        public string Address { get; set; }
        public int DepartmentId { get; set; }

        public virtual Department Department { get; set; }
    }

    #endregion

    #region instructore
    public partial class Instructor
    {
        public Instructor()
        {
            this.CourseSchedules = new HashSet<CourseSchedule>();
        }

        public int InstructorId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public System.DateTime HireDate { get; set; }
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }
        public virtual ICollection<CourseSchedule> CourseSchedules { get; set; }
    }

    #endregion
    #region course

    public partial class Course
    {
        public Course()
        {
            this.Enrollments = new HashSet<Enrollment>();
            this.Assignments = new HashSet<Assignment>();
            this.Exams = new HashSet<Exam>();
            this.CourseSchedules = new HashSet<CourseSchedule>();
        }

        public int CourseId { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }
        public int DepartmentId { get; set; }

       
        public virtual Department Department { get; set; }
        public virtual ICollection<Enrollment> Enrollments { get; set; }
        public virtual ICollection<Assignment> Assignments { get; set; }
        #endregion
    }
    }
}
