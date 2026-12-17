namespace BaiTapWeek3_BT2
{
    partial class FormChiTietSinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            radNam = new RadioButton();
            radNu = new RadioButton();
            lblKhoa = new Label();
            cmbKhoa = new ComboBox();
            lblDiemTB = new Label();
            txtDiemTB = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(36, 36);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(88, 32);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã SV:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(210, 32);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(440, 39);
            txtMaSV.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(36, 102);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(124, 32);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ và tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(210, 98);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(440, 39);
            txtHoTen.TabIndex = 3;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(36, 168);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(126, 32);
            lblNgaySinh.TabIndex = 4;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(210, 164);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(440, 39);
            dtpNgaySinh.TabIndex = 5;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(36, 234);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(110, 32);
            lblGioiTinh.TabIndex = 6;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // radNam
            // 
            radNam.AutoSize = true;
            radNam.Checked = true;
            radNam.Location = new Point(210, 232);
            radNam.Name = "radNam";
            radNam.Size = new Size(96, 36);
            radNam.TabIndex = 7;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            radNam.UseVisualStyleBackColor = true;
            // 
            // radNu
            // 
            radNu.AutoSize = true;
            radNu.Location = new Point(345, 232);
            radNu.Name = "radNu";
            radNu.Size = new Size(77, 36);
            radNu.TabIndex = 8;
            radNu.Text = "Nữ";
            radNu.UseVisualStyleBackColor = true;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(36, 300);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(73, 32);
            lblKhoa.TabIndex = 9;
            lblKhoa.Text = "Khoa:";
            // 
            // cmbKhoa
            // 
            cmbKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKhoa.FormattingEnabled = true;
            cmbKhoa.Location = new Point(210, 296);
            cmbKhoa.Name = "cmbKhoa";
            cmbKhoa.Size = new Size(440, 40);
            cmbKhoa.TabIndex = 10;
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Location = new Point(36, 366);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(110, 32);
            lblDiemTB.TabIndex = 11;
            lblDiemTB.Text = "Điểm TB:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(210, 362);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(440, 39);
            txtDiemTB.TabIndex = 12;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.ForestGreen;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(320, 440);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(155, 52);
            btnLuu.TabIndex = 13;
            btnLuu.Text = "💾 Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.DimGray;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(495, 440);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(155, 52);
            btnHuy.TabIndex = 14;
            btnHuy.Text = "✖ Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // FormChiTietSinhVien
            // 
            AcceptButton = btnLuu;
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnHuy;
            ClientSize = new Size(696, 524);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtDiemTB);
            Controls.Add(lblDiemTB);
            Controls.Add(cmbKhoa);
            Controls.Add(lblKhoa);
            Controls.Add(radNu);
            Controls.Add(radNam);
            Controls.Add(lblGioiTinh);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblNgaySinh);
            Controls.Add(txtHoTen);
            Controls.Add(lblHoTen);
            Controls.Add(txtMaSV);
            Controls.Add(lblMaSV);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormChiTietSinhVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm sinh viên mới";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private RadioButton radNam;
        private RadioButton radNu;
        private Label lblKhoa;
        private ComboBox cmbKhoa;
        private Label lblDiemTB;
        private TextBox txtDiemTB;
        private Button btnLuu;
        private Button btnHuy;
    }
}
