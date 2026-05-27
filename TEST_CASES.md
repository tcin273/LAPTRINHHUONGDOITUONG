# Test Cases

| Test Case ID | Use Case | Input | Expected Output | Actual Output | Status |
|---|---|---|---|---|---|
| TC001 | Menu chính hợp lệ | `1` | Mở menu quản lý học viên |  | Pending |
| TC002 | Menu chính hợp lệ | `2` | Mở menu quản lý giáo viên |  | Pending |
| TC003 | Menu chính hợp lệ | `3` | Mở menu quản lý khóa học |  | Pending |
| TC004 | Menu chính sai | `abc` | Báo nhập số hợp lệ, không crash |  | Pending |
| TC005 | Menu chính sai | Rỗng | Báo không được để trống, không crash |  | Pending |
| TC006 | Menu chính sai | `-1` | Báo ngoài khoảng menu |  | Pending |
| TC007 | Menu chính sai | `99` | Báo ngoài khoảng menu |  | Pending |
| TC008 | Thêm học viên hợp lệ | `S010`, tên, ngày sinh, phone, email | Thêm học viên thành công |  | Pending |
| TC009 | Thêm học viên trùng ID | `S001` | Báo ID đã tồn tại |  | Pending |
| TC010 | Thêm học viên thiếu tên | Tên rỗng | Yêu cầu nhập lại tên |  | Pending |
| TC011 | Sửa học viên tồn tại | `S001` và dữ liệu mới | Cập nhật học viên thành công |  | Pending |
| TC012 | Sửa học viên không tồn tại | `S999` | Báo không tìm thấy học viên |  | Pending |
| TC013 | Xóa học viên tồn tại | `S003` | Xóa học viên thành công |  | Pending |
| TC014 | Xóa học viên không tồn tại | `S999` | Báo không tìm thấy học viên |  | Pending |
| TC015 | Tìm kiếm học viên | `An` | Hiển thị học viên khớp mã/tên |  | Pending |
| TC016 | Thêm giáo viên hợp lệ | `T010`, tên, phone, email, chuyên môn, lương, số buổi | Thêm giáo viên thành công |  | Pending |
| TC017 | Tính lương giáo viên | `T001` | Hiển thị lương = lương/buổi * số buổi |  | Pending |
| TC018 | Nhập lương giáo viên là chữ | `abc` | Báo nhập số hợp lệ, yêu cầu nhập lại |  | Pending |
| TC019 | Nhập lương giáo viên âm | `-1000` | Báo giá trị phải >= 0 |  | Pending |
| TC020 | Thêm khóa học hợp lệ | `C010`, tên, học phí, thời lượng, `T001` | Thêm khóa học thành công |  | Pending |
| TC021 | Thêm khóa học trùng ID | `C001` | Báo mã khóa học đã tồn tại |  | Pending |
| TC022 | Đăng ký học viên vào khóa học | `S002`, `C001` | Đăng ký thành công, cập nhật StudentIds và CourseIds |  | Pending |
| TC023 | Đăng ký trùng học viên | `S001`, `C001` | Báo học viên đã đăng ký khóa này |  | Pending |
| TC024 | Đăng ký học viên không tồn tại | `S999`, `C001` | Báo học viên không tồn tại |  | Pending |
| TC025 | Đăng ký khóa học không tồn tại | `S001`, `C999` | Báo khóa học không tồn tại |  | Pending |
| TC026 | Thêm lịch học hợp lệ | `SCH010`, `C001`, `Friday`, `18:00-20:00`, `Room C` | Thêm lịch học thành công |  | Pending |
| TC027 | Thêm lịch học trùng ngày, giờ, phòng | `SCH011`, `C002`, `Monday`, `18:00-20:00`, `Room A` | Báo trùng lịch và không thêm |  | Pending |
| TC028 | Kiểm tra danh sách lịch trùng | CSV có 2 lịch cùng ngày, giờ, phòng | Hiển thị cặp lịch trùng |  | Pending |
| TC029 | Sinh bài tập trắc nghiệm | Khóa có học viên `C001` | Tạo bài tập ít nhất 5 câu và gửi thông báo |  | Pending |
| TC030 | Làm bài với đáp án hợp lệ | `A`, `B`, `C`, `D` | Nhận đáp án và tiếp tục câu tiếp theo |  | Pending |
| TC031 | Làm bài nhập đáp án sai | `E`, `1`, `abc` | Yêu cầu nhập lại A/B/C/D |  | Pending |
| TC032 | Chấm điểm tự động | Làm xong bài tập | Hiển thị điểm = số câu đúng / tổng số câu * 10 |  | Pending |
| TC033 | Gửi thông báo cho học viên | `C001`, nội dung thông báo | Học viên trong khóa nhận thông báo |  | Pending |
| TC034 | Đọc file CSV tồn tại | Chọn chức năng 12 | Load dữ liệu và báo số lượng bản ghi |  | Pending |
| TC035 | Đọc file CSV không tồn tại | Xóa một file CSV rồi chọn 12 | Tự tạo file mới, không crash |  | Pending |
| TC036 | Ghi file CSV | Chọn chức năng 13 | Ghi dữ liệu ra các file CSV |  | Pending |
| TC037 | File CSV rỗng | Xóa nội dung file rồi chọn 12 | Không crash, list rỗng hoặc seed nếu lần đầu |  | Pending |
| TC038 | Dòng CSV sai định dạng | Thêm dòng thiếu cột vào CSV | Bỏ qua dòng lỗi và báo cảnh báo |  | Pending |
| TC039 | Tra cứu học viên theo khóa học | Menu 15 -> 1 -> `C001` | Hiển thị học viên S001, S002, S007 |  | Pending |
| TC040 | Tra cứu khóa học của học viên | Menu 15 -> 2 -> `S002` | Hiển thị khóa C001 và C002 cùng lịch học |  | Pending |
| TC041 | Tra cứu học viên của giáo viên | Menu 15 -> 3 -> `T001` | Hiển thị học viên thuộc các khóa C001 và C004 |  | Pending |
| TC042 | Tra cứu khóa học của giáo viên | Menu 15 -> 4 -> `T002` | Hiển thị C002 và C005 |  | Pending |
| TC043 | Tra cứu lịch học học viên | Menu 15 -> 5 -> `S001` | Hiển thị lịch của C001 và C004 |  | Pending |
| TC044 | Tra cứu lịch dạy giáo viên | Menu 15 -> 6 -> `T002` | Hiển thị lịch dạy của C002 và C005 |  | Pending |
| TC045 | Hồ sơ tổng hợp khóa học | Menu 15 -> 7 -> `C001` | Hiển thị giáo viên, học viên, lịch học, bài tập và doanh thu |  | Pending |
| TC046 | Validate email sai | Thêm học viên với email `abc` | Báo email không hợp lệ và yêu cầu nhập lại |  | Pending |
| TC047 | Validate phone sai | Thêm học viên với phone `abc123` | Báo số điện thoại không hợp lệ |  | Pending |
| TC048 | Validate ID chứa ký tự CSV | Nhập ID `S,013` | Báo ID không được chứa ký tự đặc biệt CSV |  | Pending |
| TC049 | Xóa giáo viên đang phụ trách khóa | Xóa `T001` | Không cho xóa và hiển thị khóa liên quan |  | Pending |
