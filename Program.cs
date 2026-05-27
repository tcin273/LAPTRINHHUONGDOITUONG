using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using EnglishCenterManagement.Models;
using EnglishCenterManagement.Services;

namespace EnglishCenterManagement
{
    internal class Program
    {
        private static readonly StudentService StudentService = new StudentService();
        private static readonly TeacherService TeacherService = new TeacherService();
        private static readonly CourseService CourseService = new CourseService();
        private static readonly ScheduleService ScheduleService = new ScheduleService();
        private static readonly EnrollmentService EnrollmentService = new EnrollmentService();
        private static readonly AssignmentService AssignmentService = new AssignmentService();
        private static readonly NotificationService NotificationService = new NotificationService();
        private static readonly RelationshipService RelationshipService = new RelationshipService();

        private static readonly CsvFileService<Student> StudentFileService =
            new CsvFileService<Student>(Student.FromCsv, s => s.ToCsv(), "Id,FullName,Phone,Email,DateOfBirth,AttendanceCount,TotalSessions,CourseIds");

        private static readonly CsvFileService<Teacher> TeacherFileService =
            new CsvFileService<Teacher>(Teacher.FromCsv, t => t.ToCsv(), "Id,FullName,Phone,Email,Specialization,SalaryPerSession,TotalTeachingSessions");

        private static readonly CsvFileService<Course> CourseFileService =
            new CsvFileService<Course>(Course.FromCsv, c => c.ToCsv(), "CourseId,CourseName,Fee,Duration,TeacherId,StudentIds");

        private static readonly CsvFileService<Schedule> ScheduleFileService =
            new CsvFileService<Schedule>(Schedule.FromCsv, s => s.ToCsv(), "ScheduleId,CourseId,DayOfWeek,TimeSlot,Room");

        private static readonly CsvFileService<Enrollment> EnrollmentFileService =
            new CsvFileService<Enrollment>(Enrollment.FromCsv, e => e.ToCsv(), "EnrollmentId,StudentId,CourseId,EnrollDate,IsPaid");

        private static readonly CsvFileService<Assignment> AssignmentFileService =
            new CsvFileService<Assignment>(Assignment.FromCsv, a => a.ToCsv(), "AssignmentId,CourseId,Title,Questions");

        private static void Main(string[] args)
        {
            ConfigureConsole();
            LoadAllData(false);
            SeedSampleDataIfNeeded();
            EnsureSampleNotificationInMemory();
            RunMainMenu();
        }

