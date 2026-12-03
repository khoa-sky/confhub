# 📘 ConfHub SRS — Phiên bản Web Tách File Dễ Bảo Trì (`docs/srs/`)

## 1. Cách mở xem ngay
- **Mở trực tiếp (không cần cài server):** Nhấp đúp file `docs/srs/index.html` bằng Chrome, Edge hoặc Firefox — mọi tab, thanh tìm kiếm và dấu tick tiến độ hoạt động ngay lập tức.
- **Hoặc mở qua Live Server / HTTP:** Mở `docs/srs/index.html` bằng VS Code Live Server hoặc bất kỳ static server nào.

## 2. Cấu trúc thư mục (Không cần sửa `index.html` khi đổi nội dung)

```text
docs/srs/
├── index.html          # Khung trang chính (bố cục 2 cột, nhúng CSS/JS)
├── assets/
│   ├── styles.css      # Giao diện 2 cột, Sáng/Tối, responsive, in ấn
│   └── app.js          # Điều hướng tab dọc, tính tiến độ, localStorage, Mermaid
└── sections/           # 15 file phụ — mỗi mục SRS là 1 file riêng
    ├── 00-tien-do.js
    ├── 01-tong-quan.js
    ├── 02-pham-vi.js
    ├── 03-tac-nhan.js
    ├── 04-quy-tac-nghiep-vu.js
    ├── 05-yeu-cau-chuc-nang.js
    ├── 06-man-hinh.js
    ├── 07-giao-dien-api.js
    ├── 08-du-lieu.js
    ├── 09-phi-chuc-nang.js
    ├── 10-kien-truc.js
    ├── 11-phan-cong.js
    ├── 12-lo-trinh.js
    ├── 13-kiem-thu-dod.js
    └── 14-rui-ro.js
```

## 3. Hướng dẫn cho thành viên khi cập nhật SRS
1. Xem tên file phụ hiển thị ở góc trên bên phải mỗi mục (ví dụ `sections/05-yeu-cau-chuc-nang.js`).
2. Mở đúng file đó trong `docs/srs/sections/` và sửa phần HTML bên trong `` html: `...` ``.
3. Lưu lại và bấm **F5** trên trình duyệt để xem thay đổi ngay — **không cần đụng vào `index.html`**, hạn chế tối đa xung đột Git khi nhiều thành viên cùng cập nhật tài liệu.
4. Nếu thêm dòng checkbox mới để theo dõi tiến độ, dùng đúng định dạng:
   ```html
   <input type="checkbox" data-k="MA_DUY_NHAT" data-g="OOP">
   ```
   *(Giá trị `data-g` thuộc: `OOP`, `BE`, `FE`, `Lộ trình`, `UAT`, `DoD`.)*

## 4. Todo toàn dự án và theo ngày

Mở `index.html#s0` để xem **00 — Tiến độ & Todo**. Nguồn chung là `sections/00-tien-do.js`.

- `tasks`: mỗi việc có `id` cố định, `owner`, `title`, `status` (`done`, `blocked`, `pending`), `label`, `evidence`, `revision`. Chỉ đặt `done` khi có bằng chứng đạt mốc trong tiêu đề; phân biệt xong trên nhánh và đã tích hợp/nghiệm thu.
- `days`: có `date`, `title`, `objective`, `taskIds` tham chiếu task chung. Thêm ngày mới, giữ ngày cũ; công việc lặp hằng ngày cần ID riêng theo ngày.
- Khi kết quả thay đổi, cập nhật trạng thái/minh chứng và tăng `revision` **của task đó** (ví dụ `2026-12-03-r2`); cập nhật `updatedAt` và nhật ký. Khi tải lại, trình duyệt nhận tick nguồn của revision mới.
- Tick hai danh sách đồng bộ và lưu cá nhân trong localStorage, không sửa nguồn hoặc chia sẻ sang máy khác. Nút đặt lại khôi phục tick chính thức từ repository.
- Sidebar chỉ đếm mỗi khóa một lần dù xuất hiện ở nhiều ngày; tổng đó gồm checklist SRS và công việc, không phải tỷ lệ nghiệm thu. Bộ đếm dự án/ngày tính riêng danh sách tương ứng.
- Giữ minh chứng cũ/mới trong nhật ký. Ngày cũ hiển thị trạng thái hiện tại của task dùng chung; nhật ký ghi kết quả tại thời điểm báo cáo.

Sau mỗi việc hoàn tất hoặc đổi trạng thái, agent cập nhật bảng trước khi báo cáo cuối. Agent worktree báo kết quả cho agent điều phối tổng hợp, không chỉnh checkout khác.
