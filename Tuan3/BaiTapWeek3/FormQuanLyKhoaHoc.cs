using System;
using System.Windows.Forms;

namespace BaiTapWeek3
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
        }

        private void btnThemKhoaHoc_Click(object? sender, EventArgs e)
        {
            string maKH = txtMaKhoaHoc.Text.Trim();
            string tenKH = txtTenKhoaHoc.Text.Trim();
            int soTinChi = (int)nudSoTinChi.Value;

            // Kiểm tra mã khóa học
            if (string.IsNullOrEmpty(maKH))
            {
                MessageBox.Show("Vui lòng nhập mã khóa học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKhoaHoc.Focus();
                return;
            }

            // Kiểm tra tên khóa học
            if (string.IsNullOrEmpty(tenKH))
            {
                MessageBox.Show("Vui lòng nhập tên khóa học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoaHoc.Focus();
                return;
            }

            // Kiểm tra số tín chỉ
            if (soTinChi <= 0)
            {
                MessageBox.Show("Số tín chỉ phải lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudSoTinChi.Focus();
                return;
            }

            // Kiểm tra mã khóa học trùng
            foreach (object obj in lstKhoaHoc.Items)
            {
                string item = obj.ToString() ?? string.Empty;
                string phanMa = item.Split('|')[0].Trim();
                if (phanMa.StartsWith("Mã:", StringComparison.OrdinalIgnoreCase))
                {
                    phanMa = phanMa.Substring(3).Trim();
                }

                if (phanMa.Equals(maKH, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Mã khóa học đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaKhoaHoc.Focus();
                    return;
                }
            }

            // Thêm vào ListBox
            string khoaHoc = $"Mã: {maKH} | Tên: {tenKH} | Tín chỉ: {soTinChi}";
            lstKhoaHoc.Items.Add(khoaHoc);

            MessageBox.Show("Thêm khóa học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Xóa dữ liệu nhập (đặt lại về giá trị Minimum = 1 để tránh ArgumentOutOfRangeException)
            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            nudSoTinChi.Value = nudSoTinChi.Minimum;

            txtMaKhoaHoc.Focus();
        }
    }
}
