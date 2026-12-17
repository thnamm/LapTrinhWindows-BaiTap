using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace BaiTapWeek3_BT2
{
    public partial class FormChiTietSinhVien : Form
    {
        private readonly bool _laCheDoSua;
        private readonly List<string> _danhSachMaSVHienCo;

        public SinhVien? KetQuaSinhVien { get; private set; }

        // Constructor mặc định hỗ trợ Visual Studio Designer
        public FormChiTietSinhVien() : this(new List<string>())
        {
        }

        // Constructor chế độ Thêm mới — nhận danh sách Mã SV hiện có để kiểm tra trùng
        public FormChiTietSinhVien(List<string> danhSachMaSVHienCo)
        {
            InitializeComponent();
            KhoiTaoComboBoxKhoa();

            _laCheDoSua = false;
            _danhSachMaSVHienCo = danhSachMaSVHienCo ?? new List<string>();

            this.Text = "Thêm sinh viên mới";
            txtMaSV.Enabled = true;
            radNam.Checked = true;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            if (cmbKhoa.Items.Count > 0)
            {
                cmbKhoa.SelectedIndex = 0;
            }
        }

        // Constructor chế độ Sửa — nhận đối tượng SinhVien cần chỉnh sửa
        public FormChiTietSinhVien(SinhVien sinhVienCanSua)
        {
            InitializeComponent();
            KhoiTaoComboBoxKhoa();

            _laCheDoSua = true;
            _danhSachMaSVHienCo = new List<string>();

            this.Text = "Sửa thông tin sinh viên";

            txtMaSV.Text = sinhVienCanSua.MaSV;
            txtMaSV.Enabled = false; // Không cho sửa Mã SV ở chế độ Sửa

            txtHoTen.Text = sinhVienCanSua.HoTen;
            dtpNgaySinh.Value = sinhVienCanSua.NgaySinh;

            if (sinhVienCanSua.GioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
            {
                radNu.Checked = true;
            }
            else
            {
                radNam.Checked = true;
            }

            if (!string.IsNullOrEmpty(sinhVienCanSua.Khoa))
            {
                if (!cmbKhoa.Items.Contains(sinhVienCanSua.Khoa))
                {
                    cmbKhoa.Items.Add(sinhVienCanSua.Khoa);
                }
                cmbKhoa.SelectedItem = sinhVienCanSua.Khoa;
            }
            else if (cmbKhoa.Items.Count > 0)
            {
                cmbKhoa.SelectedIndex = 0;
            }

            txtDiemTB.Text = sinhVienCanSua.DiemTB.HasValue
                ? sinhVienCanSua.DiemTB.Value.ToString("0.0", CultureInfo.InvariantCulture)
                : string.Empty;
        }

        private void KhoiTaoComboBoxKhoa()
        {
            cmbKhoa.Items.Clear();
            cmbKhoa.Items.AddRange(new object[]
            {
                "Công nghệ thông tin",
                "Quản trị kinh doanh",
                "Kỹ thuật Công trình",
                "Ngôn ngữ Anh",
                "Kế toán - Tài chính",
                "Điện - Điện tử"
            });
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string khoa = cmbKhoa.SelectedItem?.ToString() ?? string.Empty;
            string chuoiDiem = txtDiemTB.Text.Trim();

            // 1. Validate Mã SV không trống
            if (string.IsNullOrEmpty(maSV))
            {
                MessageBox.Show(
                    "Vui lòng nhập Mã SV!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            // 2. Kiểm tra trùng Mã SV khi ở chế độ Thêm mới
            if (!_laCheDoSua &&
                _danhSachMaSVHienCo.Any(m => m.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(
                    $"Mã sinh viên \"{maSV}\" đã tồn tại! Vui lòng nhập mã khác.",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtMaSV.Focus();
                txtMaSV.SelectAll();
                return;
            }

            // 3. Validate Họ tên không trống
            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show(
                    "Vui lòng nhập Họ và tên!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            // 4. Validate Khoa
            if (string.IsNullOrEmpty(khoa))
            {
                MessageBox.Show(
                    "Vui lòng chọn Khoa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbKhoa.Focus();
                return;
            }

            // 5. Validate Điểm TB (cho phép trống = null, nếu có nhập phải là số từ 0 đến 10)
            double? diemTB = null;
            if (!string.IsNullOrEmpty(chuoiDiem))
            {
                string chuanHoa = chuoiDiem.Replace(',', '.');
                if (!double.TryParse(chuanHoa, NumberStyles.Float, CultureInfo.InvariantCulture, out double giaTri)
                    || giaTri < 0 || giaTri > 10)
                {
                    MessageBox.Show(
                        "Điểm trung bình phải là số hợp lệ trong khoảng từ 0 đến 10 (hoặc để trống)!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    txtDiemTB.SelectAll();
                    return;
                }

                diemTB = Math.Round(giaTri, 2);
            }

            // 6. Tạo kết quả trả về cho Form cha qua Property + DialogResult.OK
            KetQuaSinhVien = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = radNam.Checked ? "Nam" : "Nữ",
                Khoa = khoa,
                DiemTB = diemTB
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
