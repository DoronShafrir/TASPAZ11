using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TASHPAV11.Mapping;
using TASHPAV11.HModel;


namespace TASHPAV11.Pages.Courses
{
    public class ManageMarksModel : PageModel
    {

        
        [BindProperty]
        public CourseWithPersonList courseList { get; set; } = new CourseWithPersonList();
        public List<string> views = new List<string>{"display:none", "display:none", "display:none", "display:none", "display:none" };
        int teacherId { get; set; }
                    
        public string teacherName { get; set; }
        public void OnGet()
        {
            
            OnPostRenderCourses();
        }
        public void OnPostRenderCourses()
        {
            views = Enumerable.Repeat("display:none", views.Count).ToList();
            views[0] = "display:block";
            teacherName = (HttpContext.Session.GetString("Username")).ToString();
            teacherId = int.Parse((HttpContext.Session.GetString("PersonId")).ToString());
            MarksDB db = new MarksDB();
            // Select all by teacherId, if courseId is 0, it will select all courses for that teacher
            courseList = db.SelectAllByTeacher(teacherId, 0);
        }
        
        public void OnPostShowCourseByTeacher()
        {
            views = Enumerable.Repeat("display:none", views.Count).ToList();
            views[1] = "display:block";
    
            teacherName = (HttpContext.Session.GetString("Username")).ToString();
            teacherId = int.Parse( (HttpContext.Session.GetString("PersonId")).ToString());

            MarksDB db = new MarksDB();
            // Select all by teacherId, if courseId is 0, it will select all courses for that teacher
            courseList = db.SelectAllByTeacher(teacherId, 0);
        }
        public void OnPostRenderStudentsBycourse(int CourseToShow)
        {
            views = Enumerable.Repeat("display:none", views.Count).ToList();
            views[2] = "display:block";
            teacherName = (HttpContext.Session.GetString("Username")).ToString();
            int teacherId = int.Parse((HttpContext.Session.GetString("PersonId")).ToString());
            MarksDB db = new MarksDB();
            // Select Sudent by teacherId and courseId 
            courseList = db.SelectStudentsByCourse(teacherId, CourseToShow);
        }
        public void OnPostShowCourseByTeacherToChamgeMarks()
        {
            views = Enumerable.Repeat("display:none", views.Count).ToList();
            views[3] = "display:block";
            teacherName = (HttpContext.Session.GetString("Username")).ToString();
            teacherId = int.Parse((HttpContext.Session.GetString("PersonId")).ToString());

            MarksDB db = new MarksDB();
            // Select all by teacherId, if courseId is 0, it will select all courses for that teacher
            courseList = db.SelectAllByTeacher(teacherId, 0);
        }

        public void OnPostRenderStudentsBycourseChangeMarks(int CourseToShow)
        {
            views = Enumerable.Repeat("display:none", views.Count).ToList();
            views[4] = "display:block";
            teacherName = (HttpContext.Session.GetString("Username")).ToString();
            int teacherId = int.Parse((HttpContext.Session.GetString("PersonId")).ToString());
            MarksDB db = new MarksDB();
            // Select Sudent by teacherId and courseId 
            courseList = db.SelectStudentsByCourse(teacherId, CourseToShow);
        }
        public IActionResult OnPostChangeMarks(int StudentId, int CourseToShow,  int NewMarks)
        {
            views = Enumerable.Repeat("display:none", views.Count).ToList();
            views[4] = "display:block";
            MarksDB db = new MarksDB();
            // Update the marks for the student in the course
            db.UpdateStudentMarks(StudentId, CourseToShow, NewMarks);
            // Refresh the list of students after updating marks
            int teacherId = int.Parse((HttpContext.Session.GetString("PersonId")).ToString());
            courseList = db.SelectStudentsByCourse(teacherId, CourseToShow);
            return Page();

        }
    }
}
