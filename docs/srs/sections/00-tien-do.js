window.registerSrsSection({
  id: "s0",
  code: "00",
  title: "Bảng theo dõi tiến độ",
  heading: "0. Bảng theo dõi tiến độ",
  file: "00-tien-do.js",
  html: `
<p class="meta">Tick vào các ô ☑ trong các mục (Yêu cầu chức năng, Màn hình, Phi chức năng, Design Patterns, Lộ trình, UAT, DoD); tiến độ tự động cập nhật và lưu trong trình duyệt của bạn.</p>
<div class="cards" id="cards"></div>
<div class="note">
  <b>Mẹo cộng tác:</b> Tài liệu SRS này đã được tách thành <b>15 file phụ</b> trong thư mục <code>docs/srs/sections/</code>. Khi cần cập nhật nội dung mục nào, thành viên chỉ cần sửa đúng file phụ tương ứng mà không chạm vào <code>index.html</code>.
</div>
`
});
