using System;
using System.Collections.Generic;
using EnglishCenterManagement.Models;

namespace EnglishCenterManagement.Services
{
    public class StudentService
    {
        public List<Student> Students { get; private set; }

        public StudentService()
        {
            Students = new List<Student>();
        }

        public void SetStudents(List<Student> students)
        {
            Students = students ?? new List<Student>();
        }

        public bool AddStudent(Student student, out string message)
        {
            if (!ValidateStudent(student, out message))
            {
                return false;
            }

            if (GetById(student.Id) != null)
            {
                message = "Ma hoc vien da ton tai.";
                return false;
            }

            Students.Add(student);
            message = "Them hoc vien thanh cong.";
            return true;
        }

        public bool UpdateStudent(Student updatedStudent, out string message)
        {
            if (!ValidateStudent(updatedStudent, out message))
            {
                return false;
            }

            Student existing = GetById(updatedStudent.Id);
            if (existing == null)
            {
                message = "Khong tim thay hoc vien.";
                return false;
            }

            existing.FullName = updatedStudent.FullName;
            existing.Phone = updatedStudent.Phone;
            existing.Email = updatedStudent.Email;
            existing.DateOfBirth = updatedStudent.DateOfBirth;
            existing.AttendanceCount = updatedStudent.AttendanceCount;
            existing.TotalSessions = updatedStudent.TotalSessions;
            message = "Cap nhat hoc vien thanh cong.";
            return true;
        }

        public bool IsValidForCsv(Student student)
        {
            string message;
            return ValidateStudent(student, out message);
        }

        public bool DeleteStudent(string id, out string message)
        {
            Student student = GetById(id);
            if (student == null)
            {
                message = "Khong tim thay hoc vien.";
                return false;
            }

            Students.Remove(student);
            message = "Xoa hoc vien thanh cong.";
            return true;
        }

        public Student GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            for (int i = 0; i < Students.Count; i++)
            {
                if (string.Equals(Students[i].Id, id.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return Students[i];
                }
            }

            return null;
        }

        public List<Student> Search(string keyword)
        {
            List<Student> result = new List<Student>();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return result;
            }

            string value = keyword.Trim();
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].Id.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0
                    || Students[i].FullName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(Students[i]);
                }
            }

            return result;
        }

        public void RemoveCourseFromStudents(string courseId)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                Students[i].CourseIds.Remove(courseId);
            }
        }

        public void DisplayAll()
        {
            DisplayStudents(Students);
        }

        public void DisplayStudents(List<Student> students)
        {
            if (students == null || students.Count == 0)
            {
                Console.WriteLine("Khong co hoc vien nao.");
                return;
            }

            Console.WriteLine("{0,-10} {1,-25} {2,-14} {3,-26} {4,-12} {5,-13} {6,8}",
                "Ma", "Ho ten", "Dien thoai", "Email", "Ngay sinh", "Chuyen can", "Diem");
            Console.WriteLine(new string('-', 116));

            for (int i = 0; i < students.Count; i++)
            {
                students[i].DisplayInfo();
            }
        }

        private bool ValidateStudent(Student student, out string message)
        {
            if (student == null)
            {
                message = "Du lieu hoc vien khong hop le.";
                return false;
            }

            if (!InputHelper.IsValidId(student.Id))
            {
                message = "Ma hoc vien khong hop le.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(student.FullName))
            {
                message = "Ten hoc vien khong duoc de trong.";
                return false;
            }

            if (!InputHelper.IsValidPhone(student.Phone))
            {
                message = "So dien thoai hoc vien khong hop le.";
                return false;
            }

            if (!InputHelper.IsValidEmail(student.Email))
            {
                message = "Email hoc vien khong hop le.";
                return false;
            }

            if (student.DateOfBirth.Date > DateTime.Today)
            {
                message = "Ngay sinh khong duoc lon hon ngay hien tai.";
                return false;
            }

            if (student.AttendanceCount < 0 || student.TotalSessions < 0)
            {
                message = "So buoi hoc khong duoc am.";
                return false;
            }

            if (student.AttendanceCount > student.TotalSessions)
            {
                message = "So buoi co mat khong duoc lon hon tong so buoi.";
                return false;
            }

            message = string.Empty;
            return true;
        }
    }
}
