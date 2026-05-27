# Quản Lý Trung Tâm Tiếng Anh

## 1. Mục Tiêu

Project Console App C# dùng để quản lý nghiệp vụ cơ bản của một trung tâm tiếng Anh:

- Quản lý học viên.
- Quản lý giáo viên.
- Quản lý khóa học.
- Đăng ký học viên vào khóa học.
- Quản lý lịch học và cảnh báo trùng lịch.
- Sinh bài tập trắc nghiệm và chấm điểm tự động.
- Gửi thông báo lịch học/bài tập cho học viên.
- Đọc và ghi dữ liệu bằng file CSV.
- Thống kê báo cáo cơ bản.

Project được xây dựng theo hướng dễ hiểu cho sinh viên học lập trình hướng đối tượng.

## 2. Công Nghệ Sử Dụng

- Ngôn ngữ: C#
- Loại project: Console App
- Framework: .NET Framework 4.7.2
- Lưu trữ dữ liệu: file CSV trong thư mục `Data`
- Không dùng database
- Không dùng Entity Framework
- Không dùng thư viện ngoài

## 3. Cấu Trúc Thư Mục

```text
EnglishCenterManagement
|-- Program.cs
|-- Models
|   |-- Person.cs
|   |-- Student.cs
|   |-- Teacher.cs
|   |-- Course.cs
|   |-- Schedule.cs
|   |-- Question.cs
|   |-- Assignment.cs
|   |-- Notification.cs
|   `-- Enrollment.cs
|-- Interfaces
|   |-- IFileService.cs
|   |-- IDisplayable.cs
|   |-- IObserver.cs
|   `-- ISubject.cs
|-- Services
|   |-- StudentService.cs
|   |-- TeacherService.cs
|   |-- CourseService.cs
|   |-- ScheduleService.cs
|   |-- AssignmentService.cs
|   |-- EnrollmentService.cs
|   |-- NotificationService.cs
|   |-- CsvFileService.cs
|   `-- InputHelper.cs
|-- Data
|   |-- students.csv
|   |-- teachers.csv
|   |-- courses.csv
|   |-- schedules.csv
|   |-- enrollments.csv
|   `-- assignments.csv
|-- README.md
|-- FLOWCHART.md
|-- CLASS_DIAGRAM.md
`-- TEST_CASES.md
```

## 4. Kiến Thức OOP Đã Áp Dụng

- Class và Object: `Student`, `Teacher`, `Course`, `Schedule`, `Assignment`.
- Method, Property, Constructor, Static: dùng trong model, service và `InputHelper`.
- Đóng gói: `Person` dùng field private và property public.
- Nạp chồng: `Assignment.CalculateScore(List<string>)` và `Assignment.CalculateScore(int, int)`.
- Kế thừa: `Student` và `Teacher` kế thừa `Person`.
- Đa hình: `Student` và `Teacher` override `DisplayInfo()` và `ToCsv()`.
- Abstract class: `Person` là lớp cha trừu tượng.
- Interface: `IFileService<T>`, `IDisplayable`, `IObserver`, `ISubject`.
- Aggregation: `Course` quản lý danh sách mã học viên `StudentIds`.
- Design Pattern: Observer để gửi thông báo cho học viên.
- CSV: đọc/ghi dữ liệu bằng service riêng.

## 5. Kế Thừa Trong Project

Project có lớp cha trừu tượng `Person`. Đây là lớp đại diện cho thông tin chung của con người trong trung tâm.

`Person` gồm các thuộc tính chung:

- `Id`
- `FullName`
- `Phone`
- `Email`

`Person` có các method:

- `DisplayInfo()`: abstract method, bắt buộc lớp con phải tự định nghĩa cách hiển thị.
- `ToCsv()`: virtual method, lớp con có thể override để ghi thêm dữ liệu riêng.

Hai lớp `Student` và `Teacher` kế thừa từ `Person`:

```mermaid
classDiagram
    class Person {
        <<abstract>>
        -string _id
        -string _fullName
        -string _phone
        -string _email
        +string Id
        +string FullName
        +string Phone
        +string Email
        +DisplayInfo()*
        +ToCsv() string
    }

    class Student {
        +DateTime DateOfBirth
        +int AttendanceCount
        +int TotalSessions
        +List~string~ CourseIds
        +List~string~ Notifications
        +CalculateAttendanceScore() double
        +ReceiveNotification(string message)
        +DisplayInfo()
        +ToCsv() string
    }

    class Teacher {
        +string Specialization
        +double SalaryPerSession
        +int TotalTeachingSessions
        +CalculateSalary() double
        +DisplayInfo()
        +ToCsv() string
    }

    Person <|-- Student
    Person <|-- Teacher
