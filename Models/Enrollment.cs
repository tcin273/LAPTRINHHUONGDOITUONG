using System;
using EnglishCenterManagement.Interfaces;

namespace EnglishCenterManagement.Models
{
    public class Enrollment : IDisplayable
    {
        public string EnrollmentId { get; set; }
        public string StudentId { get; set; }
        public string CourseId { get; set; }
        public DateTime EnrollDate { get; set; }
        public bool IsPaid { get; set; }

        public Enrollment()
        {
            EnrollmentId = string.Empty;
            StudentId = string.Empty;
            CourseId = string.Empty;
            EnrollDate = DateTime.Today;
            IsPaid = false;
        }

        public Enrollment(string enrollmentId, string studentId, string courseId, DateTime enrollDate, bool isPaid)
        {
            EnrollmentId = enrollmentId == null ? string.Empty : enrollmentId.Trim();
            StudentId = studentId == null ? string.Empty : studentId.Trim();
            CourseId = courseId == null ? string.Empty : courseId.Trim();
            EnrollDate = enrollDate;
            IsPaid = isPaid;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("{0,-12} {1,-10} {2,-10} {3,-12} {4,-8}",
                EnrollmentId,
                StudentId,
                CourseId,
                EnrollDate.ToString("dd/MM/yyyy"),
                IsPaid ? "Paid" : "Unpaid");
        }

        public string ToCsv()
        {
            return string.Format("{0},{1},{2},{3},{4}",
                CleanCsv(EnrollmentId),
                CleanCsv(StudentId),
                CleanCsv(CourseId),
                EnrollDate.ToString("yyyy-MM-dd"),
                IsPaid);
        }

        public static Enrollment FromCsv(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }

            string[] parts = line.Split(',');
            if (parts.Length < 5)
            {
                return null;
            }

            DateTime enrollDate;
            bool isPaid;

            if (!DateTime.TryParse(parts[3].Trim(), out enrollDate))
            {
                return null;
            }

            if (!bool.TryParse(parts[4].Trim(), out isPaid))
            {
                return null;
            }

            return new Enrollment(parts[0], parts[1], parts[2], enrollDate, isPaid);
        }

        private static string CleanCsv(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            return value.Replace(",", " ")
                        .Replace("\r", " ")
                        .Replace("\n", " ")
                        .Trim();
        }
    }
}
