using System;
using EnglishCenterManagement.Interfaces;

namespace EnglishCenterManagement.Models
{
    public class Schedule : IDisplayable
    {
        public string ScheduleId { get; set; }
        public string CourseId { get; set; }
        public string DayOfWeek { get; set; }
        public string TimeSlot { get; set; }
        public string Room { get; set; }

        public Schedule()
        {
            ScheduleId = string.Empty;
            CourseId = string.Empty;
            DayOfWeek = string.Empty;
            TimeSlot = string.Empty;
            Room = string.Empty;
        }

        public Schedule(string scheduleId, string courseId, string dayOfWeek, string timeSlot, string room)
        {
            ScheduleId = scheduleId == null ? string.Empty : scheduleId.Trim();
            CourseId = courseId == null ? string.Empty : courseId.Trim();
            DayOfWeek = dayOfWeek == null ? string.Empty : dayOfWeek.Trim();
            TimeSlot = timeSlot == null ? string.Empty : timeSlot.Trim();
            Room = room == null ? string.Empty : room.Trim();
        }

        public bool IsConflict(Schedule other)
        {
            if (other == null)
            {
                return false;
            }

            return string.Equals(DayOfWeek, other.DayOfWeek, StringComparison.OrdinalIgnoreCase)
                && string.Equals(TimeSlot, other.TimeSlot, StringComparison.OrdinalIgnoreCase)
                && string.Equals(Room, other.Room, StringComparison.OrdinalIgnoreCase);
        }

        public void DisplayInfo()
        {
            Console.WriteLine("{0,-10} {1,-10} {2,-12} {3,-15} {4,-10}",
                ScheduleId,
                CourseId,
                DayOfWeek,
                TimeSlot,
                Room);
        }

        public string ToCsv()
        {
            return string.Format("{0},{1},{2},{3},{4}",
                CleanCsv(ScheduleId),
                CleanCsv(CourseId),
                CleanCsv(DayOfWeek),
                CleanCsv(TimeSlot),
                CleanCsv(Room));
        }

        public static Schedule FromCsv(string line)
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

            return new Schedule(parts[0], parts[1], parts[2], parts[3], parts[4]);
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
