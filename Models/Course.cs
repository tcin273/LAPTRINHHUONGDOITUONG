using System;
using System.Collections.Generic;
using EnglishCenterManagement.Interfaces;

namespace EnglishCenterManagement.Models
{
    public class Course : IDisplayable
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public double Fee { get; set; }
        public string Duration { get; set; }
        public string TeacherId { get; set; }
        public List<string> StudentIds { get; set; }
        public List<Schedule> Schedules { get; set; }

        public Course()
        {
            CourseId = string.Empty;
            CourseName = string.Empty;
            Fee = 0;
            Duration = string.Empty;
            TeacherId = string.Empty;
            StudentIds = new List<string>();
            Schedules = new List<Schedule>();
        }

        public Course(string courseId, string courseName, double fee, string duration, string teacherId)
        {
            CourseId = courseId == null ? string.Empty : courseId.Trim();
            CourseName = courseName == null ? string.Empty : courseName.Trim();
            Fee = fee;
            Duration = duration == null ? string.Empty : duration.Trim();
            TeacherId = teacherId == null ? string.Empty : teacherId.Trim();
            StudentIds = new List<string>();
            Schedules = new List<Schedule>();
        }

        public bool AddStudent(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId) || IsStudentRegistered(studentId))
            {
                return false;
            }

            StudentIds.Add(studentId.Trim());
            return true;
        }

        public bool RemoveStudent(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return false;
            }

            return StudentIds.Remove(studentId.Trim());
        }

        public bool IsStudentRegistered(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return false;
            }

            string id = studentId.Trim();
            for (int i = 0; i < StudentIds.Count; i++)
            {
                if (string.Equals(StudentIds[i], id, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("{0,-10} {1,-28} {2,12:0} {3,-15} {4,-10} {5,8}",
                CourseId,
                CourseName,
                Fee,
                Duration,
                TeacherId,
                StudentIds.Count);
        }

        public string ToCsv()
        {
            return string.Format("{0},{1},{2},{3},{4},{5}",
                CleanCsv(CourseId),
                CleanCsv(CourseName),
                Fee,
                CleanCsv(Duration),
                CleanCsv(TeacherId),
                CleanCsv(string.Join(";", StudentIds.ToArray())));
        }

        public static Course FromCsv(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }

            string[] parts = line.Split(',');
            if (parts.Length < 6)
            {
                return null;
            }

            double fee;
            if (!double.TryParse(parts[2].Trim(), out fee))
            {
                return null;
            }

            Course course = new Course(parts[0], parts[1], fee, parts[3], parts[4]);
            string[] studentIds = parts[5].Split(';');
            for (int i = 0; i < studentIds.Length; i++)
            {
                string studentId = studentIds[i].Trim();
                if (!string.IsNullOrEmpty(studentId))
                {
                    course.AddStudent(studentId);
                }
            }

            return course;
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