```

### 5.1. Vì sao cần kế thừa?

`Student` và `Teacher` đều có thông tin chung như mã, họ tên, số điện thoại, email. Nếu viết riêng ở từng class thì bị lặp code. Vì vậy project đưa các thông tin chung vào `Person`, sau đó cho `Student` và `Teacher` kế thừa lại.

### 5.2. Student kế thừa Person như thế nào?

`Student` dùng lại các thuộc tính của `Person`, đồng thời bổ sung thông tin riêng của học viên:

- `DateOfBirth`: ngày sinh.
- `AttendanceCount`: số buổi có mặt.
- `TotalSessions`: tổng số buổi.
- `CourseIds`: danh sách khóa học đã đăng ký.
- `Notifications`: danh sách thông báo đã nhận.

`Student` override:

- `DisplayInfo()` để hiển thị thông tin học viên.
- `ToCsv()` để ghi thêm ngày sinh, chuyên cần và danh sách khóa học.

`Student` còn có method riêng:

- `CalculateAttendanceScore()` tính điểm chuyên cần.
- `ReceiveNotification()` nhận thông báo theo Observer Pattern.

### 5.3. Teacher kế thừa Person như thế nào?

`Teacher` dùng lại các thuộc tính của `Person`, đồng thời bổ sung thông tin riêng của giáo viên:

- `Specialization`: chuyên môn.
- `SalaryPerSession`: lương mỗi buổi.
- `TotalTeachingSessions`: tổng số buổi dạy.

`Teacher` override:

- `DisplayInfo()` để hiển thị thông tin giáo viên.
- `ToCsv()` để ghi thêm chuyên môn, lương mỗi buổi và số buổi dạy.

`Teacher` có method riêng:

- `CalculateSalary()` tính lương theo công thức:

```text
Lương = SalaryPerSession * TotalTeachingSessions
```

### 5.4. Đa hình thể hiện ở đâu?

Đa hình thể hiện ở việc cùng một method `DisplayInfo()` nhưng mỗi lớp hiển thị theo cách khác nhau:

- `Student.DisplayInfo()` hiển thị ngày sinh, số buổi học, điểm chuyên cần.
- `Teacher.DisplayInfo()` hiển thị chuyên môn, lương mỗi buổi, tổng lương.
- `Course.DisplayInfo()` hiển thị thông tin khóa học.
- `Schedule.DisplayInfo()` hiển thị thông tin lịch học.

Nhờ vậy chương trình có thể gọi cùng tên method nhưng kết quả phù hợp với từng loại object.

## 6. Quan Hệ Aggregation Giữa Course Và Student

Một khóa học có nhiều học viên. Một học viên cũng có thể học nhiều khóa học.

Trong project:

- `Course` không chứa trực tiếp object `Student`.
- `Course` chứa `List<string> StudentIds`.
- `Student` chứa `List<string> CourseIds`.

Cách làm này thể hiện quan hệ Aggregation vì khóa học chỉ quản lý danh sách mã học viên. Học viên vẫn tồn tại độc lập, kể cả khi khóa học bị xóa.

```mermaid
classDiagram
    class Course {
        +string CourseId
        +string CourseName
        +List~string~ StudentIds
        +AddStudent(string studentId) bool
        +RemoveStudent(string studentId) bool
        +IsStudentRegistered(string studentId) bool
    }

    class Student {
        +string Id
        +string FullName
        +List~string~ CourseIds
    }

    Course o-- Student : Aggregation
```

Khi đăng ký học viên vào khóa học:

1. Kiểm tra học viên có tồn tại không.
2. Kiểm tra khóa học có tồn tại không.
3. Kiểm tra học viên đã đăng ký khóa này chưa.
4. Thêm `Student.Id` vào `Course.StudentIds`.
5. Thêm `Course.CourseId` vào `Student.CourseIds`.
6. Tạo một bản ghi `Enrollment`.

## 7. Observer Pattern Trong Project

Observer Pattern được dùng để gửi thông báo lịch học hoặc bài tập cho học viên trong một khóa học.

```mermaid
classDiagram
    class IObserver {
        <<interface>>
        +ReceiveNotification(string message)
    }

    class ISubject {
        <<interface>>
        +Attach(IObserver observer)
        +Detach(IObserver observer)
        +Notify(string message)
    }

    class Student {
        +List~string~ Notifications
        +ReceiveNotification(string message)
    }

    class NotificationService {
        -List~IObserver~ _observers
        +Attach(IObserver observer)
        +Detach(IObserver observer)
        +Notify(string message)
        +SendCourseNotification(...)
    }

    IObserver <|.. Student
    ISubject <|.. NotificationService
    NotificationService --> Student : Notify
