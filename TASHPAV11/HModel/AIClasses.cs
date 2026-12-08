namespace TASHPAV11.HModel
{
    public class AITeacher
    {
        public int TeacherId { get; set; }
        public string Expertise { get; set; } = "";
    }

    public class AICourse
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
        public string CourseDescription { get; set; } = "";
        
    }
    public class AIAssignment
    {
        public int TeacherId { get; set; }
        public int CourseId { get; set; }
        public int MatchScore { get; set; }
        public string Reason { get; set; } = "";
    }
    public class AIAssignmentResult
    {
        public List<AIAssignment> Assignments { get; set; } = new();
        public List<int> UnassignedCourseIds { get; set; } = new();
    }
    
      
}
