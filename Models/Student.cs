using System;
using System.Collections.Generic;
using EnglishCenterManagement.Interfaces;

namespace EnglishCenterManagement.Models
{
    public class Student : Person, IObserver
    {
        public DateTime DateOfBirth { get; set; }
        public int AttendanceCount { get; set; }
        public int TotalSessions { get; set; }
        public List<string> CourseIds { get; set; }
        public List<string> Notifications { get; set; }

        public Student()
            : base()
        {
            DateOfBirth = DateTime.Today;
            AttendanceCount = 0;
            TotalSessions = 0;
            CourseIds = new List<string>();
            Notifications = new List<string>();
        }

        public Student(string id, string fullName, string phone, string email, DateTime dateOfBirth)
            : base(id, fullName, phone, email)
        {
            DateOfBirth = dateOfBirth;
            AttendanceCount = 0;
            TotalSessions = 0;
            CourseIds = new List<string>();
            Notifications = new List<string>();
        }

        public double CalculateAttendanceScore()
        {
            if (TotalSessions == 0)
            {
                return 0;
            }

            return (double)AttendanceCount / TotalSessions * 10;
        }

        public void ReceiveNotification(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                Notifications.Add(message.Trim());
            }
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("{0,-10} {1,-25} {2,-14} {3,-26} {4,-12} {5,6}/{6,-6} {7,8:0.00}",
                Id,
                FullName,
                Phone,
                Email,
                DateOfBirth.ToString("dd/MM/yyyy"),
                AttendanceCount,
                TotalSessions,
                CalculateAttendanceScore());
        }

        public override string ToCsv()
        {
            return string.Format("{0},{1},{2},{3},{4},{5},{6},{7}",
                CleanCsv(Id),
                CleanCsv(FullName),
                CleanCsv(Phone),
                CleanCsv(Email),
                DateOfBirth.ToString("yyyy-MM-dd"),
                AttendanceCount,
                TotalSessions,
                CleanCsv(string.Join(";", CourseIds.ToArray())));
        }

        public static Student FromCsv(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }

            string[] parts = line.Split(',');
            if (parts.Length < 8)
            {
                return null;
            }

            DateTime dateOfBirth;
            int attendanceCount;
            int totalSessions;

            if (!DateTime.TryParse(parts[4].Trim(), out dateOfBirth))
            {
                return null;
            }

            if (!int.TryParse(parts[5].Trim(), out attendanceCount))
            {
                return null;
            }

            if (!int.TryParse(parts[6].Trim(), out totalSessions))
            {
                return null;
            }

            Student student = new Student(parts[0], parts[1], parts[2], parts[3], dateOfBirth);
            student.AttendanceCount = attendanceCount;
            student.TotalSessions = totalSessions;

            string[] courseIds = parts[7].Split(';');
            for (int i = 0; i < courseIds.Length; i++)
            {
                string courseId = courseIds[i].Trim();
                if (!string.IsNullOrEmpty(courseId) && !student.CourseIds.Contains(courseId))
                {
                    student.CourseIds.Add(courseId);
                }
            }

            return student;
        }
    }
}
