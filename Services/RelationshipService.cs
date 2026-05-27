using System;
using System.Collections.Generic;
using EnglishCenterManagement.Models;

namespace EnglishCenterManagement.Services
{
    public class RelationshipService
    {
        public List<Student> GetStudentsByCourse(string courseId, StudentService studentService, CourseService courseService)
        {
            List<Student> result = new List<Student>();
            Course course = courseService == null ? null : courseService.GetById(courseId);
            if (course == null || studentService == null)
            {
                return result;
            }

            for (int i = 0; i < course.StudentIds.Count; i++)
            {
                Student student = studentService.GetById(course.StudentIds[i]);
                if (student != null && !ContainsStudent(result, student.Id))
                {
                    result.Add(student);
                }
            }

            return result;
        }

        public List<Course> GetCoursesByStudent(string studentId, StudentService studentService, CourseService courseService)
        {
            List<Course> result = new List<Course>();
            Student student = studentService == null ? null : studentService.GetById(studentId);
            if (student == null || courseService == null)
            {
                return result;
            }

            for (int i = 0; i < student.CourseIds.Count; i++)
            {
                Course course = courseService.GetById(student.CourseIds[i]);
                if (course != null && !ContainsCourse(result, course.CourseId))
                {
                    result.Add(course);
                }
            }

            return result;
        }

        public List<Course> GetCoursesByTeacher(string teacherId, CourseService courseService)
        {
            List<Course> result = new List<Course>();
            if (string.IsNullOrWhiteSpace(teacherId) || courseService == null)
            {
                return result;
            }

            for (int i = 0; i < courseService.Courses.Count; i++)
            {
                Course course = courseService.Courses[i];
                if (string.Equals(course.TeacherId, teacherId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(course);
                }
            }

            return result;
        }

        public List<Student> GetStudentsByTeacher(string teacherId, StudentService studentService, CourseService courseService)
        {
            List<Student> result = new List<Student>();
            List<Course> courses = GetCoursesByTeacher(teacherId, courseService);
            for (int i = 0; i < courses.Count; i++)
            {
                List<Student> courseStudents = GetStudentsByCourse(courses[i].CourseId, studentService, courseService);
                for (int j = 0; j < courseStudents.Count; j++)
                {
                    if (!ContainsStudent(result, courseStudents[j].Id))
                    {
                        result.Add(courseStudents[j]);
                    }
                }
            }

            return result;
        }

        public List<Schedule> GetSchedulesByStudent(string studentId, StudentService studentService, CourseService courseService, ScheduleService scheduleService)
        {
            List<Schedule> result = new List<Schedule>();
            if (scheduleService == null)
            {
                return result;
            }

            List<Course> courses = GetCoursesByStudent(studentId, studentService, courseService);
            for (int i = 0; i < courses.Count; i++)
            {
                List<Schedule> schedules = scheduleService.GetByCourseId(courses[i].CourseId);
                for (int j = 0; j < schedules.Count; j++)
                {
                    if (!ContainsSchedule(result, schedules[j].ScheduleId))
                    {
                        result.Add(schedules[j]);
                    }
                }
            }

            return result;
        }

        public List<Schedule> GetSchedulesByTeacher(string teacherId, CourseService courseService, ScheduleService scheduleService)
        {
            List<Schedule> result = new List<Schedule>();
            if (scheduleService == null)
            {
                return result;
            }

            List<Course> courses = GetCoursesByTeacher(teacherId, courseService);
            for (int i = 0; i < courses.Count; i++)
            {
                List<Schedule> schedules = scheduleService.GetByCourseId(courses[i].CourseId);
                for (int j = 0; j < schedules.Count; j++)
                {
                    if (!ContainsSchedule(result, schedules[j].ScheduleId))
                    {
                        result.Add(schedules[j]);
                    }
                }
            }

            return result;
        }

        private bool ContainsStudent(List<Student> students, string studentId)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (string.Equals(students[i].Id, studentId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private bool ContainsCourse(List<Course> courses, string courseId)
        {
            for (int i = 0; i < courses.Count; i++)
            {
                if (string.Equals(courses[i].CourseId, courseId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private bool ContainsSchedule(List<Schedule> schedules, string scheduleId)
        {
            for (int i = 0; i < schedules.Count; i++)
            {
                if (string.Equals(schedules[i].ScheduleId, scheduleId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
