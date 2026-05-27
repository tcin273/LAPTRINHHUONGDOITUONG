using System;
using System.Collections.Generic;
using EnglishCenterManagement.Models;

namespace EnglishCenterManagement.Services
{
    public class ScheduleService
    {
        public List<Schedule> Schedules { get; private set; }

        public ScheduleService()
        {
            Schedules = new List<Schedule>();
        }

        public void SetSchedules(List<Schedule> schedules)
        {
            Schedules = schedules ?? new List<Schedule>();
        }

        public bool AddSchedule(Schedule schedule, CourseService courseService, out string message)
        {
            if (!ValidateSchedule(schedule, courseService, out message))
            {
                return false;
            }

            if (GetById(schedule.ScheduleId) != null)
            {
                message = "Ma lich hoc da ton tai.";
                return false;
            }

            Course course = courseService.GetById(schedule.CourseId);

            Schedule conflict = FindConflict(schedule);
            if (conflict != null)
            {
                message = string.Format("Trung lich voi {0} ({1} - {2} - {3}).",
                    conflict.ScheduleId,
                    conflict.DayOfWeek,
                    conflict.TimeSlot,
                    conflict.Room);
                return false;
            }

            Schedules.Add(schedule);
            course.Schedules.Add(schedule);
            message = "Them lich hoc thanh cong.";
            return true;
        }

        public bool IsValidForCsv(Schedule schedule, CourseService courseService)
        {
            string message;
            return ValidateSchedule(schedule, courseService, out message);
        }

        public bool DeleteSchedule(string scheduleId, CourseService courseService, out string message)
        {
            Schedule schedule = GetById(scheduleId);
            if (schedule == null)
            {
                message = "Khong tim thay lich hoc.";
                return false;
            }

            Schedules.Remove(schedule);
            Course course = courseService == null ? null : courseService.GetById(schedule.CourseId);
            if (course != null)
            {
                for (int i = course.Schedules.Count - 1; i >= 0; i--)
                {
                    if (string.Equals(course.Schedules[i].ScheduleId, schedule.ScheduleId, StringComparison.OrdinalIgnoreCase))
                    {
                        course.Schedules.RemoveAt(i);
                    }
                }
            }

            message = "Xoa lich hoc thanh cong.";
            return true;
        }

        public Schedule GetById(string scheduleId)
        {
            if (string.IsNullOrWhiteSpace(scheduleId))
            {
                return null;
            }

            for (int i = 0; i < Schedules.Count; i++)
            {
                if (string.Equals(Schedules[i].ScheduleId, scheduleId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return Schedules[i];
                }
            }

            return null;
        }

        public Schedule FindConflict(Schedule newSchedule)
        {
            if (newSchedule == null)
            {
                return null;
            }

            for (int i = 0; i < Schedules.Count; i++)
            {
                if (!string.Equals(Schedules[i].ScheduleId, newSchedule.ScheduleId, StringComparison.OrdinalIgnoreCase)
                    && Schedules[i].IsConflict(newSchedule))
                {
                    return Schedules[i];
                }
            }

            return null;
        }

        public List<Tuple<Schedule, Schedule>> FindAllConflicts()
        {
            List<Tuple<Schedule, Schedule>> result = new List<Tuple<Schedule, Schedule>>();

            for (int i = 0; i < Schedules.Count; i++)
            {
                for (int j = i + 1; j < Schedules.Count; j++)
                {
                    if (Schedules[i].IsConflict(Schedules[j]))
                    {
                        result.Add(new Tuple<Schedule, Schedule>(Schedules[i], Schedules[j]));
                    }
                }
            }

            return result;
        }

        public List<Schedule> GetByCourseId(string courseId)
        {
            List<Schedule> result = new List<Schedule>();
            if (string.IsNullOrWhiteSpace(courseId))
            {
                return result;
            }

            for (int i = 0; i < Schedules.Count; i++)
            {
                if (string.Equals(Schedules[i].CourseId, courseId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(Schedules[i]);
                }
            }

            return result;
        }

        public void RebuildCourseSchedules(CourseService courseService)
        {
            if (courseService == null)
            {
                return;
            }

            for (int i = 0; i < courseService.Courses.Count; i++)
            {
                courseService.Courses[i].Schedules.Clear();
            }

            for (int i = 0; i < Schedules.Count; i++)
            {
                Course course = courseService.GetById(Schedules[i].CourseId);
                if (course != null)
                {
                    course.Schedules.Add(Schedules[i]);
                }
            }
        }

        public void RemoveByCourse(string courseId)
        {
            for (int i = Schedules.Count - 1; i >= 0; i--)
            {
                if (string.Equals(Schedules[i].CourseId, courseId, StringComparison.OrdinalIgnoreCase))
                {
                    Schedules.RemoveAt(i);
                }
            }
        }

        public void DisplayAll()
        {
            DisplaySchedules(Schedules);
        }

        public void DisplaySchedules(List<Schedule> schedules)
        {
            if (schedules == null || schedules.Count == 0)
            {
                Console.WriteLine("Khong co lich hoc nao.");
                return;
            }

            Console.WriteLine("{0,-10} {1,-10} {2,-12} {3,-15} {4,-10}",
                "Ma lich", "Khoa", "Ngay", "Khung gio", "Phong");
            Console.WriteLine(new string('-', 62));

            for (int i = 0; i < schedules.Count; i++)
            {
                schedules[i].DisplayInfo();
            }
        }

        private bool ValidateSchedule(Schedule schedule, CourseService courseService, out string message)
        {
            if (schedule == null)
            {
                message = "Du lieu lich hoc khong hop le.";
                return false;
            }

            if (!InputHelper.IsValidId(schedule.ScheduleId))
            {
                message = "Ma lich hoc khong hop le.";
                return false;
            }

            if (!InputHelper.IsValidId(schedule.CourseId))
            {
                message = "Ma khoa hoc trong lich hoc khong hop le.";
                return false;
            }

            if (courseService == null || courseService.GetById(schedule.CourseId) == null)
            {
                message = "Khoa hoc khong ton tai.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(schedule.DayOfWeek))
            {
                message = "Ngay hoc khong duoc de trong.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(schedule.TimeSlot))
            {
                message = "Khung gio khong duoc de trong.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(schedule.Room))
            {
                message = "Phong hoc khong duoc de trong.";
                return false;
            }

            message = string.Empty;
            return true;
        }
    }
}