        private static void ConfigureConsole()
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;
            }
            catch
            {
                // Some older consoles may not allow changing encoding. The app can still run.
            }
        }

        private static void RunMainMenu()
        {
            bool exit = false;
            while (!exit)
            {
                SafeClear();
                Console.WriteLine("===== QUẢN LÝ TRUNG TÂM TIẾNG ANH =====");
                Console.WriteLine("1. Quản lý học viên");
                Console.WriteLine("2. Quản lý giáo viên");
                Console.WriteLine("3. Quản lý khóa học");
                Console.WriteLine("4. Đăng ký học viên vào khóa học");
                Console.WriteLine("5. Quản lý lịch học");
                Console.WriteLine("6. Kiểm tra cảnh báo trùng lịch");
                Console.WriteLine("7. Sinh bài tập trắc nghiệm");
                Console.WriteLine("8. Làm bài và chấm điểm tự động");
                Console.WriteLine("9. Tính lương giáo viên");
                Console.WriteLine("10. Tính điểm chuyên cần học viên");
                Console.WriteLine("11. Gửi thông báo lịch học/bài tập");
                Console.WriteLine("12. Đọc dữ liệu từ CSV");
                Console.WriteLine("13. Ghi dữ liệu ra CSV");
                Console.WriteLine("14. Thống kê báo cáo");
                Console.WriteLine("15. Tra cứu liên kết dữ liệu");
                Console.WriteLine("0. Thoát");
                Console.WriteLine();

                int choice = InputHelper.ReadMenuChoice(0, 15);
                switch (choice)
                {
                    case 1:
                        ShowStudentMenu();
                        break;
                    case 2:
                        ShowTeacherMenu();
                        break;
                    case 3:
                        ShowCourseMenu();
                        break;
                    case 4:
                        RegisterStudentToCourseScreen();
                        Pause();
                        break;
                    case 5:
                        ShowScheduleMenu();
                        break;
                    case 6:
                        ShowScheduleConflictsScreen();
                        Pause();
                        break;
                    case 7:
                        GenerateAssignmentScreen();
                        Pause();
                        break;
                    case 8:
                        TakeAssignmentScreen();
                        Pause();
                        break;
                    case 9:
                        CalculateTeacherSalaryScreen();
                        Pause();
                        break;
                    case 10:
                        CalculateAttendanceScreen();
                        Pause();
                        break;
                    case 11:
                        SendNotificationScreen();
                        Pause();
                        break;
                    case 12:
                        LoadAllData(true);
                        Pause();
                        break;
                    case 13:
                        SaveAllData(true);
                        Pause();
                        break;
                    case 14:
                        ShowReportScreen();
                        Pause();
                        break;
                    case 15:
                        ShowRelationshipMenu();
                        break;
                    case 0:
                        SaveAllData(false);
                        exit = true;
                        break;
                }
            }
        }

        private static void ShowStudentMenu()
        {
            bool back = false;
            while (!back)
            {
                ShowTitle("QUẢN LÝ HỌC VIÊN");
                Console.WriteLine("1. Thêm học viên");
                Console.WriteLine("2. Sửa học viên");
                Console.WriteLine("3. Xóa học viên");
                Console.WriteLine("4. Tìm kiếm học viên theo mã/tên");
                Console.WriteLine("5. Hiển thị danh sách học viên");
                Console.WriteLine("0. Quay lại");
                Console.WriteLine();

                int choice = InputHelper.ReadMenuChoice(0, 5);
                switch (choice)
                {
                    case 1:
                        AddStudentScreen();
                        Pause();
                        break;
                    case 2:
                        UpdateStudentScreen();
                        Pause();
                        break;
                    case 3:
                        DeleteStudentScreen();
                        Pause();
                        break;
                    case 4:
                        SearchStudentScreen();
                        Pause();
                        break;
                    case 5:
                        ShowTitle("DANH SÁCH HỌC VIÊN");
                        StudentService.DisplayAll();
                        Pause();
                        break;
                    case 0:
                        back = true;
                        break;
                }
            }
        }

        private static void AddStudentScreen()
        {
            ShowTitle("THÊM HỌC VIÊN");
            string id = InputHelper.ReadSafeId("Nhập mã học viên: ");
            if (StudentService.GetById(id) != null)
            {
                Console.WriteLine("Thất bại: ID đã tồn tại.");
                return;
            }

            string fullName = InputHelper.ReadNonEmptyString("Nhập họ tên: ");
            DateTime dateOfBirth = InputHelper.ReadPastOrTodayDate("Nhập ngày sinh: ");
            string phone = InputHelper.ReadPhone("Nhập số điện thoại: ");
            string email = InputHelper.ReadEmail("Nhập email: ");

            Student student = new Student(id, fullName, phone, email, dateOfBirth);
            string message;
            Console.WriteLine(StudentService.AddStudent(student, out message) ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void UpdateStudentScreen()
        {
            ShowTitle("SỬA HỌC VIÊN");
            string id = InputHelper.ReadSafeId("Nhập mã học viên cần sửa: ");
            Student existing = StudentService.GetById(id);
            if (existing == null)
            {
                Console.WriteLine("Không tìm thấy học viên.");
                return;
            }

            Console.WriteLine("Thông tin hiện tại:");
            StudentService.DisplayStudents(new List<Student> { existing });
            Console.WriteLine();

            string fullName = InputHelper.ReadNonEmptyString("Nhập họ tên mới: ");
            DateTime dateOfBirth = InputHelper.ReadPastOrTodayDate("Nhập ngày sinh mới: ");
            string phone = InputHelper.ReadPhone("Nhập số điện thoại mới: ");
            string email = InputHelper.ReadEmail("Nhập email mới: ");
            int attendanceCount;
            int totalSessions;
            ReadAttendancePair(out attendanceCount, out totalSessions, true);

            Student updated = new Student(id, fullName, phone, email, dateOfBirth);
            updated.AttendanceCount = attendanceCount;
            updated.TotalSessions = totalSessions;

            string message;
            Console.WriteLine(StudentService.UpdateStudent(updated, out message) ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void DeleteStudentScreen()
        {
            ShowTitle("XÓA HỌC VIÊN");
            string id = InputHelper.ReadSafeId("Nhập mã học viên cần xóa: ");
            string message;
            bool success = StudentService.DeleteStudent(id, out message);
            if (success)
            {
                CourseService.RemoveStudentFromAllCourses(id);
                EnrollmentService.RemoveByStudent(id);
            }

            Console.WriteLine(success ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void SearchStudentScreen()
        {
            ShowTitle("TÌM KIẾM HỌC VIÊN");
            string keyword = InputHelper.ReadNonEmptyString("Nhập mã hoặc tên học viên: ");
            StudentService.DisplayStudents(StudentService.Search(keyword));
        }

        private static void ShowTeacherMenu()
        {
            bool back = false;
            while (!back)
            {
                ShowTitle("QUẢN LÝ GIÁO VIÊN");
                Console.WriteLine("1. Thêm giáo viên");
                Console.WriteLine("2. Sửa giáo viên");
                Console.WriteLine("3. Xóa giáo viên");
                Console.WriteLine("4. Tìm kiếm giáo viên");
                Console.WriteLine("5. Hiển thị danh sách giáo viên");
                Console.WriteLine("6. Tính lương giáo viên");
                Console.WriteLine("0. Quay lại");
                Console.WriteLine();

                int choice = InputHelper.ReadMenuChoice(0, 6);
                switch (choice)
                {
                    case 1:
                        AddTeacherScreen();
                        Pause();
                        break;
                    case 2:
                        UpdateTeacherScreen();
                        Pause();
                        break;
                    case 3:
                        DeleteTeacherScreen();
                        Pause();
                        break;
                    case 4:
                        SearchTeacherScreen();
                        Pause();
                        break;
                    case 5:
                        ShowTitle("DANH SÁCH GIÁO VIÊN");
                        TeacherService.DisplayAll();
                        Pause();
                        break;
                    case 6:
                        CalculateTeacherSalaryScreen();
                        Pause();
                        break;
                    case 0:
                        back = true;
                        break;
                }
            }
        }

        private static void AddTeacherScreen()
        {
            ShowTitle("THÊM GIÁO VIÊN");
            string id = InputHelper.ReadSafeId("Nhập mã giáo viên: ");
            if (TeacherService.GetById(id) != null)
            {
                Console.WriteLine("Thất bại: Mã giáo viên đã tồn tại.");
                return;
            }

            string fullName = InputHelper.ReadNonEmptyString("Nhập họ tên: ");
            string phone = InputHelper.ReadPhone("Nhập số điện thoại: ");
            string email = InputHelper.ReadEmail("Nhập email: ");
            string specialization = InputHelper.ReadNonEmptyString("Nhập chuyên môn: ");
            double salaryPerSession = InputHelper.ReadDouble("Nhập tiền lương mỗi buổi: ", 0);
            int totalTeachingSessions = InputHelper.ReadInt("Nhập số buổi dạy: ", 0, 10000);

            Teacher teacher = new Teacher(id, fullName, phone, email, specialization, salaryPerSession, totalTeachingSessions);
            string message;
            Console.WriteLine(TeacherService.AddTeacher(teacher, out message) ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void UpdateTeacherScreen()
        {
            ShowTitle("SỬA GIÁO VIÊN");
            string id = InputHelper.ReadSafeId("Nhập mã giáo viên cần sửa: ");
            Teacher existing = TeacherService.GetById(id);
            if (existing == null)
            {
                Console.WriteLine("Không tìm thấy giáo viên.");
                return;
            }

            Console.WriteLine("Thông tin hiện tại:");
            TeacherService.DisplayTeachers(new List<Teacher> { existing });
            Console.WriteLine();

            string fullName = InputHelper.ReadNonEmptyString("Nhập họ tên mới: ");
            string phone = InputHelper.ReadPhone("Nhập số điện thoại mới: ");
            string email = InputHelper.ReadEmail("Nhập email mới: ");
            string specialization = InputHelper.ReadNonEmptyString("Nhập chuyên môn mới: ");
            double salaryPerSession = InputHelper.ReadDouble("Nhập tiền lương mỗi buổi mới: ", 0);
            int totalTeachingSessions = InputHelper.ReadInt("Nhập số buổi dạy mới: ", 0, 10000);

            Teacher updated = new Teacher(id, fullName, phone, email, specialization, salaryPerSession, totalTeachingSessions);
            string message;
            Console.WriteLine(TeacherService.UpdateTeacher(updated, out message) ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void DeleteTeacherScreen()
        {
            ShowTitle("XÓA GIÁO VIÊN");
            string id = InputHelper.ReadSafeId("Nhập mã giáo viên cần xóa: ");
            List<Course> assignedCourses = CourseService.GetByTeacherId(id);
            if (assignedCourses.Count > 0)
            {
                Console.WriteLine("Không thể xóa giáo viên đang phụ trách khóa học.");
                Console.WriteLine("Các khóa học liên quan:");
                CourseService.DisplayCourses(assignedCourses);
                return;
            }

            string message;
            Console.WriteLine(TeacherService.DeleteTeacher(id, out message) ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void SearchTeacherScreen()
        {
            ShowTitle("TÌM KIẾM GIÁO VIÊN");
            string keyword = InputHelper.ReadNonEmptyString("Nhập mã hoặc tên giáo viên: ");
            TeacherService.DisplayTeachers(TeacherService.Search(keyword));
        }

        private static void ShowCourseMenu()
        {
            bool back = false;
            while (!back)
            {
                ShowTitle("QUẢN LÝ KHÓA HỌC");
                Console.WriteLine("1. Thêm khóa học");
                Console.WriteLine("2. Sửa khóa học");
                Console.WriteLine("3. Xóa khóa học");
                Console.WriteLine("4. Tìm kiếm khóa học");
                Console.WriteLine("5. Hiển thị danh sách khóa học");
                Console.WriteLine("0. Quay lại");
                Console.WriteLine();

                int choice = InputHelper.ReadMenuChoice(0, 5);
                switch (choice)
                {
                    case 1:
                        AddCourseScreen();
                        Pause();
                        break;
                    case 2:
                        UpdateCourseScreen();
                        Pause();
                        break;
                    case 3:
                        DeleteCourseScreen();
                        Pause();
                        break;
                    case 4:
                        SearchCourseScreen();
                        Pause();
                        break;
                    case 5:
                        ShowTitle("DANH SÁCH KHÓA HỌC");
                        CourseService.DisplayAll();
                        Pause();
                        break;
                    case 0:
                        back = true;
                        break;
                }
            }
        }

        private static void AddCourseScreen()
        {
            ShowTitle("THÊM KHÓA HỌC");
            string id = InputHelper.ReadSafeId("Nhập mã khóa học: ");
            if (CourseService.GetById(id) != null)
            {
                Console.WriteLine("Thất bại: Mã khóa học đã tồn tại.");
                return;
            }

            string name = InputHelper.ReadNonEmptyString("Nhập tên khóa học: ");
            double fee = InputHelper.ReadDouble("Nhập học phí: ", 0);
            string duration = InputHelper.ReadNonEmptyString("Nhập thời lượng: ");
            string teacherId = InputHelper.ReadSafeId("Nhập mã giáo viên phụ trách: ");

            Course course = new Course(id, name, fee, duration, teacherId);
            string message;
            Console.WriteLine(CourseService.AddCourse(course, TeacherService, out message) ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void UpdateCourseScreen()
        {
            ShowTitle("SỬA KHÓA HỌC");
            string id = InputHelper.ReadSafeId("Nhập mã khóa học cần sửa: ");
            Course existing = CourseService.GetById(id);
            if (existing == null)
            {
                Console.WriteLine("Không tìm thấy khóa học.");
                return;
            }

            Console.WriteLine("Thông tin hiện tại:");
            CourseService.DisplayCourses(new List<Course> { existing });
            Console.WriteLine();

            string name = InputHelper.ReadNonEmptyString("Nhập tên khóa học mới: ");
            double fee = InputHelper.ReadDouble("Nhập học phí mới: ", 0);
            string duration = InputHelper.ReadNonEmptyString("Nhập thời lượng mới: ");
            string teacherId = InputHelper.ReadSafeId("Nhập mã giáo viên phụ trách mới: ");

            Course updated = new Course(id, name, fee, duration, teacherId);
            string message;
            Console.WriteLine(CourseService.UpdateCourse(updated, TeacherService, out message) ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void DeleteCourseScreen()
        {
            ShowTitle("XÓA KHÓA HỌC");
            string id = InputHelper.ReadSafeId("Nhập mã khóa học cần xóa: ");
            bool hasRelatedData = EnrollmentService.HasByCourseId(id)
                || ScheduleService.GetByCourseId(id).Count > 0
                || AssignmentService.HasByCourseId(id);

            if (hasRelatedData)
            {
                Console.WriteLine("Khóa học đang có dữ liệu liên quan: đăng ký, lịch học hoặc bài tập.");
                bool confirm = InputHelper.ReadYesNo("Bạn có muốn xóa luôn dữ liệu liên quan không? (Y/N): ");
                if (!confirm)
                {
                    Console.WriteLine("Đã hủy xóa khóa học.");
                    return;
                }
            }

            string message;
            bool success = CourseService.DeleteCourse(id, out message);
            if (success)
            {
                StudentService.RemoveCourseFromStudents(id);
                ScheduleService.RemoveByCourse(id);
                EnrollmentService.RemoveByCourse(id);
                AssignmentService.RemoveByCourse(id);
            }

            Console.WriteLine(success ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void SearchCourseScreen()
        {
            ShowTitle("TÌM KIẾM KHÓA HỌC");
            string keyword = InputHelper.ReadNonEmptyString("Nhập mã hoặc tên khóa học: ");
            CourseService.DisplayCourses(CourseService.Search(keyword));
        }

        private static void RegisterStudentToCourseScreen()
        {
            ShowTitle("ĐĂNG KÝ HỌC VIÊN VÀO KHÓA HỌC");
            string studentId = InputHelper.ReadSafeId("Nhập mã học viên: ");
            string courseId = InputHelper.ReadSafeId("Nhập mã khóa học: ");

            string message;
            bool success = EnrollmentService.RegisterStudent(studentId, courseId, StudentService, CourseService, out message);
            Console.WriteLine(success ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void ShowScheduleMenu()
        {
            bool back = false;
            while (!back)
            {
                ShowTitle("QUẢN LÝ LỊCH HỌC");
                Console.WriteLine("1. Thêm lịch học");
                Console.WriteLine("2. Xóa lịch học");
                Console.WriteLine("3. Hiển thị lịch học");
                Console.WriteLine("4. Tìm lịch học theo khóa học");
                Console.WriteLine("5. Kiểm tra trùng lịch");
                Console.WriteLine("0. Quay lại");
                Console.WriteLine();

                int choice = InputHelper.ReadMenuChoice(0, 5);
                switch (choice)
                {
                    case 1:
                        AddScheduleScreen();
                        Pause();
                        break;
                    case 2:
                        DeleteScheduleScreen();
                        Pause();
                        break;
                    case 3:
                        ShowTitle("DANH SÁCH LỊCH HỌC");
                        ScheduleService.DisplayAll();
                        Pause();
                        break;
                    case 4:
                        SearchScheduleByCourseScreen();
                        Pause();
                        break;
                    case 5:
                        ShowScheduleConflictsScreen();
                        Pause();
                        break;
                    case 0:
                        back = true;
                        break;
                }
            }
        }

        private static void AddScheduleScreen()
        {
            ShowTitle("THÊM LỊCH HỌC");
            string id = InputHelper.ReadSafeId("Nhập mã lịch: ");
            string courseId = InputHelper.ReadSafeId("Nhập mã khóa học: ");
            string dayOfWeek = InputHelper.ReadNonEmptyString("Nhập ngày học: ");
            string timeSlot = InputHelper.ReadNonEmptyString("Nhập khung giờ: ");
            string room = InputHelper.ReadNonEmptyString("Nhập phòng học: ");

            Schedule schedule = new Schedule(id, courseId, dayOfWeek, timeSlot, room);
            string message;
            bool success = ScheduleService.AddSchedule(schedule, CourseService, out message);
            Console.WriteLine(success ? "Thành công: " + message : "Thất bại: " + message);

            if (success)
            {
                Course course = CourseService.GetById(courseId);
                if (course != null && course.StudentIds.Count > 0)
                {
                    NotificationService.SendCourseNotification(
                        course,
                        StudentService.Students,
                        "Lịch học mới của khóa " + course.CourseName + ": " + dayOfWeek + " " + timeSlot + " tại " + room + ".");
                }
            }
        }

        private static void DeleteScheduleScreen()
        {
            ShowTitle("XÓA LỊCH HỌC");
            string id = InputHelper.ReadSafeId("Nhập mã lịch cần xóa: ");
            string message;
            Console.WriteLine(ScheduleService.DeleteSchedule(id, CourseService, out message) ? "Thành công: " + message : "Thất bại: " + message);
        }

        private static void SearchScheduleByCourseScreen()
        {
            ShowTitle("TÌM LỊCH HỌC THEO KHÓA HỌC");
            string courseId = InputHelper.ReadSafeId("Nhập mã khóa học: ");
            ScheduleService.DisplaySchedules(ScheduleService.GetByCourseId(courseId));
        }

        private static void ShowScheduleConflictsScreen()
        {
            ShowTitle("CẢNH BÁO TRÙNG LỊCH");
            List<Tuple<Schedule, Schedule>> conflicts = ScheduleService.FindAllConflicts();
            if (conflicts.Count == 0)
            {
                Console.WriteLine("Không phát hiện lịch trùng.");
                return;
            }

            Console.WriteLine("{0,-10} {1,-10} {2,-12} {3,-15} {4,-10} || {5,-10} {6,-10}",
                "Lich 1", "Khoa 1", "Ngay", "Khung gio", "Phong", "Lich 2", "Khoa 2");
            Console.WriteLine(new string('-', 92));

            for (int i = 0; i < conflicts.Count; i++)
            {
                Schedule first = conflicts[i].Item1;
                Schedule second = conflicts[i].Item2;
                Console.WriteLine("{0,-10} {1,-10} {2,-12} {3,-15} {4,-10} || {5,-10} {6,-10}",
                    first.ScheduleId,
                    first.CourseId,
                    first.DayOfWeek,
                    first.TimeSlot,
                    first.Room,
                    second.ScheduleId,
                    second.CourseId);
            }
        }

        private static void GenerateAssignmentScreen()
        {
            ShowTitle("SINH BÀI TẬP TRẮC NGHIỆM");
            string courseId = InputHelper.ReadSafeId("Nhập mã khóa học: ");
            Course course = CourseService.GetById(courseId);
            if (course == null)
            {
                Console.WriteLine("Thất bại: Khóa học không tồn tại.");
                return;
            }

            if (course.StudentIds.Count == 0)
            {
                Console.WriteLine("Thất bại: Khóa học chưa có học viên.");
                return;
            }

            string title = InputHelper.ReadNonEmptyString("Nhập tiêu đề bài tập: ");
            Assignment assignment = AssignmentService.GenerateAssignment(course.CourseId, title);
            Console.WriteLine("Đã sinh bài tập {0} gồm {1} câu hỏi.", assignment.AssignmentId, assignment.Questions.Count);

            List<Student> received = NotificationService.SendCourseNotification(
                course,
                StudentService.Students,
                "Bài tập mới: " + assignment.Title + " cho khóa " + course.CourseName + ".");

            Console.WriteLine("Đã gửi thông báo cho {0} học viên.", received.Count);
        }

        private static void TakeAssignmentScreen()
        {
            ShowTitle("LÀM BÀI VÀ CHẤM ĐIỂM TỰ ĐỘNG");
            string studentId = InputHelper.ReadSafeId("Nhập mã học viên: ");
            Student student = StudentService.GetById(studentId);
            if (student == null)
            {
                Console.WriteLine("Học viên không tồn tại.");
                return;
            }

            string courseId = InputHelper.ReadSafeId("Nhập mã khóa học: ");
            Course course = CourseService.GetById(courseId);
            if (course == null)
            {
                Console.WriteLine("Khóa học không tồn tại.");
                return;
            }

            if (!course.IsStudentRegistered(student.Id))
            {
                Console.WriteLine("Học viên chưa đăng ký khóa học này.");
                return;
            }

            List<Assignment> assignments = AssignmentService.GetByCourseId(course.CourseId);
            if (assignments.Count == 0)
            {
                Console.WriteLine("Khóa học chưa có bài tập.");
                return;
            }

            AssignmentService.DisplayAssignments(assignments);
            int choice = InputHelper.ReadInt("Chọn số thứ tự bài tập: ", 1, assignments.Count);
            Assignment selected = assignments[choice - 1];
            selected.TakeAssignment();
        }

        private static void CalculateTeacherSalaryScreen()
        {
            ShowTitle("TÍNH LƯƠNG GIÁO VIÊN");
            string teacherId = InputHelper.ReadSafeId("Nhập mã giáo viên: ");
            Teacher teacher = TeacherService.GetById(teacherId);
            if (teacher == null)
            {
                Console.WriteLine("Giáo viên không tồn tại.");
                return;
            }

            if (teacher.SalaryPerSession < 0 || teacher.TotalTeachingSessions < 0)
            {
                Console.WriteLine("Dữ liệu lương hoặc số buổi dạy không hợp lệ.");
                return;
            }

            Console.WriteLine("Giáo viên: {0}", teacher.FullName);
            Console.WriteLine("Lương mỗi buổi: {0:0}", teacher.SalaryPerSession);
            Console.WriteLine("Số buổi dạy: {0}", teacher.TotalTeachingSessions);
            Console.WriteLine("Tổng lương: {0:0}", teacher.CalculateSalary());
        }

        private static void CalculateAttendanceScreen()
        {
            ShowTitle("TÍNH ĐIỂM CHUYÊN CẦN HỌC VIÊN");
            string studentId = InputHelper.ReadSafeId("Nhập mã học viên: ");
            Student student = StudentService.GetById(studentId);
            if (student == null)
            {
                Console.WriteLine("Học viên không tồn tại.");
                return;
            }

            int attendanceCount;
            int totalSessions;
            ReadAttendancePair(out attendanceCount, out totalSessions, false);
            student.AttendanceCount = attendanceCount;
            student.TotalSessions = totalSessions;

            Console.WriteLine("Học viên: {0}", student.FullName);
            Console.WriteLine("Điểm chuyên cần: {0:0.00}/10", student.CalculateAttendanceScore());
        }

        private static void SendNotificationScreen()
        {
            ShowTitle("GỬI THÔNG BÁO LỊCH HỌC/BÀI TẬP");
            string courseId = InputHelper.ReadSafeId("Nhập mã khóa học: ");
            Course course = CourseService.GetById(courseId);
            if (course == null)
            {
                Console.WriteLine("Khóa học không tồn tại.");
                return;
            }

            if (course.StudentIds.Count == 0)
            {
                Console.WriteLine("Khóa học chưa có học viên.");
                return;
            }

            string message = InputHelper.ReadNonEmptyString("Nhập nội dung thông báo: ");
            List<Student> received = NotificationService.SendCourseNotification(course, StudentService.Students, message);
            Console.WriteLine("Đã gửi thông báo cho {0} học viên:", received.Count);
            for (int i = 0; i < received.Count; i++)
            {
                Console.WriteLine("- {0} - {1}", received[i].Id, received[i].FullName);
            }
        }

        private static void ShowRelationshipMenu()
        {
            bool back = false;
            while (!back)
            {
                ShowTitle("TRA CỨU LIÊN KẾT DỮ LIỆU");
                Console.WriteLine("1. Danh sách học viên theo khóa học");
                Console.WriteLine("2. Danh sách khóa học của một học viên");
                Console.WriteLine("3. Danh sách học viên của một giáo viên");
                Console.WriteLine("4. Danh sách khóa học của một giáo viên");
                Console.WriteLine("5. Lịch học của một học viên");
                Console.WriteLine("6. Lịch dạy của một giáo viên");
                Console.WriteLine("7. Hồ sơ tổng hợp khóa học");
                Console.WriteLine("0. Quay lại");
                Console.WriteLine();

                int choice = InputHelper.ReadMenuChoice(0, 7);
                switch (choice)
                {
                    case 1:
                        ShowStudentsByCourseScreen();
                        Pause();
                        break;
                    case 2:
                        ShowCoursesByStudentScreen();
                        Pause();
                        break;
                    case 3:
                        ShowStudentsByTeacherScreen();
                        Pause();
                        break;
                    case 4:
                        ShowCoursesByTeacherScreen();
                        Pause();
                        break;
                    case 5:
                        ShowStudentSchedulesScreen();
                        Pause();
                        break;
                    case 6:
                        ShowTeacherSchedulesScreen();
                        Pause();
                        break;
                    case 7:
                        ShowCourseProfileScreen();
                        Pause();
                        break;
                    case 0:
                        back = true;
                        break;
                }
            }
        }

        private static void ShowStudentsByCourseScreen()
        {
            ShowTitle("HỌC VIÊN THEO KHÓA HỌC");
            string courseId = InputHelper.ReadSafeId("Nhập mã khóa học: ");
            Course course = CourseService.GetById(courseId);
            if (course == null)
            {
                Console.WriteLine("Khóa học không tồn tại.");
                return;
            }

            Teacher teacher = TeacherService.GetById(course.TeacherId);
            Console.WriteLine("Khóa học: {0} - {1}", course.CourseId, course.CourseName);
            Console.WriteLine("Giáo viên: {0}", teacher == null ? "(không tìm thấy)" : teacher.FullName);
            Console.WriteLine("Học phí: {0:0}", course.Fee);
            Console.WriteLine();

            List<Student> students = RelationshipService.GetStudentsByCourse(course.CourseId, StudentService, CourseService);
            StudentService.DisplayStudents(students);
        }

        private static void ShowCoursesByStudentScreen()
        {
            ShowTitle("KHÓA HỌC CỦA HỌC VIÊN");
            string studentId = InputHelper.ReadSafeId("Nhập mã học viên: ");
            Student student = StudentService.GetById(studentId);
            if (student == null)
            {
                Console.WriteLine("Học viên không tồn tại.");
                return;
            }

            Console.WriteLine("Học viên: {0} - {1}", student.Id, student.FullName);
            Console.WriteLine();

            List<Course> courses = RelationshipService.GetCoursesByStudent(student.Id, StudentService, CourseService);
            DisplayCoursesWithTeacher(courses);

            Console.WriteLine();
            Console.WriteLine("Lịch học của học viên:");
            ScheduleService.DisplaySchedules(RelationshipService.GetSchedulesByStudent(student.Id, StudentService, CourseService, ScheduleService));
        }

        private static void ShowStudentsByTeacherScreen()
        {
            ShowTitle("HỌC VIÊN CỦA GIÁO VIÊN");
            string teacherId = InputHelper.ReadSafeId("Nhập mã giáo viên: ");
            Teacher teacher = TeacherService.GetById(teacherId);
            if (teacher == null)
            {
                Console.WriteLine("Giáo viên không tồn tại.");
                return;
            }

            Console.WriteLine("Giáo viên: {0} - {1}", teacher.Id, teacher.FullName);
            Console.WriteLine("Chuyên môn: {0}", teacher.Specialization);
            Console.WriteLine();

            Console.WriteLine("Các khóa học đang phụ trách:");
            DisplayCoursesWithTeacher(RelationshipService.GetCoursesByTeacher(teacher.Id, CourseService));
            Console.WriteLine();

            Console.WriteLine("Danh sách học viên của giáo viên:");
            StudentService.DisplayStudents(RelationshipService.GetStudentsByTeacher(teacher.Id, StudentService, CourseService));
        }

        private static void ShowCoursesByTeacherScreen()
        {
            ShowTitle("KHÓA HỌC CỦA GIÁO VIÊN");
            string teacherId = InputHelper.ReadSafeId("Nhập mã giáo viên: ");
            Teacher teacher = TeacherService.GetById(teacherId);
            if (teacher == null)
            {
                Console.WriteLine("Giáo viên không tồn tại.");
                return;
            }

            Console.WriteLine("Giáo viên: {0} - {1}", teacher.Id, teacher.FullName);
            Console.WriteLine();
            DisplayCoursesWithTeacher(RelationshipService.GetCoursesByTeacher(teacher.Id, CourseService));
        }

        private static void ShowStudentSchedulesScreen()
        {
            ShowTitle("LỊCH HỌC CỦA HỌC VIÊN");
            string studentId = InputHelper.ReadSafeId("Nhập mã học viên: ");
            Student student = StudentService.GetById(studentId);
            if (student == null)
            {
                Console.WriteLine("Học viên không tồn tại.");
                return;
            }

            Console.WriteLine("Học viên: {0} - {1}", student.Id, student.FullName);
            Console.WriteLine();
            DisplaySchedulesWithCourse(RelationshipService.GetSchedulesByStudent(student.Id, StudentService, CourseService, ScheduleService));
        }

        private static void ShowTeacherSchedulesScreen()
        {
            ShowTitle("LỊCH DẠY CỦA GIÁO VIÊN");
            string teacherId = InputHelper.ReadSafeId("Nhập mã giáo viên: ");
            Teacher teacher = TeacherService.GetById(teacherId);
            if (teacher == null)
            {
                Console.WriteLine("Giáo viên không tồn tại.");
                return;
            }

            Console.WriteLine("Giáo viên: {0} - {1}", teacher.Id, teacher.FullName);
            Console.WriteLine();
            DisplaySchedulesWithCourse(RelationshipService.GetSchedulesByTeacher(teacher.Id, CourseService, ScheduleService));
        }

        private static void ShowCourseProfileScreen()
        {
            ShowTitle("HỒ SƠ TỔNG HỢP KHÓA HỌC");
            string courseId = InputHelper.ReadSafeId("Nhập mã khóa học: ");
            Course course = CourseService.GetById(courseId);
            if (course == null)
            {
                Console.WriteLine("Khóa học không tồn tại.");
                return;
            }

            Teacher teacher = TeacherService.GetById(course.TeacherId);
            List<Student> students = RelationshipService.GetStudentsByCourse(course.CourseId, StudentService, CourseService);
            List<Schedule> schedules = ScheduleService.GetByCourseId(course.CourseId);
            List<Assignment> assignments = AssignmentService.GetByCourseId(course.CourseId);

            Console.WriteLine("Mã khóa học: {0}", course.CourseId);
            Console.WriteLine("Tên khóa học: {0}", course.CourseName);
            Console.WriteLine("Giáo viên: {0}", teacher == null ? "(không tìm thấy)" : teacher.FullName);
            Console.WriteLine("Học phí: {0:0}", course.Fee);
            Console.WriteLine("Thời lượng: {0}", course.Duration);
            Console.WriteLine("Số học viên: {0}", students.Count);
            Console.WriteLine("Doanh thu dự kiến: {0:0}", course.Fee * students.Count);

            Console.WriteLine();
            Console.WriteLine("Danh sách học viên:");
            StudentService.DisplayStudents(students);

            Console.WriteLine();
            Console.WriteLine("Lịch học:");
            ScheduleService.DisplaySchedules(schedules);

            Console.WriteLine();
            Console.WriteLine("Bài tập:");
            AssignmentService.DisplayAssignments(assignments);
        }

        private static void DisplayCoursesWithTeacher(List<Course> courses)
        {
            if (courses == null || courses.Count == 0)
            {
                Console.WriteLine("Không có khóa học nào.");
                return;
            }

            Console.WriteLine("{0,-10} {1,-28} {2,-22} {3,12} {4,8} {5,14}",
                "Mã", "Tên khóa học", "Giáo viên", "Học phí", "HV", "Doanh thu");
            Console.WriteLine(new string('-', 100));

            for (int i = 0; i < courses.Count; i++)
            {
                Teacher teacher = TeacherService.GetById(courses[i].TeacherId);
                Console.WriteLine("{0,-10} {1,-28} {2,-22} {3,12:0} {4,8} {5,14:0}",
                    courses[i].CourseId,
                    courses[i].CourseName,
                    teacher == null ? "(không tìm thấy)" : teacher.FullName,
                    courses[i].Fee,
                    courses[i].StudentIds.Count,
                    courses[i].Fee * courses[i].StudentIds.Count);
            }
        }

        private static void DisplaySchedulesWithCourse(List<Schedule> schedules)
        {
            if (schedules == null || schedules.Count == 0)
            {
                Console.WriteLine("Không có lịch nào.");
                return;
            }

            Console.WriteLine("{0,-10} {1,-10} {2,-28} {3,-12} {4,-15} {5,-10}",
                "Mã lịch", "Khóa", "Tên khóa học", "Ngày", "Khung giờ", "Phòng");
            Console.WriteLine(new string('-', 92));

            for (int i = 0; i < schedules.Count; i++)
            {
                Course course = CourseService.GetById(schedules[i].CourseId);
                Console.WriteLine("{0,-10} {1,-10} {2,-28} {3,-12} {4,-15} {5,-10}",
                    schedules[i].ScheduleId,
                    schedules[i].CourseId,
                    course == null ? "(không tìm thấy)" : course.CourseName,
                    schedules[i].DayOfWeek,
                    schedules[i].TimeSlot,
                    schedules[i].Room);
            }
        }

        private static void ShowReportScreen()
        {
            ShowTitle("THỐNG KÊ BÁO CÁO");
            Console.WriteLine("Tổng số học viên: {0}", StudentService.Students.Count);
            Console.WriteLine("Tổng số giáo viên: {0}", TeacherService.Teachers.Count);
            Console.WriteLine("Tổng số khóa học: {0}", CourseService.Courses.Count);
            Console.WriteLine("Tổng số lịch học: {0}", ScheduleService.Schedules.Count);
            Console.WriteLine("Tổng doanh thu dự kiến từ học phí: {0:0}", CalculateExpectedRevenue());
            Console.WriteLine();

            Console.WriteLine("DANH SÁCH HỌC VIÊN THEO KHÓA HỌC");
            Console.WriteLine(new string('-', 45));
            for (int i = 0; i < CourseService.Courses.Count; i++)
            {
                Course course = CourseService.Courses[i];
                Console.WriteLine("{0} - {1}", course.CourseId, course.CourseName);
                if (course.StudentIds.Count == 0)
                {
                    Console.WriteLine("  Chưa có học viên.");
                }
                else
                {
                    for (int j = 0; j < course.StudentIds.Count; j++)
                    {
                        Student student = StudentService.GetById(course.StudentIds[j]);
                        Console.WriteLine("  - {0} - {1}", course.StudentIds[j], student == null ? "(không tìm thấy)" : student.FullName);
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("KHÓA HỌC CÓ NHIỀU HỌC VIÊN NHẤT");
            Console.WriteLine(new string('-', 45));
            CourseService.DisplayCourses(CourseService.GetMostPopularCourses());
        }

        private static double CalculateExpectedRevenue()
        {
            double total = 0;
            for (int i = 0; i < CourseService.Courses.Count; i++)
            {
                total += CourseService.Courses[i].Fee * CourseService.Courses[i].StudentIds.Count;
            }

            return total;
        }

        private static void ReadAttendancePair(out int attendanceCount, out int totalSessions, bool allowZeroTotal)
        {
            while (true)
            {
                attendanceCount = InputHelper.ReadInt("Nhập số buổi có mặt: ", 0, 10000);
                int minTotal = allowZeroTotal ? 0 : 1;
                totalSessions = InputHelper.ReadInt("Nhập tổng số buổi: ", minTotal, 10000);

                if (attendanceCount <= totalSessions)
                {
                    return;
                }

                Console.WriteLine("Số buổi có mặt không được lớn hơn tổng số buổi.");
            }
        }

        private static void LoadAllData(bool showResult)
        {
            if (showResult)
            {
                ShowTitle("ĐỌC DỮ LIỆU TỪ CSV");
            }

            StudentService.SetStudents(StudentFileService.Load(GetDataPath("students.csv")));
            TeacherService.SetTeachers(TeacherFileService.Load(GetDataPath("teachers.csv")));
            CourseService.SetCourses(CourseFileService.Load(GetDataPath("courses.csv")));
            ScheduleService.SetSchedules(ScheduleFileService.Load(GetDataPath("schedules.csv")));
            EnrollmentService.SetEnrollments(EnrollmentFileService.Load(GetDataPath("enrollments.csv")));
            AssignmentService.SetAssignments(AssignmentFileService.Load(GetDataPath("assignments.csv")));

            NormalizeLoadedData();
            EnrollmentService.SyncRelations(StudentService, CourseService);
            ScheduleService.RebuildCourseSchedules(CourseService);

            if (showResult)
            {
                Console.WriteLine("Đã đọc {0} học viên.", StudentService.Students.Count);
                Console.WriteLine("Đã đọc {0} giáo viên.", TeacherService.Teachers.Count);
                Console.WriteLine("Đã đọc {0} khóa học.", CourseService.Courses.Count);
                Console.WriteLine("Đã đọc {0} lịch học.", ScheduleService.Schedules.Count);
                Console.WriteLine("Đã đọc {0} đăng ký.", EnrollmentService.Enrollments.Count);
                Console.WriteLine("Đã đọc {0} bài tập.", AssignmentService.Assignments.Count);
            }
        }

        private static void NormalizeLoadedData()
        {
            NormalizeStudents();
            NormalizeTeachers();
            NormalizeCourses();
            NormalizeSchedules();
            NormalizeEnrollments();
            NormalizeAssignments();
            CleanStudentAndCourseRelations();
        }

        private static void NormalizeStudents()
        {
            List<Student> validStudents = new List<Student>();
            for (int i = 0; i < StudentService.Students.Count; i++)
            {
                Student student = StudentService.Students[i];
                if (student != null
                    && StudentService.IsValidForCsv(student)
                    && !ContainsStudent(validStudents, student.Id))
                {
                    validStudents.Add(student);
                }
                else
                {
                    Console.WriteLine("Cảnh báo: Bỏ qua học viên CSV không hợp lệ hoặc trùng ID.");
                }
            }

            StudentService.SetStudents(validStudents);
        }

        private static void NormalizeTeachers()
        {
            List<Teacher> validTeachers = new List<Teacher>();
            for (int i = 0; i < TeacherService.Teachers.Count; i++)
            {
                Teacher teacher = TeacherService.Teachers[i];
                if (teacher != null
                    && TeacherService.IsValidForCsv(teacher)
                    && !ContainsTeacher(validTeachers, teacher.Id))
                {
                    validTeachers.Add(teacher);
                }
                else
                {
                    Console.WriteLine("Cảnh báo: Bỏ qua giáo viên CSV không hợp lệ hoặc trùng ID.");
                }
            }

            TeacherService.SetTeachers(validTeachers);
        }

        private static void NormalizeCourses()
        {
            List<Course> validCourses = new List<Course>();
            for (int i = 0; i < CourseService.Courses.Count; i++)
            {
                Course course = CourseService.Courses[i];
                if (course != null
                    && CourseService.IsValidForCsv(course, TeacherService)
                    && !ContainsCourse(validCourses, course.CourseId))
                {
                    validCourses.Add(course);
                }
                else
                {
                    Console.WriteLine("Cảnh báo: Bỏ qua khóa học CSV không hợp lệ, trùng ID hoặc giáo viên không tồn tại.");
                }
            }

            CourseService.SetCourses(validCourses);
        }

        private static void NormalizeSchedules()
        {
            List<Schedule> validSchedules = new List<Schedule>();
            for (int i = 0; i < ScheduleService.Schedules.Count; i++)
            {
                Schedule schedule = ScheduleService.Schedules[i];
                if (schedule == null
                    || !ScheduleService.IsValidForCsv(schedule, CourseService)
                    || ContainsSchedule(validSchedules, schedule.ScheduleId)
                    || HasScheduleConflict(validSchedules, schedule))
                {
                    Console.WriteLine("Cảnh báo: Bỏ qua lịch học CSV không hợp lệ, trùng ID, trùng lịch hoặc khóa học không tồn tại.");
                    continue;
                }

                validSchedules.Add(schedule);
            }

            ScheduleService.SetSchedules(validSchedules);
        }

        private static void NormalizeEnrollments()
        {
            List<Enrollment> validEnrollments = new List<Enrollment>();
            for (int i = 0; i < EnrollmentService.Enrollments.Count; i++)
            {
                Enrollment enrollment = EnrollmentService.Enrollments[i];
                if (enrollment == null
                    || !InputHelper.IsValidId(enrollment.EnrollmentId)
                    || StudentService.GetById(enrollment.StudentId) == null
                    || CourseService.GetById(enrollment.CourseId) == null
                    || ContainsEnrollmentId(validEnrollments, enrollment.EnrollmentId)
                    || ContainsStudentCourseEnrollment(validEnrollments, enrollment.StudentId, enrollment.CourseId))
                {
                    Console.WriteLine("Cảnh báo: Bỏ qua đăng ký CSV không hợp lệ, trùng hoặc tham chiếu sai.");
                    continue;
                }

                validEnrollments.Add(enrollment);
            }

            EnrollmentService.SetEnrollments(validEnrollments);
        }

        private static void NormalizeAssignments()
        {
            List<Assignment> validAssignments = new List<Assignment>();
            for (int i = 0; i < AssignmentService.Assignments.Count; i++)
            {
                Assignment assignment = AssignmentService.Assignments[i];
                if (assignment == null
                    || !InputHelper.IsValidId(assignment.AssignmentId)
                    || CourseService.GetById(assignment.CourseId) == null
                    || string.IsNullOrWhiteSpace(assignment.Title)
                    || assignment.Questions == null
                    || assignment.Questions.Count == 0
                    || ContainsAssignment(validAssignments, assignment.AssignmentId))
                {
                    Console.WriteLine("Cảnh báo: Bỏ qua bài tập CSV không hợp lệ, trùng ID hoặc khóa học không tồn tại.");
                    continue;
                }

                validAssignments.Add(assignment);
            }

            AssignmentService.SetAssignments(validAssignments);
        }

        private static void CleanStudentAndCourseRelations()
        {
            for (int i = 0; i < StudentService.Students.Count; i++)
            {
                Student student = StudentService.Students[i];
                for (int j = student.CourseIds.Count - 1; j >= 0; j--)
                {
                    if (CourseService.GetById(student.CourseIds[j]) == null)
                    {
                        student.CourseIds.RemoveAt(j);
                    }
                }
            }

            for (int i = 0; i < CourseService.Courses.Count; i++)
            {
                Course course = CourseService.Courses[i];
                for (int j = course.StudentIds.Count - 1; j >= 0; j--)
                {
                    if (StudentService.GetById(course.StudentIds[j]) == null)
                    {
                        course.StudentIds.RemoveAt(j);
                    }
                }
            }
        }

        private static bool ContainsStudent(List<Student> students, string studentId)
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

        private static bool ContainsTeacher(List<Teacher> teachers, string teacherId)
        {
            for (int i = 0; i < teachers.Count; i++)
            {
                if (string.Equals(teachers[i].Id, teacherId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsCourse(List<Course> courses, string courseId)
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

        private static bool ContainsSchedule(List<Schedule> schedules, string scheduleId)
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

        private static bool HasScheduleConflict(List<Schedule> schedules, Schedule schedule)
        {
            for (int i = 0; i < schedules.Count; i++)
            {
                if (schedules[i].IsConflict(schedule))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsEnrollmentId(List<Enrollment> enrollments, string enrollmentId)
        {
            for (int i = 0; i < enrollments.Count; i++)
            {
                if (string.Equals(enrollments[i].EnrollmentId, enrollmentId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsStudentCourseEnrollment(List<Enrollment> enrollments, string studentId, string courseId)
        {
            for (int i = 0; i < enrollments.Count; i++)
            {
                if (string.Equals(enrollments[i].StudentId, studentId, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(enrollments[i].CourseId, courseId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsAssignment(List<Assignment> assignments, string assignmentId)
        {
            for (int i = 0; i < assignments.Count; i++)
            {
                if (string.Equals(assignments[i].AssignmentId, assignmentId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static void SaveAllData(bool showResult)
        {
            if (showResult)
            {
                ShowTitle("GHI DỮ LIỆU RA CSV");
            }

            StudentFileService.Save(GetDataPath("students.csv"), StudentService.Students);
            TeacherFileService.Save(GetDataPath("teachers.csv"), TeacherService.Teachers);
            CourseFileService.Save(GetDataPath("courses.csv"), CourseService.Courses);
            ScheduleFileService.Save(GetDataPath("schedules.csv"), ScheduleService.Schedules);
            EnrollmentFileService.Save(GetDataPath("enrollments.csv"), EnrollmentService.Enrollments);
            AssignmentFileService.Save(GetDataPath("assignments.csv"), AssignmentService.Assignments);

            if (showResult)
            {
                Console.WriteLine("Ghi dữ liệu CSV thành công.");
            }
        }

        private static void SeedSampleDataIfNeeded()
        {
            if (StudentService.Students.Count > 0 || TeacherService.Teachers.Count > 0 || CourseService.Courses.Count > 0)
            {
                return;
            }

            string message;
            Student s1 = new Student("S001", "Nguyễn Văn An", "0901111111", "an@example.com", new DateTime(2002, 5, 12));
            s1.AttendanceCount = 8;
            s1.TotalSessions = 10;
            Student s2 = new Student("S002", "Trần Thị Bình", "0902222222", "binh@example.com", new DateTime(2003, 7, 20));
            s2.AttendanceCount = 7;
            s2.TotalSessions = 10;
            Student s3 = new Student("S003", "Lê Minh Cường", "0903333333", "cuong@example.com", new DateTime(2001, 11, 2));

            StudentService.AddStudent(s1, out message);
            StudentService.AddStudent(s2, out message);
            StudentService.AddStudent(s3, out message);

            TeacherService.AddTeacher(new Teacher("T001", "Phạm Thu Hà", "0911111111", "ha@example.com", "IELTS", 500000, 20), out message);
            TeacherService.AddTeacher(new Teacher("T002", "Nguyễn Quốc Huy", "0922222222", "huy@example.com", "TOEIC", 400000, 18), out message);

            CourseService.AddCourse(new Course("C001", "IELTS Foundation", 3500000, "3 months", "T001"), TeacherService, out message);
            CourseService.AddCourse(new Course("C002", "TOEIC 650+", 2500000, "2 months", "T002"), TeacherService, out message);
            CourseService.AddCourse(new Course("C003", "English Communication", 2000000, "2 months", "T001"), TeacherService, out message);

            ScheduleService.AddSchedule(new Schedule("SCH001", "C001", "Monday", "18:00-20:00", "Room A"), CourseService, out message);
            ScheduleService.AddSchedule(new Schedule("SCH002", "C002", "Wednesday", "18:00-20:00", "Room B"), CourseService, out message);

            EnrollmentService.RegisterStudent("S001", "C001", StudentService, CourseService, out message);
            Assignment assignment = AssignmentService.GenerateAssignment("C001", "Sample English Quiz");
            Course course = CourseService.GetById("C001");
            if (course != null)
            {
                NotificationService.SendCourseNotification(course, StudentService.Students, "Thông báo mẫu: Lịch học C001 vào Monday 18:00-20:00 tại Room A.");
                NotificationService.SendCourseNotification(course, StudentService.Students, "Bài tập mẫu đã được tạo: " + assignment.Title + ".");
            }

            SaveAllData(false);
        }

        private static void EnsureSampleNotificationInMemory()
        {
            Student student = StudentService.GetById("S001");
            Course course = CourseService.GetById("C001");
            if (student == null || course == null || student.Notifications.Count > 0)
            {
                return;
            }

            NotificationService.SendCourseNotification(
                course,
                StudentService.Students,
                "Thông báo mẫu: Lịch học C001 vào Monday 18:00-20:00 tại Room A.");
        }

        private static string GetDataPath(string fileName)
        {
            string dataDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Data"));
            if (!Directory.Exists(dataDirectory))
            {
                Directory.CreateDirectory(dataDirectory);
            }

            return Path.Combine(dataDirectory, fileName);
        }

        private static void ShowTitle(string title)
        {
            SafeClear();
            Console.WriteLine("===== {0} =====", title);
            Console.WriteLine();
        }

        private static void SafeClear()
        {
            try
            {
                Console.Clear();
            }
            catch
            {
                // Console.Clear can fail when the program is tested with redirected input/output.
            }
        }

        private static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
            try
            {
                Console.ReadKey();
            }
            catch
            {
                Console.ReadLine();
            }
        }
    }
}
