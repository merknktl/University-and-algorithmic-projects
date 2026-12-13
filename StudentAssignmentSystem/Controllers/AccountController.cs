using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using OgrenciOdevSistemi.Models;

namespace OgrenciOdevSistemi.Controllers
{
    public class AccountController : Controller
    {
        private SchoolContext db = new SchoolContext();

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            if (ModelState.IsValid)
            {
                // Hardcoded Admin Check
                if (username == "admin" && password == "12345")
                {
                    FormsAuthentication.SetAuthCookie(username, false);
                    Session["Role"] = "Admin";
                    Session["UserId"] = 0; // Admin has no DB ID in this simple logic or you can seed it.
                    return RedirectToAction("Index", "Admin");
                }

                // Check Database for Student
                var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password && u.Role == "Student");
                if (user != null)
                {
                    FormsAuthentication.SetAuthCookie(username, false);
                    Session["Role"] = "Student";
                    Session["UserId"] = user.Id;
                    
                    var student = db.Students.FirstOrDefault(s => s.UserId == user.Id);
                    if (student != null)
                    {
                        Session["UserDisplay"] = student.Name + " " + student.Surname;
                    }

                    return RedirectToAction("Index", "Student");
                }
                else
                {
                    ModelState.AddModelError("", "Geçersiz kullanıcı adı veya şifre.");
                }
            }
            return View();
        }

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (db.Users.Any(u => u.Username == model.Username))
                {
                    ModelState.AddModelError("", "Bu kullanıcı adı zaten alınmış.");
                    return View(model);
                }

                // Create User
                User user = new User
                {
                    Username = model.Username,
                    Password = model.Password,
                    Role = "Student"
                };
                db.Users.Add(user);
                db.SaveChanges();

                // Create Student Profile
                Student newStudent = new Student
                {
                    UserId = user.Id,
                    Name = model.Name,
                    Surname = model.Surname,
                    Department = model.Department,
                    PhotoUrl = "default.png" // Placeholder
                };
                db.Students.Add(newStudent);
                db.SaveChanges();

                // Auto Login
                FormsAuthentication.SetAuthCookie(model.Username, false);
                Session["Role"] = "Student";
                Session["UserId"] = user.Id;
                Session["UserDisplay"] = model.Name + " " + model.Surname;

                return RedirectToAction("Index", "Student");
            }
            return View(model);
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
