namespace BaiTapWeek3
{
    partial class FormQuanLyKhoaHoc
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
            label1 = new Label();
            lstKhoaHoc = new ListBox();
            nudSoTinChi = new NumericUpDown();
            txtMaKhoaHoc = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtTenKhoaHoc = new TextBox();
            label4 = new Label();
            btnThemKhoaHoc = new Button();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 34);
            label1.Name = "label1";
            label1.Size = new Size(158, 32);
            label1.TabIndex = 1;
            label1.Text = "Mã khóa học:";
            // 
            // lstKhoaHoc
            // 
            lstKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstKhoaHoc.FormattingEnabled = true;
            lstKhoaHoc.Location = new Point(58, 300);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.Size = new Size(1061, 320);
            lstKhoaHoc.TabIndex = 2;
            // 
            // nudSoTinChi
            // 
            nudSoTinChi.Location = new Point(260, 156);
            nudSoTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new Size(200, 39);
            nudSoTinChi.TabIndex = 3;
            nudSoTinChi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtMaKhoaHoc
            // 
            txtMaKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMaKhoaHoc.Location = new Point(260, 30);
            txtMaKhoaHoc.Name = "txtMaKhoaHoc";
            txtMaKhoaHoc.Size = new Size(859, 39);
            txtMaKhoaHoc.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 95);
            label2.Name = "label2";
            label2.Size = new Size(162, 32);
            label2.TabIndex = 5;
            label2.Text = "Tên khóa học:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 160);
            label3.Name = "label3";
            label3.Size = new Size(119, 32);
            label3.TabIndex = 6;
            label3.Text = "Số tín chỉ:";
            // 
            // txtTenKhoaHoc
            // 
            txtTenKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenKhoaHoc.Location = new Point(260, 91);
            txtTenKhoaHoc.Name = "txtTenKhoaHoc";
            txtTenKhoaHoc.Size = new Size(859, 39);
            txtTenKhoaHoc.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label4.Location = new Point(58, 250);
            label4.Name = "label4";
            label4.Size = new Size(235, 32);
            label4.TabIndex = 8;
            label4.Text = "Danh sách khóa học:";
            // 
            // btnThemKhoaHoc
            // 
            btnThemKhoaHoc.BackColor = Color.ForestGreen;
            btnThemKhoaHoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnThemKhoaHoc.ForeColor = Color.White;
            btnThemKhoaHoc.Location = new Point(500, 152);
            btnThemKhoaHoc.Name = "btnThemKhoaHoc";
            btnThemKhoaHoc.Size = new Size(180, 48);
            btnThemKhoaHoc.TabIndex = 9;
            btnThemKhoaHoc.Text = "✚ Thêm";
            btnThemKhoaHoc.UseVisualStyleBackColor = false;
            btnThemKhoaHoc.Click += btnThemKhoaHoc_Click;
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1194, 667);
            Controls.Add(btnThemKhoaHoc);
            Controls.Add(label4);
            Controls.Add(txtTenKhoaHoc);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtMaKhoaHoc);
            Controls.Add(nudSoTinChi);
            Controls.Add(lstKhoaHoc);
            Controls.Add(label1);
            Name = "FormQuanLyKhoaHoc";
            Text = "Quản lý Khóa học";
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lstKhoaHoc;
        private NumericUpDown nudSoTinChi;
        private TextBox txtMaKhoaHoc;
        private Label label2;
        private Label label3;
        private TextBox txtTenKhoaHoc;
        private Label label4;
        private Button btnThemKhoaHoc;
    }
}
