using System;
using System.Collections.Generic;
using EnglishCenterManagement.Models;

namespace EnglishCenterManagement.Services
{
    public class CourseService
    {
        public List<Course> Courses { get; private set; }

        public CourseService()
        {
            Courses = new List<Course>();
        }

        public void SetCourses(List<Course> courses)
        {
            Courses = courses ?? new List<Course>();
        }

        public bool AddCourse(Course course, TeacherService teacherService, out string message)
        {
            if (!ValidateCourse(course, teacherService, out message))
            {
                return false;
            }

            if (GetById(course.CourseId) != null)
            {
                message = "Ma khoa hoc da ton tai.";
                return false;
            }

            Courses.Add(course);
            message = "Them khoa hoc thanh cong.";
            return true;
        }

        public bool UpdateCourse(Course updatedCourse, TeacherService teacherService, out string message)
        {
            if (!ValidateCourse(updatedCourse, teacherService, out message))
            {
                return false;
            }

            Course existing = GetById(updatedCourse.CourseId);
            if (existing == null)
            {
                message = "Khong tim thay khoa hoc.";
                return false;
            }

            existing.CourseName = updatedCourse.CourseName;
            existing.Fee = updatedCourse.Fee;
            existing.Duration = updatedCourse.Duration;
            existing.TeacherId = updatedCourse.TeacherId;
            message = "Cap nhat khoa hoc thanh cong.";
            return true;
        }

        public bool DeleteCourse(string courseId, out string message)
        {
            Course course = GetById(courseId);
            if (course == null)
            {
                message = "Khong tim thay khoa hoc.";
                return false;
            }

            Courses.Remove(course);
            message = "Xoa khoa hoc thanh cong.";
            return true;
        }

        public Course GetById(string courseId)
        {
            if (string.IsNullOrWhiteSpace(courseId))
            {
                return null;
            }

            for (int i = 0; i < Courses.Count; i++)
            {
                if (string.Equals(Courses[i].CourseId, courseId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return Courses[i];
                }
            }

            return null;
        }

        public bool IsValidForCsv(Course course, TeacherService teacherService)
        {
            string message;
            return ValidateCourse(course, teacherService, out message);
        }

        public List<Course> GetByTeacherId(string teacherId)
        {
            List<Course> result = new List<Course>();
            if (string.IsNullOrWhiteSpace(teacherId))
            {
                return result;
            }

            for (int i = 0; i < Courses.Count; i++)
            {
                if (string.Equals(Courses[i].TeacherId, teacherId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(Courses[i]);
                }
            }

            return result;
        }

        public List<Course> Search(string keyword)
        {
            List<Course> result = new List<Course>();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return result;
            }

            string value = keyword.Trim();
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0
                    || Courses[i].CourseName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(Courses[i]);
                }
            }

            return result;
        }

        public void RemoveStudentFromAllCourses(string studentId)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                Courses[i].RemoveStudent(studentId);
            }
        }

        public void DisplayAll()
        {
            DisplayCourses(Courses);
        }

        public void DisplayCourses(List<Course> courses)
        {
            if (courses == null || courses.Count == 0)
            {
                Console.WriteLine("Khong co khoa hoc nao.");
                return;
            }

            Console.WriteLine("{0,-10} {1,-28} {2,12} {3,-15} {4,-10} {5,8}",
                "Ma", "Ten khoa hoc", "Hoc phi", "Thoi luong", "GV", "Hoc vien");
            Console.WriteLine(new string('-', 90));

            for (int i = 0; i < courses.Count; i++)
            {
                courses[i].DisplayInfo();
            }
        }

        public List<Course> GetMostPopularCourses()
        {
            List<Course> result = new List<Course>();
            int maxCount = -1;

            for (int i = 0; i < Courses.Count; i++)
            {
                int count = Courses[i].StudentIds.Count;
                if (count > maxCount)
                {
                    result.Clear();
                    result.Add(Courses[i]);
                    maxCount = count;
                }
                else if (count == maxCount)
                {
                    result.Add(Courses[i]);
                }
            }

            return result;
        }

        private bool ValidateCourse(Course course, TeacherService teacherService, out string message)
        {
            if (course == null)
            {
                message = "Du lieu khoa hoc khong hop le.";
                return false;
            }

            if (!InputHelper.IsValidId(course.CourseId))
            {
                message = "Ma khoa hoc khong hop le.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(course.CourseName))
            {
                message = "Ten khoa hoc khong duoc de trong.";
                return false;
            }

            if (course.Fee < 0)
            {
                message = "Hoc phi khong duoc am.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(course.Duration))
            {
                message = "Thoi luong khong duoc de trong.";
                return false;
            }

            if (!InputHelper.IsValidId(course.TeacherId))
            {
                message = "Ma giao vien phu trach khong hop le.";
                return false;
            }

            if (teacherService == null || teacherService.GetById(course.TeacherId) == null)
            {
                message = "Giao vien phu trach khong ton tai.";
                return false;
            }

            message = string.Empty;
            return true;
        }
    }
}
