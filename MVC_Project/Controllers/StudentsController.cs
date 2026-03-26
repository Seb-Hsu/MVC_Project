using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MVC_Project;

namespace MVC_Project.Controllers
{
    public class StudentsController : Controller
    {
        private TAFESAEnrolmentEntities db = new TAFESAEnrolmentEntities();

        // GET: Students
        public ActionResult Index()
        {
            var students = db.Students.Include(s => s.Person);
            return View(students.ToList());
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //Student student = db.Students.Find(id);
            var student = db.Students
                .Include(s => s.Person)
                .Include(s => s.Enrolments.Select(e => e.Subject))
                .SingleOrDefault(s => s.StudentID == id);

            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // GET: Students/Create
        public ActionResult Create()
        {
            /* ViewBag.PersonID = new SelectList(db.People, "PersonID", "FirstName");
             return View();*/
            var student = new Student
            {
                Person = new Person(), //required for binding
                DateRegistered = DateTime.Now //default to today
            };

            ViewBag.Subjects = new MultiSelectList(db.Subjects, "SubjectID", "SubjectName");
            ViewBag.Semesters = new SelectList(new[] { "Semester 1", "Semester 2" });
            return View(student);
        }

        // POST: Students/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        /*public ActionResult Create([Bind(Include = "StudentID,PersonID,Program,DateRegistered")] Student student)
        
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.PersonID = new SelectList(db.People, "PersonID", "FirstName", student.PersonID);
            return View(student);
        }*/

        public ActionResult Create(Student student, int[] SelectedSubjectIDs, string Semester)
        {
            //if model binding fails, redisplay form
            if (!ModelState.IsValid)
            {
                if (student.Person == null)
                    student.Person = new Person();

                ViewBag.Subjects = new MultiSelectList(db.Subjects, "SubjectID", "SubjectName", SelectedSubjectIDs);
                ViewBag.Semesters = new SelectList(new[] { "Semester 1", "Semester 2" }, Semester);
                return View(student);
            }

            try
            {
                //1. Insert Person First
                db.People.Add(student.Person);

                //2.Create Address object
                var address = new Address
                {
                    PersonID = student.Person.PersonID,
                    StreetNumber = Request["StreetNumber"],
                    StreetName = Request["StreetName"],
                    Suburb = Request["Suburb"],
                    Postcode = Request["Postcode"],
                    State = Request["State"]
                };

                //3. Insert Address
                db.Addresses.Add(address);


                //4. Insert Student
                student.PersonID = student.Person.PersonID;
                db.Students.Add(student);


                //5. Insert Enrolments
                if (SelectedSubjectIDs != null)
                {
                    foreach (var subjectID in SelectedSubjectIDs)
                    {
                        var enrolment = new Enrolment
                        {
                            StudentID = student.StudentID,
                            SubjectID = subjectID,
                            DateEnrolled = DateTime.Now,
                            Semester = Semester
                        };
                        db.Enrolments.Add(enrolment);
                    }

                }

                //6. Save all changes
                db.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (DbEntityValidationException ex)
            {
                var fullErrorMessage = string.Join("; ",
                ex.EntityValidationErrors
                .SelectMany(x => x.ValidationErrors)
                .Select(x => x.PropertyName + ": " + x.ErrorMessage));

                throw new DbEntityValidationException("Validation failed: " + fullErrorMessage, ex);

            }



            /*//If validation fails, ensure Person is not null
            if (student.Person == null)
                student.Person = new Person();

            return View(student);*/
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            /*if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            ViewBag.PersonID = new SelectList(db.People, "PersonID", "FirstName", student.PersonID);
            return View(student);*/

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.Students.Include(s => s.Person).Include(s => s.Enrolments.Select(e => e.Subject)).SingleOrDefault(s => s.StudentID == id);

            if (student == null)
                return HttpNotFound();

            ViewBag.Semesters = new SelectList(new[] { "Semester 1", "Semester 2" });
            return View(student);
        }

        // POST: Students/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        /*public ActionResult Edit([Bind(Include = "StudentID,PersonID,Program,DateRegistered")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.PersonID = new SelectList(db.People, "PersonID", "FirstName", student.PersonID);
            return View(student);
        }*/

        public ActionResult Edit(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);

            //Load existing student including Person
            var existingStudent = db.Students.Include(s => s.Person).SingleOrDefault(s => s.StudentID == student.StudentID);

            if (existingStudent == null)
                return HttpNotFound();

            //Update person fields
            existingStudent.Person.FirstName = student.Person.FirstName;
            existingStudent.Person.LastName = student.Person.LastName;
            existingStudent.Person.PhoneNumber = student.Person.PhoneNumber;

            //Update Address fields
            var address = existingStudent.Person.Addresses.FirstOrDefault();
            if (address != null)
            {
                address.StreetNumber = Request["StreetNumber"];
                address.StreetName = Request["StreetName"];
                address.Suburb = Request["Suburb"];
                address.Postcode = Request["Postcode"];
                address.State = Request["State"];
            }

            //Update Student fields
            existingStudent.Program = student.Program;
            existingStudent.DateRegistered = student.DateRegistered;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // POST: Students/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            /*Student student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");*/

            var student = db.Students.Include(s => s.Enrolments).Include(s => s.Person.Addresses).SingleOrDefault(s => s.StudentID == id);

            if (student == null)
                return HttpNotFound();

            //Delete Enrolments
            foreach (var entolment in student.Enrolments.ToList())
            {
                db.Enrolments.Remove(entolment);
            }
            ;

            //Delete Address

            var address = student.Person.Addresses.FirstOrDefault();
            if (address != null)
            {
                db.Addresses.Remove(address);
            }
            ;

            //Delete person
            db.People.Remove(student.Person);

            //Delete student
            db.Students.Remove(student);

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
