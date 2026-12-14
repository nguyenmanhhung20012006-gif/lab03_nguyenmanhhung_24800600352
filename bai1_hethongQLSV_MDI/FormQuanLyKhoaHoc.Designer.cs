namespace bai1_hethongQLSV_MDI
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
            nudTinChi = new NumericUpDown();
            btnThem = new Button();
            lstKhoaHoc = new ListBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudTinChi).BeginInit();
            SuspendLayout();
            // 
            // nudTinChi
            // 
            nudTinChi.Location = new Point(171, 113);
            nudTinChi.Name = "nudTinChi";
            nudTinChi.Size = new Size(120, 23);
            nudTinChi.TabIndex = 13;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(312, 108);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 12;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // lstKhoaHoc
            // 
            lstKhoaHoc.FormattingEnabled = true;
            lstKhoaHoc.Location = new Point(63, 191);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.Size = new Size(244, 124);
            lstKhoaHoc.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(169, 75);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 9;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(169, 37);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(63, 147);
            label4.Name = "label4";
            label4.Size = new Size(118, 15);
            label4.TabIndex = 5;
            label4.Text = "Danh Sách Khóa Học";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(63, 108);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 6;
            label3.Text = "Số Tín Chỉ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(63, 75);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 7;
            label2.Text = "Tên Khóa Học";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(63, 37);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 8;
            label1.Text = "Mã Khóa Học";
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(nudTinChi);
            Controls.Add(btnThem);
            Controls.Add(lstKhoaHoc);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormQuanLyKhoaHoc";
            Text = "FormQuanLyKhoaHoc";
            ((System.ComponentModel.ISupportInitialize)nudTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nudTinChi;
        private Button btnThem;
        private ListBox lstKhoaHoc;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}