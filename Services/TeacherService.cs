using System;
using System.Collections.Generic;
using EnglishCenterManagement.Models;

namespace EnglishCenterManagement.Services
{
    public class TeacherService
    {
        public List<Teacher> Teachers { get; private set; }

        public TeacherService()
        {
            Teachers = new List<Teacher>();
        }

        public void SetTeachers(List<Teacher> teachers)
        {
            Teachers = teachers ?? new List<Teacher>();
        }

        public bool AddTeacher(Teacher teacher, out string message)
        {
            if (!ValidateTeacher(teacher, out message))
            {
                return false;
            }

            if (GetById(teacher.Id) != null)
            {
                message = "Ma giao vien da ton tai.";
                return false;
            }

            Teachers.Add(teacher);
            message = "Them giao vien thanh cong.";
            return true;
        }

        public bool UpdateTeacher(Teacher updatedTeacher, out string message)
        {
            if (!ValidateTeacher(updatedTeacher, out message))
            {
                return false;
            }

            Teacher existing = GetById(updatedTeacher.Id);
            if (existing == null)
            {
                message = "Khong tim thay giao vien.";
                return false;
            }

            existing.FullName = updatedTeacher.FullName;
            existing.Phone = updatedTeacher.Phone;
            existing.Email = updatedTeacher.Email;
            existing.Specialization = updatedTeacher.Specialization;
            existing.SalaryPerSession = updatedTeacher.SalaryPerSession;
            existing.TotalTeachingSessions = updatedTeacher.TotalTeachingSessions;
            message = "Cap nhat giao vien thanh cong.";
            return true;
        }

        public bool IsValidForCsv(Teacher teacher)
        {
            string message;
            return ValidateTeacher(teacher, out message);
        }

        public bool DeleteTeacher(string id, out string message)
        {
            Teacher teacher = GetById(id);
            if (teacher == null)
            {
                message = "Khong tim thay giao vien.";
                return false;
            }

            Teachers.Remove(teacher);
            message = "Xoa giao vien thanh cong.";
            return true;
        }

        public Teacher GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            for (int i = 0; i < Teachers.Count; i++)
            {
                if (string.Equals(Teachers[i].Id, id.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return Teachers[i];
                }
            }

            return null;
        }

        public List<Teacher> Search(string keyword)
        {
            List<Teacher> result = new List<Teacher>();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return result;
            }

            string value = keyword.Trim();
            for (int i = 0; i < Teachers.Count; i++)
            {
                if (Teachers[i].Id.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0
                    || Teachers[i].FullName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(Teachers[i]);
                }
            }

            return result;
        }

        public void DisplayAll()
        {
            DisplayTeachers(Teachers);
        }

        public void DisplayTeachers(List<Teacher> teachers)
        {
            if (teachers == null || teachers.Count == 0)
            {
                Console.WriteLine("Khong co giao vien nao.");
                return;
            }

            Console.WriteLine("{0,-10} {1,-25} {2,-14} {3,-26} {4,-16} {5,14} {6,8} {7,14}",
                "Ma", "Ho ten", "Dien thoai", "Email", "Chuyen mon", "Luong/buoi", "So buoi", "Tong luong");
            Console.WriteLine(new string('-', 132));

            for (int i = 0; i < teachers.Count; i++)
            {
                teachers[i].DisplayInfo();
            }
        }

        private bool ValidateTeacher(Teacher teacher, out string message)
        {
            if (teacher == null)
            {
                message = "Du lieu giao vien khong hop le.";
                return false;
            }

            if (!InputHelper.IsValidId(teacher.Id))
            {
                message = "Ma giao vien khong hop le.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(teacher.FullName))
            {
                message = "Ten giao vien khong duoc de trong.";
                return false;
            }

            if (!InputHelper.IsValidPhone(teacher.Phone))
            {
                message = "So dien thoai giao vien khong hop le.";
                return false;
            }

            if (!InputHelper.IsValidEmail(teacher.Email))
            {
                message = "Email giao vien khong hop le.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(teacher.Specialization))
            {
                message = "Chuyen mon khong duoc de trong.";
                return false;
            }

            if (teacher.SalaryPerSession < 0 || teacher.TotalTeachingSessions < 0)
            {
                message = "Luong va so buoi day khong duoc am.";
                return false;
            }

            message = string.Empty;
            return true;
        }
    }
}