```

Luồng gửi thông báo:

1. Admin nhập mã khóa học.
2. Chương trình tìm `Course`.
3. Lấy danh sách `StudentIds` trong khóa học.
4. Tìm object `Student` tương ứng.
5. `NotificationService.Attach(student)`.
6. `NotificationService.Notify(message)`.
7. Mỗi `Student` tự lưu thông báo vào `Notifications`.

## 8. Flowchart Trong Project

File `FLOWCHART.md` mô tả các luồng xử lý chính của chương trình bằng Mermaid flowchart. README tóm tắt lại như sau.

### 8.1. Flowchart menu chính

Luồng menu chính mô tả cách chương trình hoạt động từ lúc mở app đến lúc thoát.

```mermaid
flowchart TD
    A["Bắt đầu"] --> B["Đọc CSV và tạo dữ liệu mẫu nếu cần"]
    B --> C["Hiển thị menu chính"]
    C --> D{"Người dùng chọn chức năng"}
    D -->|1 đến 14| E["Mở màn hình chức năng"]
    E --> F["Xử lý nghiệp vụ"]
    F --> G["Hiển thị kết quả"]
    G --> C
    D -->|0| H["Ghi CSV và thoát"]
```

Ý nghĩa:

- Chương trình luôn bắt đầu bằng việc đọc dữ liệu từ CSV.
- Người dùng chọn chức năng bằng số.
- Sau khi xử lý xong một chức năng, chương trình quay lại menu chính.
- Khi chọn `0`, chương trình ghi dữ liệu ra CSV rồi thoát.

### 8.2. Flowchart thêm học viên

Luồng này mô tả chức năng thêm học viên mới.

```mermaid
flowchart TD
    A["Chọn thêm học viên"] --> B["Nhập mã học viên"]
    B --> C{"Mã rỗng hoặc trùng?"}
    C -->|Có| D["Báo lỗi"]
    C -->|Không| E["Nhập họ tên, ngày sinh, điện thoại, email"]
    E --> F{"Dữ liệu hợp lệ?"}
    F -->|Không| E
    F -->|Có| G["Tạo object Student"]
    G --> H["Thêm vào danh sách"]
    H --> I["Thông báo thành công"]
```

Điểm quan trọng:

- Không cho nhập mã rỗng.
- Không cho trùng mã học viên.
- Ngày sinh nhập sai định dạng thì yêu cầu nhập lại.
- Sau khi hợp lệ mới tạo object `Student`.

### 8.3. Flowchart đăng ký học viên vào khóa học

Luồng này mô tả quan hệ giữa `Student`, `Course` và `Enrollment`.

```mermaid
flowchart TD
    A["Nhập mã học viên"] --> B{"Học viên tồn tại?"}
    B -->|Không| C["Báo lỗi"]
    B -->|Có| D["Nhập mã khóa học"]
    D --> E{"Khóa học tồn tại?"}
    E -->|Không| F["Báo lỗi"]
    E -->|Có| G{"Đã đăng ký chưa?"}
    G -->|Có| H["Báo đăng ký trùng"]
    G -->|Không| I["Thêm StudentId vào Course"]
    I --> J["Thêm CourseId vào Student"]
    J --> K["Tạo Enrollment"]
    K --> L["Thông báo thành công"]
```

Điểm quan trọng:

- Học viên phải tồn tại.
- Khóa học phải tồn tại.
- Không cho đăng ký trùng cùng một khóa.
- Sau khi đăng ký, dữ liệu được đồng bộ ở cả học viên và khóa học.

### 8.4. Flowchart thêm lịch học và kiểm tra trùng lịch

Luồng này thể hiện thuật toán kiểm tra trùng lịch.

```mermaid
flowchart TD
    A["Nhập lịch học mới"] --> B{"Mã lịch trùng?"}
    B -->|Có| C["Báo lỗi"]
    B -->|Không| D{"Khóa học tồn tại?"}
    D -->|Không| E["Báo lỗi"]
    D -->|Có| F{"Trùng ngày, giờ, phòng?"}
    F -->|Có| G["Báo trùng lịch và không thêm"]
    F -->|Không| H["Thêm lịch học"]
    H --> I["Gắn lịch vào khóa học"]
