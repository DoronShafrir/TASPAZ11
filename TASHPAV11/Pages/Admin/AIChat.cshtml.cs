using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.SemanticKernel.Services;
using System.Configuration;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using TASHPAV11.HModel;
using TASHPAV11.Mapping;
using TASHPAV11.Model;

namespace TASHPAV11.Pages.Admin
{
    public class AIChatModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public AIChatModel(IConfiguration configuration, AIService aiService)
        {
            _configuration = configuration;
            _aiService = aiService;
        }
        private readonly AIService _aiService;
        internal object AISuggestAssignmen;

        
        [BindProperty]
        public string Question { get; set; } = "";

        public string Answer { get; set; } = "";
        public AIAssignmentResult? RAnswer { get; set; }
        public object AISuggestAssignment { get; internal set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Question))
            {
                ModelState.AddModelError(
                    nameof(Question), "Please enter a question.");

                return Page();
            }

            Answer = await _aiService.AskAsync(Question);

            return Page();
        }
        public async Task<IActionResult> OnPostAISuggestAssignmentAsync()
        {
            List<AITeacher> teachers = new List<AITeacher>();
            List<AICourse> courses = new List<AICourse>();
            CoursesDB db = new CoursesDB();
            teachers = db.GetAITeachers();
            courses = db.GetAICourses();
            CoursesDB dbI = new CoursesDB(_configuration);
            RAnswer = await dbI.AssignTeachersAsync(teachers, courses);
            return Page();
        }
    }

}

