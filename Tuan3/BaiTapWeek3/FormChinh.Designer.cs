namespace BaiTapWeek3
{
    partial class FormChinh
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
            menuStripChinh = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuMoSinhVien = new ToolStripMenuItem();
            mnuMoKhoaHoc = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuCuaSo = new ToolStripMenuItem();
            mnuSapXepTang = new ToolStripMenuItem();
            mnuSapXepNgang = new ToolStripMenuItem();
            mnuSapXepDoc = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            mnuDongTatCa = new ToolStripMenuItem();
            menuStripChinh.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripChinh
            // 
            menuStripChinh.ImageScalingSize = new Size(32, 32);
            menuStripChinh.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuCuaSo });
            menuStripChinh.Location = new Point(0, 0);
            menuStripChinh.MdiWindowListItem = mnuCuaSo;
            menuStripChinh.Name = "menuStripChinh";
            menuStripChinh.Size = new Size(1303, 42);
            menuStripChinh.TabIndex = 1;
            menuStripChinh.Text = "menuStripChinh";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuMoSinhVien,
                mnuMoKhoaHoc,
                toolStripSeparator1,
                mnuThoat
            });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(142, 38);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuMoSinhVien
            // 
            mnuMoSinhVien.Name = "mnuMoSinhVien";
            mnuMoSinhVien.Size = new Size(359, 44);
            mnuMoSinhVien.Text = "Quản lý Sinh viên";
            mnuMoSinhVien.Click += mnuMoSinhVien_Click;
            // 
            // mnuMoKhoaHoc
            // 
            mnuMoKhoaHoc.Name = "mnuMoKhoaHoc";
            mnuMoKhoaHoc.Size = new Size(359, 44);
            mnuMoKhoaHoc.Text = "Quản lý Khóa học";
            mnuMoKhoaHoc.Click += mnuMoKhoaHoc_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(356, 6);
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(359, 44);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuCuaSo
            // 
            mnuCuaSo.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuSapXepTang,
                mnuSapXepNgang,
                mnuSapXepDoc,
                toolStripSeparator2,
                mnuDongTatCa
            });
            mnuCuaSo.Name = "mnuCuaSo";
            mnuCuaSo.Size = new Size(106, 38);
            mnuCuaSo.Text = "Cửa sổ";
            // 
            // mnuSapXepTang
            // 
            mnuSapXepTang.Name = "mnuSapXepTang";
            mnuSapXepTang.Size = new Size(286, 44);
            mnuSapXepTang.Text = "Sắp xếp tầng";
            mnuSapXepTang.Click += mnuSapXepTang_Click;
            // 
            // mnuSapXepNgang
            // 
            mnuSapXepNgang.Name = "mnuSapXepNgang";
            mnuSapXepNgang.Size = new Size(286, 44);
            mnuSapXepNgang.Text = "Sắp xếp ngang";
            mnuSapXepNgang.Click += mnuSapXepNgang_Click;
            // 
            // mnuSapXepDoc
            // 
            mnuSapXepDoc.Name = "mnuSapXepDoc";
            mnuSapXepDoc.Size = new Size(286, 44);
            mnuSapXepDoc.Text = "Sắp xếp dọc";
            mnuSapXepDoc.Click += mnuSapXepDoc_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(283, 6);
            // 
            // mnuDongTatCa
            // 
            mnuDongTatCa.Name = "mnuDongTatCa";
            mnuDongTatCa.Size = new Size(286, 44);
            mnuDongTatCa.Text = "Đóng tất cả";
            mnuDongTatCa.Click += mnuDongTatCa_Click;
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1303, 696);
            Controls.Add(menuStripChinh);
            IsMdiContainer = true;
            MainMenuStrip = menuStripChinh;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý — HUTECH";
            WindowState = FormWindowState.Maximized;
            menuStripChinh.ResumeLayout(false);
            menuStripChinh.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripChinh;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuMoSinhVien;
        private ToolStripMenuItem mnuMoKhoaHoc;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuCuaSo;
        private ToolStripMenuItem mnuSapXepTang;
        private ToolStripMenuItem mnuSapXepNgang;
        private ToolStripMenuItem mnuSapXepDoc;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem mnuDongTatCa;
    }
}