```

Điều kiện trùng lịch:

```text
Trùng lịch nếu cùng DayOfWeek, TimeSlot và Room
```

Ví dụ:

- `SCH001`: Monday, 18:00-20:00, Room A
- `SCH010`: Monday, 18:00-20:00, Room A

Hai lịch này bị trùng vì cùng ngày, cùng giờ và cùng phòng.

### 8.5. Flowchart sinh bài tập trắc nghiệm

Luồng này mô tả module sinh bài tập tự động.

```mermaid
flowchart TD
    A["Nhập mã khóa học"] --> B{"Khóa học tồn tại?"}
    B -->|Không| C["Báo lỗi"]
    B -->|Có| D{"Khóa có học viên?"}
    D -->|Không| E["Báo lỗi"]
    D -->|Có| F["Nhập tiêu đề bài tập"]
    F --> G["Sinh 5 câu hỏi mẫu"]
    G --> H["Lưu Assignment"]
    H --> I["Gửi thông báo cho học viên"]
```

Điểm quan trọng:

- Chỉ sinh bài tập cho khóa học tồn tại.
- Khóa học cần có học viên để gửi thông báo.
- Bài tập có ít nhất 5 câu hỏi.
- Sau khi tạo bài tập, chương trình gửi thông báo bằng Observer Pattern.

### 8.6. Flowchart làm bài và chấm điểm

Luồng này mô tả cách học viên làm bài trắc nghiệm.

```mermaid
flowchart TD
    A["Nhập mã học viên"] --> B{"Học viên tồn tại?"}
    B -->|Không| C["Báo lỗi"]
    B -->|Có| D["Nhập mã khóa học"]
    D --> E{"Đã đăng ký khóa học?"}
    E -->|Không| F["Báo lỗi"]
    E -->|Có| G{"Có bài tập?"}
    G -->|Không| H["Báo chưa có bài tập"]
    G -->|Có| I["Hiển thị câu hỏi"]
    I --> J{"Đáp án A/B/C/D?"}
    J -->|Không| I
    J -->|Có| K["Tính số câu đúng"]
    K --> L["Tính điểm"]
    L --> M["Hiển thị kết quả"]
```

Công thức chấm điểm:

```text
Điểm = Số câu đúng / Tổng số câu * 10
```

Nếu nhập đáp án ngoài `A`, `B`, `C`, `D`, chương trình yêu cầu nhập lại.

### 8.7. Flowchart đọc và ghi CSV

Luồng này mô tả cách chương trình lưu dữ liệu không dùng database.

```mermaid
flowchart TD
    A["Chọn đọc hoặc ghi CSV"] --> B{"Đọc hay ghi?"}
    B -->|Đọc| C["Tạo file nếu chưa có"]
    C --> D["Đọc từng dòng"]
    D --> E{"Dòng hợp lệ?"}
    E -->|Không| F["Bỏ qua và cảnh báo"]
    E -->|Có| G["Chuyển thành object"]
    G --> H["Đưa vào danh sách"]
    B -->|Ghi| I["Ghi header"]
    I --> J["Ghi từng object bằng ToCsv"]
    J --> K["Thông báo thành công"]
