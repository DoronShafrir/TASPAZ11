using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TASHPAV11.HModel;
using TASHPAV11.Mapping;
using TASHPAV11.Model;

namespace TASHPAV11.Pages.Courses
{
    public class ManageTeachersModel : PageModel
    {
        public CourseWithTeacherList courseList { get; set; } = new CourseWithTeacherList();
        public List<string> views = new List<string> { "display:none", "display:none", "display:none", "display:none", "display:none" };
        int teacherId { get; set; }
        [BindProperty]
        public CourseWithTeacher newTeacher { get; set; } = new CourseWithTeacher();
        public string insertMSG { get; set; }

        public string teacherName { get; set; }
        public void OnGet()
        {
            OnPostRenderTeachers();
        }
        public void OnPostRenderTeachers()
        {
            views = Enumerable.Repeat("display:none", views.Count).ToList();
            views[0] = "display:block";           
            TeacherDB db = new TeacherDB();
            // Select all teachers with their courses
            courseList = db.SelectAllTeachers();
        }
        public void OnPostShowAddTeacher()
        {
            views = Enumerable.Repeat("display:none", views.Count).ToList();
            views[1] = "display:block";
        }
        public void OnPostInsertTeacher()
        {            
            views = Enumerable.Repeat("display:none", views.Count).ToList();
            views[1] = "display:block";
            TeacherDB db = new TeacherDB();
            // Select all teachers with their courses
            if (db.InsertNewTeacher(newTeacher) > 0)
            {
                insertMSG = "Teacher inserted successfully.";
            }
            else
            {
                insertMSG = "Inserting teacher failed.";
            }
        }
    }
}
