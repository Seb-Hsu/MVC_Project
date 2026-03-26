using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project.Utilities;

namespace MVC_Project.Controllers
{
    public class UtilityController : Controller
    {
        private TAFESAEnrolmentEntities db = new TAFESAEnrolmentEntities();
        // GET: Utility
        public ActionResult Index()
        {
            var students = db.Students.ToList();
            return View(students);
        }

        //Sort Ascending
        public ActionResult SortAscending()
        {
            var students = db.Students.ToList();
            StudentUtility.InsertionSortAsc(students);
            return View("Index", students);
        }

        //Sort Descending
        public ActionResult SortDescending()
        {
            var students = db.Students.ToList();
            StudentUtility.InsertionSortDesc(students);
            return View("Index", students);
        }

        //Linear search
        public ActionResult LinearSearch(int id)
        {
            var students = db.Students.ToList();
            var result = StudentUtility.LinearSearch(students, id);
            return View("Result", result);
        }

        //Binary Search
        public ActionResult BinarySearch(int id)
        {
            var students = db.Students.ToList();
            StudentUtility.InsertionSortAsc(students); //Ensure the list is sorted
            var result = StudentUtility.BinarySearch(students, id);
            return View("Result", result);
        }
    }
}