```

Điểm quan trọng:

- Nếu file chưa tồn tại, chương trình tự tạo file.
- Nếu dòng CSV sai định dạng, chương trình bỏ qua dòng đó và không crash.
- Mỗi model có method `ToCsv()` hoặc `FromCsv()` để chuyển đổi dữ liệu.

## 9. Chức Năng Chính

- Quản lý học viên: thêm, sửa, xóa, tìm kiếm, hiển thị.
- Quản lý giáo viên: thêm, sửa, xóa, tìm kiếm, tính lương.
- Quản lý khóa học: thêm, sửa, xóa, tìm kiếm, hiển thị.
- Đăng ký học viên vào khóa học.
- Quản lý lịch học.
- Kiểm tra cảnh báo trùng lịch.
- Sinh bài tập trắc nghiệm.
- Làm bài và chấm điểm tự động.
- Gửi thông báo lịch học/bài tập.
- Đọc dữ liệu từ CSV.
- Ghi dữ liệu ra CSV.
- Thống kê báo cáo.

## 10. Công Thức Nghiệp Vụ

### 10.1. Tính lương giáo viên

```text
Lương = SalaryPerSession * TotalTeachingSessions
```

Ví dụ:

```text
SalaryPerSession = 500000
TotalTeachingSessions = 20
Lương = 500000 * 20 = 10000000
```

### 10.2. Tính điểm chuyên cần học viên

```text
Điểm chuyên cần = AttendanceCount / TotalSessions * 10
```

Nếu `TotalSessions = 0` thì điểm chuyên cần bằng `0`.

Ví dụ:

```text
AttendanceCount = 8
TotalSessions = 10
Điểm chuyên cần = 8 / 10 * 10 = 8
```

### 10.3. Chấm điểm bài tập

```text
Điểm = Số câu đúng / Tổng số câu * 10
```

Ví dụ:

```text
Số câu đúng = 4
Tổng số câu = 5
Điểm = 4 / 5 * 10 = 8
```

## 11. File CSV

Project lưu dữ liệu trong thư mục `Data`.

Các file CSV chính:

- `students.csv`: lưu học viên.
- `teachers.csv`: lưu giáo viên.
- `courses.csv`: lưu khóa học.
- `schedules.csv`: lưu lịch học.
- `enrollments.csv`: lưu đăng ký học viên vào khóa học.
- `assignments.csv`: lưu bài tập trắc nghiệm.

Ví dụ format `students.csv`:

```csv
Id,FullName,Phone,Email,DateOfBirth,AttendanceCount,TotalSessions,CourseIds
S001,Nguyễn Văn An,0901111111,an@example.com,2002-05-12,8,10,C001
```

## 12. Cách Chạy Trong Visual Studio

1. Mở file `EnglishCenterManagement.sln`.
2. Kiểm tra project đang target `.NET Framework 4.7.2`.
3. Chọn `Build > Build Solution`.
4. Nhấn `Ctrl + F5` để chạy Console App.
5. Nếu thư mục `Data` chưa có dữ liệu mẫu, chương trình sẽ tự tạo dữ liệu mẫu trong lần chạy đầu.

## 13. Hướng Dẫn Demo Nhanh

1. Chọn `1` để xem hoặc thêm học viên.
2. Chọn `2` để xem giáo viên và tính lương.
3. Chọn `3` để xem khóa học.
4. Chọn `4` để đăng ký học viên vào khóa học.
5. Chọn `5` để thêm lịch học và kiểm tra trùng lịch.
6. Chọn `7` để sinh bài tập trắc nghiệm.
7. Chọn `8` để làm bài và chấm điểm tự động.
8. Chọn `11` để gửi thông báo cho học viên trong khóa.
9. Chọn `13` để ghi dữ liệu ra CSV.
10. Chọn `14` để xem thống kê báo cáo.

## 14. Tài Liệu Đi Kèm

- `FLOWCHART.md`: chứa flowchart chi tiết cho từng luồng chức năng.
- `CLASS_DIAGRAM.md`: chứa class diagram mô tả quan hệ giữa các lớp.
- `TEST_CASES.md`: chứa bảng test case kiểm thử chương trình.

## 15. Chức Năng Liên Kết Giữa Các Model

Menu `15. Tra cứu liên kết dữ liệu` được bổ sung để thể hiện rõ quan hệ giữa các model trong bài toán thực tế.

Các chức năng gồm:

- Xem danh sách học viên theo khóa học: nhập `CourseId`, chương trình lấy `Course.StudentIds` rồi tìm thông tin từng `Student`.
- Xem danh sách khóa học của học viên: nhập `StudentId`, chương trình lấy `Student.CourseIds` rồi tìm từng `Course`.
- Xem danh sách học viên của giáo viên: nhập `TeacherId`, chương trình tìm các `Course` giáo viên phụ trách, sau đó gom học viên từ các khóa đó.
- Xem danh sách khóa học của giáo viên: nhập `TeacherId`, chương trình lọc khóa học theo `Course.TeacherId`.
- Xem lịch học của học viên: nhập `StudentId`, chương trình lấy các khóa học viên đã đăng ký rồi lấy `Schedule` theo từng khóa.
- Xem lịch dạy của giáo viên: nhập `TeacherId`, chương trình lấy các khóa giáo viên phụ trách rồi lấy lịch dạy theo từng khóa.
- Xem hồ sơ tổng hợp khóa học: hiển thị khóa học, giáo viên, học viên, lịch học, bài tập và doanh thu dự kiến.

Các chức năng này dùng `RelationshipService` để gom logic truy vấn quan hệ giữa `Student`, `Teacher`, `Course`, `Schedule`, `Enrollment` và `Assignment`.

## 16. Dữ Liệu Mẫu

Project đã có dữ liệu mẫu trực tiếp trong thư mục `Data`:

- 12 học viên.
- 6 giáo viên.
- 8 khóa học.
- 12 lịch học.
- 19 lượt đăng ký học viên vào khóa học.
- 4 bài tập trắc nghiệm mẫu.

Dữ liệu được thiết kế để demo được các quan hệ:

- Một khóa học có nhiều học viên.
- Một học viên học nhiều khóa.
- Một giáo viên dạy nhiều khóa.
- Một giáo viên có nhiều học viên thông qua các khóa học.
- Một học viên có lịch học từ nhiều khóa.
- Một giáo viên có lịch dạy từ nhiều khóa.
