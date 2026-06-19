using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TestApplication.Models;

namespace TestApplication.Controllers
{
    public class ComplaintController : Controller
    {
        private readonly ComplaintWorkflowService _workflowService;

        public ComplaintController(ComplaintWorkflowService workflowService)
        {
            _workflowService = workflowService;
        }

        public IActionResult Index()
        {
            MockDataStore.Initialize();
            var currentUser = GetCurrentUser();
            if (currentUser == null)
            {
                return RedirectToAction("Login", "User");
            }

            var complaints = MockDataStore.Complaints.AsEnumerable();
            if (currentUser.Role == UserRole.Complainant)
            {
                complaints = complaints.Where(item => item.RaisedByUserId == currentUser.UserId);
            }
            else if (currentUser.Role == UserRole.Resolver)
            {
                complaints = complaints.Where(item => item.DepartmentId == currentUser.DepartmentId);
            }

            return View(complaints.OrderByDescending(item => item.CreatedDate).ToList());
        }

        public IActionResult Details(int id)
        {
            MockDataStore.Initialize();
            var complaint = MockDataStore.Complaints.FirstOrDefault(item => item.ComplaintId == id);
            if (complaint == null)
            {
                return NotFound();
            }

            if (!CanViewComplaint(complaint))
            {
                return RedirectToAction("Dashboard", "User");
            }

            return View(complaint);
        }

        public IActionResult Create()
        {
            MockDataStore.Initialize();
            if (GetCurrentUser() == null)
            {
                return RedirectToAction("Login", "User");
            }

            PopulateLookupOptions();
            return View(new Complaint
            {
                CreatedDate = DateTime.Today,
                Status = ComplaintStatus.Registered,
                DepartmentId = 1,
                CategoryId = 1
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Complaint complaint)
        {
            MockDataStore.Initialize();
            var currentUser = GetCurrentUser();
            if (currentUser == null)
            {
                return RedirectToAction("Login", "User");
            }

            ModelState.Remove("Status");
            ModelState.Remove("CreatedDate");
            ModelState.Remove("RaisedByUserId");

            if (!ModelState.IsValid)
            {
                PopulateLookupOptions();
                return View(complaint);
            }

            complaint.ComplaintId = MockDataStore.NextComplaintId();
            complaint.Status = ComplaintStatus.Registered;
            complaint.CreatedDate = DateTime.Today;
            complaint.RaisedByUserId = currentUser.UserId;

            MockDataStore.Complaints.Add(complaint);
            TempData["Message"] = "Complaint registered successfully.";

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            MockDataStore.Initialize();
            var complaint = MockDataStore.Complaints.FirstOrDefault(item => item.ComplaintId == id);
            if (complaint == null)
            {
                return NotFound();
            }

            if (!CanEditComplaint(complaint))
            {
                return RedirectToAction("Index");
            }

            PopulateLookupOptions();
            return View(complaint);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Complaint complaint)
        {
            MockDataStore.Initialize();
            var existingComplaint = MockDataStore.Complaints.FirstOrDefault(item => item.ComplaintId == id);
            if (existingComplaint == null)
            {
                return NotFound();
            }

            if (!CanEditComplaint(existingComplaint))
            {
                return RedirectToAction("Index");
            }

            complaint.ComplaintId = id;
            complaint.CreatedDate = existingComplaint.CreatedDate;
            complaint.RaisedByUserId = existingComplaint.RaisedByUserId;

            if (!_workflowService.CanTransition(existingComplaint.Status, complaint.Status))
            {
                ModelState.AddModelError("Status", "This status change is not allowed by the mock workflow.");
            }

            if (!ModelState.IsValid)
            {
                PopulateLookupOptions();
                return View(complaint);
            }

            existingComplaint.Title = complaint.Title;
            existingComplaint.Description = complaint.Description;
            existingComplaint.CategoryId = complaint.CategoryId;
            existingComplaint.DepartmentId = complaint.DepartmentId;
            existingComplaint.Status = complaint.Status;
            TempData["Message"] = "Complaint updated successfully.";

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            MockDataStore.Initialize();
            var complaint = MockDataStore.Complaints.FirstOrDefault(item => item.ComplaintId == id);
            if (complaint == null)
            {
                return NotFound();
            }

            if (!CanDeleteComplaint(complaint))
            {
                return RedirectToAction("Index");
            }

            return View(complaint);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            MockDataStore.Initialize();
            var complaint = MockDataStore.Complaints.FirstOrDefault(item => item.ComplaintId == id);
            if (complaint == null)
            {
                return NotFound();
            }

            if (!CanDeleteComplaint(complaint))
            {
                return RedirectToAction("Index");
            }

            MockDataStore.Complaints.Remove(complaint);
            TempData["Message"] = "Complaint removed from the mock store.";
            return RedirectToAction("Index");
        }

        private User GetCurrentUser()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            return userId.HasValue ? MockDataStore.Users.FirstOrDefault(item => item.UserId == userId.Value) : null;
        }

        private bool CanViewComplaint(Complaint complaint)
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                return false;
            }

            return user.Role == UserRole.Admin ||
                   (user.Role == UserRole.Resolver && complaint.DepartmentId == user.DepartmentId) ||
                   complaint.RaisedByUserId == user.UserId;
        }

        private bool CanEditComplaint(Complaint complaint)
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                return false;
            }

            return user.Role == UserRole.Admin ||
                   (user.Role == UserRole.Resolver && complaint.DepartmentId == user.DepartmentId) ||
                   (user.Role == UserRole.Complainant && complaint.RaisedByUserId == user.UserId && complaint.Status == ComplaintStatus.Registered);
        }

        private bool CanDeleteComplaint(Complaint complaint)
        {
            var user = GetCurrentUser();
            return user != null && (user.Role == UserRole.Admin ||
                   (user.Role == UserRole.Complainant && complaint.RaisedByUserId == user.UserId && complaint.Status == ComplaintStatus.Registered));
        }

        private void PopulateLookupOptions()
        {
            ViewBag.Departments = new SelectList(MockDataStore.Departments, "Key", "Value");
            ViewBag.Categories = new SelectList(MockDataStore.Categories, "Key", "Value");
        }
    }
}
