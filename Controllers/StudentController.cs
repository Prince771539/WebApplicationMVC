using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationMVC.dbContext;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class StudentController : Controller
    {
        StudentDB DB = new StudentDB();
        // GET: Student
        [HttpGet]
        public ActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddStudent(Student s1)
        {
            if (ModelState.IsValid)
            {
                DB.insert(s1);
                Response.Write("Inserted...");
            }
            return View();
        }
    }
}