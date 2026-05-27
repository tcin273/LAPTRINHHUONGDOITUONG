using System;

namespace EnglishCenterManagement.Models
{
    public class Notification
    {
        public string NotificationId { get; set; }
        public string CourseId { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }

        public Notification()
        {
            NotificationId = string.Empty;
            CourseId = string.Empty;
            Message = string.Empty;
            CreatedAt = DateTime.Now;
        }

        public Notification(string notificationId, string courseId, string message)
        {
            NotificationId = notificationId == null ? string.Empty : notificationId.Trim();
            CourseId = courseId == null ? string.Empty : courseId.Trim();
            Message = message == null ? string.Empty : message.Trim();
            CreatedAt = DateTime.Now;
        }
    }
}
