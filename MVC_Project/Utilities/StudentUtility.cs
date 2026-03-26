using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_Project.Utilities
{
    public class StudentUtility
    {
        //Lineaar Search
        public static Student LinearSearch(List<Student> students, int id)
        {
            try
            {
                if (students == null)
                    throw new ArgumentNullException(nameof(students), "The student list cannot be null.");
                //iterate directly over each student object
                foreach (var student in students)
                {
                    if (student.StudentID == id)
                    {
                        //Found the student, return it
                        return student;
                    }
                }
                //if no mathch found, return null
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred during the linear search operation.", ex);
            }
        }
        //Binary Search
        public static Student BinarySearch(List<Student> students, int id)
        {
            try
            {
                if (students == null)
                    throw new ArgumentNullException(nameof(students), "The student list cannot be null.");

                int left = 0, right = students.Count - 1;

                while (left <= right)
                {
                    int mid = (left + right) / 2;
                    if (students[mid].StudentID == id)
                    {
                        //Found the student, return it
                        return students[mid];
                    }
                    else if (students[mid].StudentID < id)
                    {
                        //search the right half
                        left = mid + 1;
                    }
                    else
                    {
                        //search the left half
                        right = mid - 1;
                    }
                }
                //If not found, return null
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred during binary search.", ex);
            }
        }

        public static void InsertionSortAsc(List<Student> students)
        {
            for (int i = 1; i < students.Count; i++)
            {
                Student key = students[i];
                int j = i - 1;

                //move elements greater than key.StudentID one position ahead
                while (j >= 0 && students[j].StudentID > key.StudentID)
                {
                    students[j + 1] = students[j];
                    j--;
                }
                students[j + 1] = key;
            }
        }

        public static void InsertionSortDesc(List<Student> students)
        {
            for (int i = 1; i < students.Count; i++)
            {
                Student key = students[i];
                int j = i - 1;

                while (j >= 0 && students[j].StudentID < key.StudentID)
                {
                    students[j + 1] = students[j];
                    j--;
                }
                students[j + 1] = key;
            }
        }
    }
}