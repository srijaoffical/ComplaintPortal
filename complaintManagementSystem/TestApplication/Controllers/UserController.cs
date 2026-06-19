using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TestApplication.Models;

namespace TestApplication.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Login()
        {
            MockDataStore.Initialize();
            ViewBag.KnownUsers = MockDataStore.Users;
            return View(new LoginViewModel { Role = UserRole.Complainant });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            MockDataStore.Initialize();
            ViewBag.KnownUsers = MockDataStore.Users;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = MockDataStore.Users.FirstOrDefault(item =>
                item.Email.ToLower() == model.Email.ToLower() && item.Role == model.Role);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "No mock user exists for this email and role.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());

            return RedirectToAction("Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Register()
        {
            MockDataStore.Initialize();
            PopulateDepartmentOptions();
            return View(new User { Role = UserRole.Complainant, DepartmentId = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user)
        {
            MockDataStore.Initialize();

            if (MockDataStore.Users.Any(item => item.Email.ToLower() == user.Email.ToLower()))
            {
                ModelState.AddModelError("Email", "A mock user with this email already exists.");
            }

            if (!ModelState.IsValid)
            {
                PopulateDepartmentOptions();
                return View(user);
            }

            user.UserId = MockDataStore.NextUserId();
            MockDataStore.Users.Add(user);
            TempData["Message"] = "User registered successfully. You can now log in with this mock account.";

            return RedirectToAction("Login");
        }

        public IActionResult Dashboard()
        {
            MockDataStore.Initialize();
            var currentUser = GetCurrentUser();

            if (currentUser == null)
            {
                return RedirectToAction("Login");
            }

            var visibleComplaints = MockDataStore.Complaints.AsEnumerable();

            if (currentUser.Role == UserRole.Complainant)
            {
                visibleComplaints = visibleComplaints.Where(item => item.RaisedByUserId == currentUser.UserId);
            }
            else if (currentUser.Role == UserRole.Resolver)
            {
                visibleComplaints = visibleComplaints.Where(item => item.DepartmentId == currentUser.DepartmentId);
            }

            var complaints = visibleComplaints.OrderByDescending(item => item.CreatedDate).ToList();
            var model = new DashboardViewModel
            {
                CurrentUser = currentUser,
                Complaints = complaints,
                RegisteredCount = complaints.Count(item => item.Status == ComplaintStatus.Registered),
                InProgressCount = complaints.Count(item => item.Status == ComplaintStatus.InProgress),
                ResolvedCount = complaints.Count(item => item.Status == ComplaintStatus.Resolved),
                ClosedCount = complaints.Count(item => item.Status == ComplaintStatus.Closed)
            };

            return View(model);
        }

        public IActionResult Index()
        {
            MockDataStore.Initialize();
            if (!IsAdmin())
            {
                return RedirectToAction("Dashboard");
            }

            return View(MockDataStore.Users.OrderBy(item => item.Name).ToList());
        }

        public IActionResult Edit(int id)
        {
            MockDataStore.Initialize();
            if (!IsAdmin())
            {
                return RedirectToAction("Dashboard");
            }

            var user = MockDataStore.Users.FirstOrDefault(item => item.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            PopulateDepartmentOptions();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, User user)
        {
            MockDataStore.Initialize();
            if (!IsAdmin())
            {
                return RedirectToAction("Dashboard");
            }

            var existingUser = MockDataStore.Users.FirstOrDefault(item => item.UserId == id);
            if (existingUser == null)
            {
                return NotFound();
            }

            if (MockDataStore.Users.Any(item => item.UserId != id && item.Email.ToLower() == user.Email.ToLower()))
            {
                ModelState.AddModelError("Email", "Another mock user already has this email.");
            }

            if (!ModelState.IsValid)
            {
                PopulateDepartmentOptions();
                return View(user);
            }

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Role = user.Role;
            existingUser.DepartmentId = user.DepartmentId;
            TempData["Message"] = "User updated successfully.";

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            MockDataStore.Initialize();
            if (!IsAdmin())
            {
                return RedirectToAction("Dashboard");
            }

            var user = MockDataStore.Users.FirstOrDefault(item => item.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            MockDataStore.Initialize();
            if (!IsAdmin())
            {
                return RedirectToAction("Dashboard");
            }

            var user = MockDataStore.Users.FirstOrDefault(item => item.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            if (MockDataStore.Complaints.Any(item => item.RaisedByUserId == user.UserId))
            {
                TempData["Message"] = "This user has complaints in the mock store and cannot be deleted.";
                return RedirectToAction("Index");
            }

            MockDataStore.Users.Remove(user);
            TempData["Message"] = "User deleted successfully.";
            return RedirectToAction("Index");
        }

        private User GetCurrentUser()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            return userId.HasValue ? MockDataStore.Users.FirstOrDefault(item => item.UserId == userId.Value) : null;
        }

        private bool IsAdmin()
        {
            var user = GetCurrentUser();
            return user != null && user.Role == UserRole.Admin;
        }

        private void PopulateDepartmentOptions()
        {
            ViewBag.Departments = new SelectList(MockDataStore.Departments, "Key", "Value");
        }
    }
}
