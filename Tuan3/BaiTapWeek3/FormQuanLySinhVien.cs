using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace BaiTapWeek3
{
    public partial class FormQuanLySinhVien : Form
    {
        private readonly List<SinhVien> danhSachSinhVien = new List<SinhVien>();

        public FormQuanLySinhVien()
        {
            InitializeComponent();
            KhoiTaoComboBoxKhoa();
            CauHinhDataGridView();
            HienThiDanhSach(danhSachSinhVien);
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

            if (cmbKhoa.Items.Count > 0)
            {
                cmbKhoa.SelectedIndex = 0;
            }
        }

        private void CauHinhDataGridView()
        {
            dgvSinhVien.Columns.Clear();
            dgvSinhVien.Columns.Add("MaSV", "Mã SV");
            dgvSinhVien.Columns.Add("HoTen", "Họ và Tên");
            dgvSinhVien.Columns.Add("NgaySinh", "Ngày sinh");
            dgvSinhVien.Columns.Add("GioiTinh", "Giới tính");
            dgvSinhVien.Columns.Add("Khoa", "Khoa");
            dgvSinhVien.Columns.Add("DiemTB", "Điểm TB");

            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvSinhVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 255);
        }


        private void HienThiDanhSach(List<SinhVien> danhSach)
        {
            dgvSinhVien.Rows.Clear();
            foreach (SinhVien sv in danhSach)
            {
                string diemHienThi = sv.DiemTB.HasValue
                    ? sv.DiemTB.Value.ToString("0.0", CultureInfo.InvariantCulture)
                    : "Chưa có";

                dgvSinhVien.Rows.Add(
                    sv.MaSV,
                    sv.HoTen,
                    sv.NgaySinh.ToString("dd/MM/yyyy"),
                    sv.GioiTinh,
                    sv.Khoa,
                    diemHienThi);
            }

            lblTongSo.Text = $"Tổng số sinh viên: {danhSach.Count}";
        }

        private bool KiemTraVaLayDiemTB(out double? diemTB)
        {
            diemTB = null;
            string chuoiDiem = txtDiemTB.Text.Trim();
            if (string.IsNullOrEmpty(chuoiDiem))
            {
                return true;
            }

            string chuanHoa = chuoiDiem.Replace(',', '.');
            if (!double.TryParse(chuanHoa, NumberStyles.Float, CultureInfo.InvariantCulture, out double giaTri)
                || giaTri < 0 || giaTri > 10)
            {
                MessageBox.Show(
                    "Điểm trung bình phải là số từ 0 đến 10 (hoặc để trống)!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtDiemTB.Focus();
                return false;
            }

            diemTB = Math.Round(giaTri, 2);
            return true;
        }

        private bool KiemTraThongTinBatBuoc(out string maSV, out string hoTen, out string khoa, out double? diemTB)
        {
            maSV = txtMaSV.Text.Trim();
            hoTen = txtHoTen.Text.Trim();
            khoa = cmbKhoa.SelectedItem?.ToString() ?? string.Empty;
            diemTB = null;

            if (string.IsNullOrEmpty(maSV))
            {
                MessageBox.Show("Vui lòng nhập Mã SV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập Họ và tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(khoa))
            {
                MessageBox.Show("Vui lòng chọn Khoa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbKhoa.Focus();
                return false;
            }

            return KiemTraVaLayDiemTB(out diemTB);
        }

        private void LamMoiNhapLieu()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            radNam.Checked = true;
            if (cmbKhoa.Items.Count > 0)
            {
                cmbKhoa.SelectedIndex = 0;
            }
            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        private void CapNhatHienThiTheoTimKiem()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                HienThiDanhSach(danhSachSinhVien);
                return;
            }

            List<SinhVien> ketQua = danhSachSinhVien
                .Where(sv =>
                    sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.Khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase))
                .ToList();

            HienThiDanhSach(ketQua);
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraThongTinBatBuoc(out string maSV, out string hoTen, out string khoa, out double? diemTB))
            {
                return;
            }

            bool daTonTai = danhSachSinhVien.Any(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase));
            if (daTonTai)
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            SinhVien svMoi = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = radNam.Checked ? "Nam" : "Nữ",
                Khoa = khoa,
                DiemTB = diemTB
            };

            danhSachSinhVien.Add(svMoi);
            CapNhatHienThiTheoTimKiem();
            LamMoiNhapLieu();

            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            if (!KiemTraThongTinBatBuoc(out string maSV, out string hoTen, out string khoa, out double? diemTB))
            {
                return;
            }

            SinhVien? svCanSua = danhSachSinhVien.FirstOrDefault(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase));
            if (svCanSua == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên có mã này để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            svCanSua.HoTen = hoTen;
            svCanSua.NgaySinh = dtpNgaySinh.Value.Date;
            svCanSua.GioiTinh = radNam.Checked ? "Nam" : "Nữ";
            svCanSua.Khoa = khoa;
            svCanSua.DiemTB = diemTB;

            CapNhatHienThiTheoTimKiem();
            MessageBox.Show("Cập nhật thông tin sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            if (string.IsNullOrEmpty(maSV) && dgvSinhVien.CurrentRow != null)
            {
                maSV = dgvSinhVien.CurrentRow.Cells["MaSV"].Value?.ToString() ?? string.Empty;
            }

            if (string.IsNullOrEmpty(maSV))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SinhVien? svCanXoa = danhSachSinhVien.FirstOrDefault(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase));
            if (svCanXoa == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa sinh viên \"{svCanXoa.HoTen}\" ({svCanXoa.MaSV})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                danhSachSinhVien.Remove(svCanXoa);
                CapNhatHienThiTheoTimKiem();
                LamMoiNhapLieu();
                MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            HienThiDanhSach(danhSachSinhVien);
            LamMoiNhapLieu();
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            CapNhatHienThiTheoTimKiem();
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string maSV = dgvSinhVien.Rows[e.RowIndex].Cells["MaSV"].Value?.ToString() ?? string.Empty;
            SinhVien? sv = danhSachSinhVien.FirstOrDefault(s => s.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase));
            if (sv == null) return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            if (sv.GioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
            {
                radNu.Checked = true;
            }
            else
            {
                radNam.Checked = true;
            }

            if (cmbKhoa.Items.Contains(sv.Khoa))
            {
                cmbKhoa.SelectedItem = sv.Khoa;
            }

            txtDiemTB.Text = sv.DiemTB.HasValue
                ? sv.DiemTB.Value.ToString("0.0", CultureInfo.InvariantCulture)
                : string.Empty;
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
