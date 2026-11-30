namespace TASHPAV11.Model
{
    public class Teacher : Person  
    {
        public int Id { get; set; }
        public int TId { get; set; }
        public string Expertise { get; set; }
    }

    public class Teacherss : List<Teacher>
    {
        public Teacherss() { }

        public Teacherss(IEnumerable<Teacher> list) : base(list) { }
    }
}
