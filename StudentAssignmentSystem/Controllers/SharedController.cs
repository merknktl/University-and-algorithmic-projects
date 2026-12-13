using System.Linq;
using System.Web.Mvc;
using OgrenciOdevSistemi.Models;

namespace OgrenciOdevSistemi.Controllers
{
    public class SharedController : Controller
    {
        private SchoolContext db = new SchoolContext();

        [ChildActionOnly]
        public ActionResult SideMenu()
        {
            var model = new SideMenuViewModel();

            if (Session["Role"] != null && Session["Role"].ToString() == "Student")
            {
                int userId = (int)Session["UserId"];
                var student = db.Students.FirstOrDefault(s => s.UserId == userId);
                
                if (student != null)
                {
                    // Count incomplete assignments by type
                    var assignments = db.Assignments.Where(a => a.StudentId == student.Id && !a.IsCompleted).ToList();
                    
                    model.HomeworkCount = assignments.Count(a => a.Type == "Odev");
                    model.ProjectCount = assignments.Count(a => a.Type == "Proje");
                    model.ExamCount = assignments.Count(a => a.Type == "Sinav");
                }
            }

            return PartialView("_SideMenu", model);
        }
    }
}
