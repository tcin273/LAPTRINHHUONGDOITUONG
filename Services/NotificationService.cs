using System;
using System.Collections.Generic;
using EnglishCenterManagement.Interfaces;
using EnglishCenterManagement.Models;

namespace EnglishCenterManagement.Services
{
    public class NotificationService : ISubject
    {
        private readonly List<IObserver> _observers;
        public List<Notification> Notifications { get; private set; }

        public NotificationService()
        {
            _observers = new List<IObserver>();
            Notifications = new List<Notification>();
        }

        public void Attach(IObserver observer)
        {
            if (observer == null)
            {
                return;
            }

            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void Detach(IObserver observer)
        {
            if (observer == null)
            {
                return;
            }

            _observers.Remove(observer);
        }

        public void Notify(string message)
        {
            for (int i = 0; i < _observers.Count; i++)
            {
                _observers[i].ReceiveNotification(message);
            }
        }

        public List<Student> SendCourseNotification(Course course, List<Student> allStudents, string message)
        {
            List<Student> receivedStudents = new List<Student>();
            if (course == null || allStudents == null || string.IsNullOrWhiteSpace(message))
            {
                return receivedStudents;
            }

            _observers.Clear();

            // Observer Pattern: NotificationService la Subject, Student la Observer.
            // Tat ca hoc vien trong Course.StudentIds duoc Attach, sau do Notify se goi ReceiveNotification.
            for (int i = 0; i < course.StudentIds.Count; i++)
            {
                Student student = FindStudentById(allStudents, course.StudentIds[i]);
                if (student != null)
                {
                    Attach(student);
                    receivedStudents.Add(student);
                }
            }

            if (receivedStudents.Count > 0)
            {
                Notifications.Add(new Notification(GenerateNextId(), course.CourseId, message.Trim()));
                Notify(message.Trim());
            }

            _observers.Clear();
            return receivedStudents;
        }

        private Student FindStudentById(List<Student> students, string studentId)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (string.Equals(students[i].Id, studentId, StringComparison.OrdinalIgnoreCase))
                {
                    return students[i];
                }
            }

            return null;
        }

        private string GenerateNextId()
        {
            return "N" + (Notifications.Count + 1).ToString("000");
        }
    }
}
