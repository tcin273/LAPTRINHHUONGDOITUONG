# Flowchart

## 1. Luồng Menu Chính
```mermaid
flowchart TD
    A["Bắt đầu chương trình"] --> B["Đọc CSV và seed dữ liệu mẫu nếu cần"]
    B --> C["Hiển thị menu chính"]
    C --> D{"Người dùng chọn chức năng"}
    D -->|1-14| E["Mở màn hình chức năng tương ứng"]
    E --> F["Xử lý nhập liệu và nghiệp vụ"]
    F --> G["Hiển thị kết quả"]
    G --> C
    D -->|0| H["Ghi CSV và thoát"]
```

## 2. Luồng Thêm Học Viên
```mermaid
flowchart TD
    A["Chọn thêm học viên"] --> B["Nhập mã học viên"]
    B --> C{"Mã rỗng hoặc trùng?"}
    C -->|Có| D["Báo lỗi và dừng"]
    C -->|Không| E["Nhập họ tên, ngày sinh, điện thoại, email"]
    E --> F{"Dữ liệu hợp lệ?"}
    F -->|Không| E
    F -->|Có| G["Tạo object Student"]
    G --> H["Thêm vào StudentService"]
    H --> I["Thông báo thành công"]
```

## 3. Luồng Đăng Ký Học Viên Vào Khóa Học
```mermaid
flowchart TD
    A["Chọn đăng ký học viên"] --> B["Nhập mã học viên"]
    B --> C{"Học viên tồn tại?"}
    C -->|Không| D["Báo lỗi"]
    C -->|Có| E["Nhập mã khóa học"]
    E --> F{"Khóa học tồn tại?"}
    F -->|Không| G["Báo lỗi"]
    F -->|Có| H{"Đã đăng ký khóa này?"}
    H -->|Có| I["Báo lỗi đăng ký trùng"]
    H -->|Không| J["Thêm StudentId vào Course"]
    J --> K["Thêm CourseId vào Student"]
    K --> L["Tạo Enrollment"]
    L --> M["Thông báo thành công"]
```

## 4. Luồng Thêm Lịch Học Và Kiểm Tra Trùng Lịch
```mermaid
flowchart TD
    A["Chọn thêm lịch học"] --> B["Nhập mã lịch, mã khóa, ngày, giờ, phòng"]
    B --> C{"Mã lịch trùng?"}
    C -->|Có| D["Báo lỗi"]
    C -->|Không| E{"Khóa học tồn tại?"}
    E -->|Không| F["Báo lỗi"]
    E -->|Có| G{"Trùng ngày, giờ, phòng?"}
    G -->|Có| H["Báo lịch trùng và không thêm"]
    G -->|Không| I["Thêm lịch vào danh sách"]
    I --> J["Gắn lịch vào Course.Schedules"]
    J --> K["Thông báo thành công"]
```

## 5. Luồng Sinh Bài Tập
```mermaid
flowchart TD
    A["Chọn sinh bài tập"] --> B["Nhập mã khóa học"]
    B --> C{"Khóa học tồn tại?"}
    C -->|Không| D["Báo lỗi"]
    C -->|Có| E{"Khóa có học viên?"}
    E -->|Không| F["Báo lỗi"]
    E -->|Có| G["Nhập tiêu đề bài tập"]
    G --> H["Sinh ít nhất 5 câu hỏi mẫu"]
    H --> I["Lưu Assignment"]
    I --> J["Gửi thông báo cho học viên trong khóa"]
```

## 6. Luồng Làm Bài Và Chấm Điểm
```mermaid
flowchart TD
    A["Chọn làm bài"] --> B["Nhập mã học viên"]
    B --> C{"Học viên tồn tại?"}
    C -->|Không| D["Báo lỗi"]
    C -->|Có| E["Nhập mã khóa học"]
    E --> F{"Học viên đã đăng ký?"}
    F -->|Không| G["Báo lỗi"]
    F -->|Có| H{"Có bài tập?"}
    H -->|Không| I["Báo chưa có bài tập"]
    H -->|Có| J["Chọn bài tập"]
    J --> K["Hiển thị từng câu hỏi"]
    K --> L{"Đáp án A/B/C/D hợp lệ?"}
    L -->|Không| K
    L -->|Có| M["Tính số câu đúng"]
    M --> N["Tính điểm = đúng / tổng * 10"]
    N --> O["Hiển thị kết quả"]
```

## 7. Luồng Đọc/Ghi CSV
```mermaid
flowchart TD
    A["Chọn đọc hoặc ghi CSV"] --> B{"Đọc hay ghi?"}
    B -->|Đọc| C["Tạo thư mục/file nếu chưa có"]
    C --> D["Đọc từng dòng CSV"]
    D --> E{"Dòng đúng định dạng?"}
    E -->|Không| F["Bỏ qua và cảnh báo"]
    E -->|Có| G["Chuyển thành object"]
    G --> H["Load vào List"]
    B -->|Ghi| I["Tạo thư mục Data nếu chưa có"]
    I --> J["Ghi header"]
    J --> K["Ghi từng object bằng ToCsv"]
    K --> L["Thông báo thành công"]
```

## 8. Luồng Tra Cứu Liên Kết Dữ Liệu
```mermaid
flowchart TD
    A["Chọn menu 15"] --> B["Hiển thị menu tra cứu liên kết"]
    B --> C{"Chọn loại tra cứu"}
    C -->|Khóa học| D["Nhập CourseId"]
    D --> E["Lấy Course"]
    E --> F["Lấy Teacher Student Schedule Assignment liên quan"]
    C -->|Học viên| G["Nhập StudentId"]
    G --> H["Lấy Student.CourseIds"]
    H --> I["Lấy Course và Schedule của học viên"]
    C -->|Giáo viên| J["Nhập TeacherId"]
    J --> K["Lấy Course theo TeacherId"]
    K --> L["Lấy Student và Schedule qua các Course"]
    F --> M["Hiển thị bảng kết quả"]
    I --> M
    L --> M
```
