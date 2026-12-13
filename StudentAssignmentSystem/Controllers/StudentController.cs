using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OgrenciOdevSistemi.Models;

namespace OgrenciOdevSistemi.Controllers
{
    public class StudentController : Controller
    {
        private SchoolContext db = new SchoolContext();

        // Check if user is Student
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                filterContext.Result = RedirectToAction("Login", "Account");
            }
            base.OnActionExecuting(filterContext);
        }

        // GET: Student/Index
        public ActionResult Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            
            int userId = (int)Session["UserId"];
            var student = db.Students.FirstOrDefault(s => s.UserId == userId);

            if (student == null) return HttpNotFound("Öğrenci profili bulunamadı.");

            var assignments = db.Assignments.Where(a => a.StudentId == student.Id).OrderBy(a => a.Deadline).ToList();
            return View(assignments);
        }

        // POST: Student/UploadAssignment
        [HttpPost]
        public ActionResult UploadAssignment(int assignmentId, HttpPostedFileBase file)
        {
            if (file != null && file.ContentLength > 0)
            {
                var assignment = db.Assignments.Find(assignmentId);
                if (assignment != null)
                {
                    // Basic validation
                    var ext = Path.GetExtension(file.FileName).ToLower();
                    if (ext == ".pdf" || ext == ".png" || ext == ".jpg" || ext == ".jpeg")
                    {
                        string fileName = Guid.NewGuid().ToString() + ext;
                        string path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                        
                        // Ensure directory exists
                        if (!Directory.Exists(Server.MapPath("~/Uploads")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/Uploads"));
                        }

                        file.SaveAs(path);

                        assignment.SubmissionPath = fileName;
                        assignment.IsCompleted = true;
                        db.SaveChanges();
                        
                        TempData["Success"] = "Dosya başarıyla yüklendi.";
                    }
                    else
                    {
                        TempData["Error"] = "Sadece PDF, PNG veya JPG yükleyebilirsiniz.";
                    }
                }
            }
            return RedirectToAction("Index");
        }
    }
}
