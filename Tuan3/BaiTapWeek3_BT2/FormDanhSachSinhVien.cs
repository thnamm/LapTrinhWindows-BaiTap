using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace BaiTapWeek3_BT2
{
    public partial class FormDanhSachSinhVien : Form
    {
        private readonly List<SinhVien> danhSachSinhVien = new List<SinhVien>();
        private readonly BindingSource bindingSourceSinhVien = new BindingSource();

        public FormDanhSachSinhVien()
        {
            InitializeComponent();
            CauHinhDataGridView();
            CapNhatBang();
        }

        private void CauHinhDataGridView()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.Columns.Clear();

            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaSV",
                DataPropertyName = nameof(SinhVien.MaSV),
                HeaderText = "Mã SV",
                FillWeight = 12
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HoTen",
                DataPropertyName = nameof(SinhVien.HoTen),
                HeaderText = "Họ và Tên",
                FillWeight = 24
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NgaySinh",
                DataPropertyName = nameof(SinhVien.NgaySinh),
                HeaderText = "Ngày sinh",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GioiTinh",
                DataPropertyName = nameof(SinhVien.GioiTinh),
                HeaderText = "Giới tính",
                FillWeight = 12
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Khoa",
                DataPropertyName = nameof(SinhVien.Khoa),
                HeaderText = "Khoa",
                FillWeight = 25
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DiemTB",
                DataPropertyName = nameof(SinhVien.DiemTB),
                HeaderText = "Điểm TB",
                FillWeight = 12
            });

            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvSinhVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 255);

            bindingSourceSinhVien.DataSource = danhSachSinhVien;
            dgvSinhVien.DataSource = bindingSourceSinhVien;
        }


        private void CapNhatBang()
        {
            bindingSourceSinhVien.ResetBindings(false);
            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSinhVien.Count}";
        }

        private SinhVien? LaySinhVienDangChon()
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is SinhVien sv)
            {
                return sv;
            }
            return null;
        }

        private void dgvSinhVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvSinhVien.Columns[e.ColumnIndex].Name == "DiemTB")
            {
                if (e.Value == null)
                {
                    e.Value = "Chưa có";
                    e.FormattingApplied = true;
                }
                else if (e.Value is double diem)
                {
                    e.Value = diem.ToString("0.0", CultureInfo.InvariantCulture);
                    e.FormattingApplied = true;
                }
            }
        }

        private void btnThemMoi_Click(object? sender, EventArgs e)
        {
            List<string> danhSachMaSVHienCo = danhSachSinhVien.Select(sv => sv.MaSV).ToList();

            using FormChiTietSinhVien frmChiTiet = new FormChiTietSinhVien(danhSachMaSVHienCo);
            if (frmChiTiet.ShowDialog(this) == DialogResult.OK && frmChiTiet.KetQuaSinhVien != null)
            {
                danhSachSinhVien.Add(frmChiTiet.KetQuaSinhVien);
                CapNhatBang();
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            SinhVien? svDangChon = LaySinhVienDangChon();
            if (svDangChon == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sinh viên cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using FormChiTietSinhVien frmChiTiet = new FormChiTietSinhVien(svDangChon);
            if (frmChiTiet.ShowDialog(this) == DialogResult.OK && frmChiTiet.KetQuaSinhVien != null)
            {
                svDangChon.HoTen = frmChiTiet.KetQuaSinhVien.HoTen;
                svDangChon.NgaySinh = frmChiTiet.KetQuaSinhVien.NgaySinh;
                svDangChon.GioiTinh = frmChiTiet.KetQuaSinhVien.GioiTinh;
                svDangChon.Khoa = frmChiTiet.KetQuaSinhVien.Khoa;
                svDangChon.DiemTB = frmChiTiet.KetQuaSinhVien.DiemTB;
                CapNhatBang();
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            SinhVien? svCanXoa = LaySinhVienDangChon();
            if (svCanXoa == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sinh viên cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
                CapNhatBang();
            }
        }

        private void dgvSinhVien_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnSua_Click(sender, EventArgs.Empty);
            }
        }
    }
}
