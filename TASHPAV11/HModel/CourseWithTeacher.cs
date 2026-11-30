using TASHPAV11.Model;

namespace TASHPAV11.HModel
{
    public class CourseWithTeacher
    
    {
        public Person person { get; set; } = new Person();
        public Course course { get; set; } = new Course();
        public Teacher teacher { get; set; } = new Teacher();
    }


    public class CourseWithTeacherList : List<CourseWithTeacher>
    {
        public CourseWithTeacherList() { }
        public CourseWithTeacherList(IEnumerable<CourseWithTeacher> list)
            : base(list) { }
    }
}
