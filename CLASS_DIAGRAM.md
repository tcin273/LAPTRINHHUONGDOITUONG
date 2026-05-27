# Class Diagram

```mermaid
classDiagram
    class Person {
        <<abstract>>
        -string id
        -string fullName
        -string phone
        -string email
        +string Id
        +string FullName
        +string Phone
        +string Email
        +DisplayInfo()
        +ToCsv()
    }

    class Student {
        +DateTime DateOfBirth
        +int AttendanceCount
        +int TotalSessions
        +List_string CourseIds
        +List_string Notifications
        +CalculateAttendanceScore()
        +ReceiveNotification(message)
        +DisplayInfo()
        +ToCsv()
        +FromCsv(line)
    }

    class Teacher {
        +string Specialization
        +double SalaryPerSession
        +int TotalTeachingSessions
        +CalculateSalary()
        +DisplayInfo()
        +ToCsv()
        +FromCsv(line)
    }

    class Course {
        +string CourseId
        +string CourseName
        +double Fee
        +string Duration
        +string TeacherId
        +List_string StudentIds
        +List_Schedule Schedules
        +AddStudent(studentId)
        +RemoveStudent(studentId)
        +IsStudentRegistered(studentId)
        +DisplayInfo()
        +ToCsv()
        +FromCsv(line)
    }

    class Schedule {
        +string ScheduleId
        +string CourseId
        +string DayOfWeek
        +string TimeSlot
        +string Room
        +IsConflict(other)
        +DisplayInfo()
        +ToCsv()
        +FromCsv(line)
    }

    class Assignment {
        +string AssignmentId
        +string CourseId
        +string Title
        +List_Question Questions
        +GenerateSampleQuestions()
        +TakeAssignment()
        +CalculateScore(answers)
        +CalculateScore(correctCount, totalQuestions)
    }

    class Question {
        +string QuestionId
        +string Content
        +string OptionA
        +string OptionB
        +string OptionC
        +string OptionD
        +string CorrectAnswer
    }

    class Enrollment {
        +string EnrollmentId
        +string StudentId
        +string CourseId
        +DateTime EnrollDate
        +bool IsPaid
        +DisplayInfo()
        +ToCsv()
        +FromCsv(line)
    }

    class Notification {
        +string NotificationId
        +string CourseId
        +string Message
        +DateTime CreatedAt
    }

    class IDisplayable {
        <<interface>>
        +DisplayInfo()
    }

    class IObserver {
        <<interface>>
        +ReceiveNotification(message)
    }

    class ISubject {
        <<interface>>
        +Attach(observer)
        +Detach(observer)
        +Notify(message)
    }

    class IFileService {
        <<interface>>
        +Load(filePath)
        +Save(filePath, data)
    }

    class CsvFileService {
        +Load(filePath)
        +Save(filePath, data)
    }

    class StudentService
    class TeacherService
    class CourseService
    class ScheduleService
    class EnrollmentService
    class AssignmentService
    class NotificationService
    class RelationshipService {
        +GetStudentsByCourse(courseId)
        +GetCoursesByStudent(studentId)
        +GetCoursesByTeacher(teacherId)
        +GetStudentsByTeacher(teacherId)
        +GetSchedulesByStudent(studentId)
        +GetSchedulesByTeacher(teacherId)
    }

    Person <|-- Student
    Person <|-- Teacher
    IDisplayable <|.. Person
    IDisplayable <|.. Course
    IDisplayable <|.. Schedule
    IDisplayable <|.. Enrollment
    IObserver <|.. Student
    ISubject <|.. NotificationService
    IFileService <|.. CsvFileService

    Course o-- Student : StudentIds
    Course o-- Schedule : Schedules
    Assignment *-- Question : Questions
    Enrollment --> Student : StudentId
    Enrollment --> Course : CourseId
    NotificationService --> Notification : stores

    StudentService --> Student
    TeacherService --> Teacher
    CourseService --> Course
    ScheduleService --> Schedule
    EnrollmentService --> Enrollment
    AssignmentService --> Assignment
    RelationshipService --> Student
    RelationshipService --> Teacher
    RelationshipService --> Course
    RelationshipService --> Schedule
```
