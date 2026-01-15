using EF_Repository_Pattern.Models;
using EF_Repository_Pattern.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EF_Repository_Pattern.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        IStudentRepository i = new StudentRepository(); //Tight coupling + no DI and IOC
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult GetAllStudents()
        {
            var getall = i.GetAll();
            return View(getall);
        }
        [HttpGet]
        public ActionResult CreateStudents()
        {
            return View();   
        }
        [HttpPost]
        public ActionResult CreateStudents(Students s)
        {
            var x = i.CreateStudent(s);
            if(x>0)
            {
                ViewBag.Message = "Record Saved Successfully";
            }
            return RedirectToAction("GetAllStudents");
        }

        [HttpGet]
        public ActionResult UpdateStudents(int id)
        {
            var student= i.GetById(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }
        [HttpPost]
        public ActionResult UpdateStudents(Students s1)
        {
            if(ModelState.IsValid)
            {
                var y = i.UpdateStudent(s1);
                if (y > 0)
                {
                    TempData["msg"] = "Student Updated Successfully";
                    return RedirectToAction("GetAllStudents");
                }
                TempData["msg"] = "Update Failed";
            }
            return View(s1); 
        }

        [HttpGet]
        public ActionResult DeleteStudent(int id)
        {
            var result = i.DeleteStudent(id);
            if (result > 0)
            {
                TempData["msg"] = "Student Deleted Successfully";
            }
            else
            {
                TempData["msg"] = "Delete Failed";
            }
            return RedirectToAction("GetAllStudents");
        }
    }
}