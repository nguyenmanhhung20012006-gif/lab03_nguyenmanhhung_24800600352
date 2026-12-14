namespace bai1_hethongQLSV_MDI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        private ToolStripMenuItem GetMnuDongTatCa1()
        {
            return mnuDongTatCa;
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent(ToolStripMenuItem mnuDongTatCa)
        {
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuMoSinhVien = new ToolStripMenuItem();
            mnuMoKhoaHoc = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuCuaSo = new ToolStripMenuItem();
            mnuSapXepTang = new ToolStripMenuItem();
            mnuSapXepNgang = new ToolStripMenuItem();
            mnuSapXepDoc = new ToolStripMenuItem();
            this.mnuDongTatCa = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuCuaSo });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuMoSinhVien, mnuMoKhoaHoc, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(70, 20);
            mnuHeThong.Text = "hệ thống ";
            // 
            // mnuMoSinhVien
            // 
            mnuMoSinhVien.Name = "mnuMoSinhVien";
            mnuMoSinhVien.Size = new Size(165, 22);
            mnuMoSinhVien.Text = "quản lý sinh viên";
            mnuMoSinhVien.Click += quảnLýSinhViênToolStripMenuItem_Click;
            // 
            // mnuMoKhoaHoc
            // 
            mnuMoKhoaHoc.Name = "mnuMoKhoaHoc";
            mnuMoKhoaHoc.Size = new Size(165, 22);
            mnuMoKhoaHoc.Text = "quản lý khóa học";
            mnuMoKhoaHoc.Click += quảnLýKhóaHọcToolStripMenuItem_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(165, 22);
            mnuThoat.Text = "thoát";
            mnuThoat.Click += thoátToolStripMenuItem_Click;
            // 
            // mnuCuaSo
            // 
            mnuCuaSo.DropDownItems.AddRange(new ToolStripItem[] { mnuSapXepTang, mnuSapXepNgang, mnuSapXepDoc, this.mnuDongTatCa });
            mnuCuaSo.Name = "mnuCuaSo";
            mnuCuaSo.Size = new Size(53, 20);
            mnuCuaSo.Text = "cửa sổ";
            // 
            // mnuSapXepTang
            // 
            mnuSapXepTang.Name = "mnuSapXepTang";
            mnuSapXepTang.Size = new Size(180, 22);
            mnuSapXepTang.Text = "sắp xếp tầng";
            mnuSapXepTang.Click += mnuSapXepTang_Click;
            // 
            // mnuSapXepNgang
            // 
            mnuSapXepNgang.Name = "mnuSapXepNgang";
            mnuSapXepNgang.Size = new Size(180, 22);
            mnuSapXepNgang.Text = "sắp xếp ngang ";
            mnuSapXepNgang.Click += mnuSapXepNgang_Click;
            // 
            // mnuSapXepDoc
            // 
            mnuSapXepDoc.Name = "mnuSapXepDoc";
            mnuSapXepDoc.Size = new Size(180, 22);
            mnuSapXepDoc.Text = "sắp xếp dọc";
            mnuSapXepDoc.Click += mnuSapXepDoc_Click;
            // 
            // mnuDongTatCa
            // 
            this.mnuDongTatCa.Name = "mnuDongTatCa";
            this.mnuDongTatCa.Size = new Size(180, 22);
            this.mnuDongTatCa.Text = "đóng tất cả";
            mnuDongTatCa.Click += mnuDongTatCa_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuMoSinhVien;
        private ToolStripMenuItem mnuMoKhoaHoc;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem mnuCuaSo;
        private ToolStripMenuItem quảnLýSinhViênToolStripMenuItem;
        private ToolStripMenuItem quảnLýKhóaHọcToolStripMenuItem;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem cửaSổToolStripMenuItem;
        private ToolStripMenuItem mnuSapXepTang;
        private ToolStripMenuItem mnuSapXepNgang;
        private ToolStripMenuItem mnuSapXepDoc;
        private ToolStripMenuItem sắpXếpNgangToolStripMenuItem;
        private ToolStripMenuItem sắpXếpDọcToolStripMenuItem;
        private ToolStripMenuItem mnuDongTatCa;
    }
}
