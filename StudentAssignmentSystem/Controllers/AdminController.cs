using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using OgrenciOdevSistemi.Models;

namespace OgrenciOdevSistemi.Controllers
{
    public class AdminController : Controller
    {
        private SchoolContext db = new SchoolContext();

        // Check if user is Admin
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                filterContext.Result = RedirectToAction("Login", "Account");
            }
            base.OnActionExecuting(filterContext);
        }

        // GET: Admin/Index
        public ActionResult Index()
        {
            // List all students
            var students = db.Students.ToList();
            return View(students);
        }

        // GET: Admin/CreateAssignment
        public ActionResult CreateAssignment(int studentId)
        {
            var student = db.Students.Find(studentId);
            if (student == null) return HttpNotFound();

            ViewBag.StudentName = student.Name + " " + student.Surname;
            ViewBag.StudentId = studentId;
            return View();
        }

        // POST: Admin/CreateAssignment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateAssignment(Assignment assignment)
        {
            if (ModelState.IsValid)
            {
                assignment.SubmissionPath = ""; // Info: initially empty
                assignment.IsCompleted = false;
                
                db.Assignments.Add(assignment);
                db.SaveChanges();
                
                TempData["Success"] = "Atama başarıyla yapıldı.";
                return RedirectToAction("Index");
            }

            // Return with same data if error
             var student = db.Students.Find(assignment.StudentId);
             ViewBag.StudentName = student.Name + " " + student.Surname;
             ViewBag.StudentId = assignment.StudentId;

            return View(assignment);
        }

        // GET: Admin/Assignments
        public ActionResult Assignments()
        {
            var assignments = db.Assignments.Include(a => a.Student).OrderByDescending(a => a.Deadline).ToList();
            return View(assignments);
        }

        // GET: Admin/EditAssignment
        public ActionResult EditAssignment(int id)
        {
            var assignment = db.Assignments.Find(id);
            if (assignment == null) return HttpNotFound();
            
            return View(assignment);
        }

        // POST: Admin/EditAssignment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditAssignment(Assignment assignment)
        {
            if (ModelState.IsValid)
            {
                db.Entry(assignment).State = EntityState.Modified;
                
                // Keep the fields that shouldn't change if they are null in the form (though they are required in model, better safe)
                // In a real app we might use a ViewModel or attach/modify specific properties.
                // However, since we bind the whole model, we assume all required fields are present.
                // One thing to note: SubmissionPath and IsCompleted might get overwritten if not in form.
                // Let's ensure we don't lose student association or submission data if we hide them.
                // Actually, EntityState.Modified updates ALL columns. 
                // We should probably fetch the existing, update properties, and save.
                
                var existing = db.Assignments.Find(assignment.Id);
                existing.Title = assignment.Title;
                existing.Content = assignment.Content;
                existing.Deadline = assignment.Deadline;
                existing.Type = assignment.Type;
                
                db.SaveChanges();
                
                TempData["Success"] = "Ödev başarıyla güncellendi.";
                return RedirectToAction("Assignments");
            }
            return View(assignment);
        }

        public ActionResult DeleteAssignment(int id)
        {
             var assignment = db.Assignments.Find(id);
             if (assignment != null)
             {
                 db.Assignments.Remove(assignment);
                 db.SaveChanges();
                 TempData["Success"] = "Ödev silindi.";
             }
             return RedirectToAction("Assignments");
        }
    }
}
