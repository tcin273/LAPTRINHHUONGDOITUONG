using System;
using System.Collections.Generic;
using EnglishCenterManagement.Models;

namespace EnglishCenterManagement.Services
{
    public class EnrollmentService
    {
        public List<Enrollment> Enrollments { get; private set; }

        public EnrollmentService()
        {
            Enrollments = new List<Enrollment>();
        }

        public void SetEnrollments(List<Enrollment> enrollments)
        {
            Enrollments = enrollments ?? new List<Enrollment>();
        }

        public bool RegisterStudent(string studentId, string courseId, StudentService studentService, CourseService courseService, out string message)
        {
            Student student = studentService == null ? null : studentService.GetById(studentId);
            if (student == null)
            {
                message = "Hoc vien khong ton tai.";
                return false;
            }

            Course course = courseService == null ? null : courseService.GetById(courseId);
            if (course == null)
            {
                message = "Khoa hoc khong ton tai.";
                return false;
            }

            if (course.IsStudentRegistered(student.Id))
            {
                message = "Hoc vien da dang ky khoa hoc nay.";
                return false;
            }

            course.AddStudent(student.Id);
            if (!student.CourseIds.Contains(course.CourseId))
            {
                student.CourseIds.Add(course.CourseId);
            }

            Enrollment enrollment = new Enrollment(GenerateNextId(), student.Id, course.CourseId, DateTime.Today, false);
            Enrollments.Add(enrollment);

            student.ReceiveNotification("Ban da dang ky thanh cong khoa hoc " + course.CourseName + ".");
            message = "Dang ky hoc vien vao khoa hoc thanh cong.";
            return true;
        }

        public void SyncRelations(StudentService studentService, CourseService courseService)
        {
            if (studentService == null || courseService == null)
            {
                return;
            }

            for (int i = 0; i < Enrollments.Count; i++)
            {
                Student student = studentService.GetById(Enrollments[i].StudentId);
                Course course = courseService.GetById(Enrollments[i].CourseId);
                if (student != null && course != null)
                {
                    course.AddStudent(student.Id);
                    if (!student.CourseIds.Contains(course.CourseId))
                    {
                        student.CourseIds.Add(course.CourseId);
                    }
                }
            }

            for (int i = 0; i < courseService.Courses.Count; i++)
            {
                Course course = courseService.Courses[i];
                for (int j = 0; j < course.StudentIds.Count; j++)
                {
                    Student student = studentService.GetById(course.StudentIds[j]);
                    if (student != null && !student.CourseIds.Contains(course.CourseId))
                    {
                        student.CourseIds.Add(course.CourseId);
                    }
                }
            }

            for (int i = 0; i < studentService.Students.Count; i++)
            {
                Student student = studentService.Students[i];
                for (int j = 0; j < student.CourseIds.Count; j++)
                {
                    Course course = courseService.GetById(student.CourseIds[j]);
                    if (course != null)
                    {
                        course.AddStudent(student.Id);
                    }
                }
            }
        }

        public void RemoveByStudent(string studentId)
        {
            for (int i = Enrollments.Count - 1; i >= 0; i--)
            {
                if (string.Equals(Enrollments[i].StudentId, studentId, StringComparison.OrdinalIgnoreCase))
                {
                    Enrollments.RemoveAt(i);
                }
            }
        }

        public void RemoveByCourse(string courseId)
        {
            for (int i = Enrollments.Count - 1; i >= 0; i--)
            {
                if (string.Equals(Enrollments[i].CourseId, courseId, StringComparison.OrdinalIgnoreCase))
                {
                    Enrollments.RemoveAt(i);
                }
            }
        }

        public List<Enrollment> GetByCourseId(string courseId)
        {
            List<Enrollment> result = new List<Enrollment>();
            if (string.IsNullOrWhiteSpace(courseId))
            {
                return result;
            }

            for (int i = 0; i < Enrollments.Count; i++)
            {
                if (string.Equals(Enrollments[i].CourseId, courseId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(Enrollments[i]);
                }
            }

            return result;
        }

        public bool HasByCourseId(string courseId)
        {
            return GetByCourseId(courseId).Count > 0;
        }

        public bool Exists(string studentId, string courseId)
        {
            for (int i = 0; i < Enrollments.Count; i++)
            {
                if (string.Equals(Enrollments[i].StudentId, studentId, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(Enrollments[i].CourseId, courseId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public void DisplayAll()
        {
            if (Enrollments.Count == 0)
            {
                Console.WriteLine("Khong co dang ky nao.");
                return;
            }

            Console.WriteLine("{0,-12} {1,-10} {2,-10} {3,-12} {4,-8}",
                "Ma DK", "Hoc vien", "Khoa", "Ngay DK", "Thanh toan");
            Console.WriteLine(new string('-', 60));

            for (int i = 0; i < Enrollments.Count; i++)
            {
                Enrollments[i].DisplayInfo();
            }
        }

        private string GenerateNextId()
        {
            int index = Enrollments.Count + 1;
            string id;
            bool exists;

            do
            {
                id = "ENR" + index.ToString("000");
                exists = false;
                for (int i = 0; i < Enrollments.Count; i++)
                {
                    if (string.Equals(Enrollments[i].EnrollmentId, id, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        index++;
                        break;
                    }
                }
            }
            while (exists);

            return id;
        }
    }
}
