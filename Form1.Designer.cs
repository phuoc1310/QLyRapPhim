namespace BTL_win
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lb_MaPhim = new Label();
            lb_TheLoai = new Label();
            lb_TenPhim = new Label();
            lb_ThoiLuong = new Label();
            lb_Tim = new Label();
            txt_MaPhim = new TextBox();
            txt_TenPhim = new TextBox();
            txt_Tim = new TextBox();
            numericUpDown_ThoiLuong = new NumericUpDown();
            cb_TheLoai = new ComboBox();
            btn_them = new Button();
            btn_sua = new Button();
            btn_xoa = new Button();
            btn_tim = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            dgv_phim = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_ThoiLuong).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_phim).BeginInit();
            SuspendLayout();
            // 
            // lb_MaPhim
            // 
            lb_MaPhim.AutoSize = true;
            lb_MaPhim.Location = new Point(22, 11);
            lb_MaPhim.Name = "lb_MaPhim";
            lb_MaPhim.Size = new Size(67, 20);
            lb_MaPhim.TabIndex = 0;
            lb_MaPhim.Text = "Mã Phim";
            // 
            // lb_TheLoai
            // 
            lb_TheLoai.AutoSize = true;
            lb_TheLoai.Location = new Point(22, 97);
            lb_TheLoai.Name = "lb_TheLoai";
            lb_TheLoai.Size = new Size(62, 20);
            lb_TheLoai.TabIndex = 1;
            lb_TheLoai.Text = "Thể loại";
            // 
            // lb_TenPhim
            // 
            lb_TenPhim.AutoSize = true;
            lb_TenPhim.Location = new Point(22, 56);
            lb_TenPhim.Name = "lb_TenPhim";
            lb_TenPhim.Size = new Size(69, 20);
            lb_TenPhim.TabIndex = 2;
            lb_TenPhim.Text = "Tên Phim";
            // 
            // lb_ThoiLuong
            // 
            lb_ThoiLuong.AutoSize = true;
            lb_ThoiLuong.Location = new Point(22, 144);
            lb_ThoiLuong.Name = "lb_ThoiLuong";
            lb_ThoiLuong.Size = new Size(84, 20);
            lb_ThoiLuong.TabIndex = 3;
            lb_ThoiLuong.Text = "Thời Lượng";
            // 
            // lb_Tim
            // 
            lb_Tim.AutoSize = true;
            lb_Tim.Location = new Point(22, 186);
            lb_Tim.Name = "lb_Tim";
            lb_Tim.Size = new Size(34, 20);
            lb_Tim.TabIndex = 4;
            lb_Tim.Text = "Tìm";
            // 
            // txt_MaPhim
            // 
            txt_MaPhim.Location = new Point(167, 11);
            txt_MaPhim.Name = "txt_MaPhim";
            txt_MaPhim.Size = new Size(270, 27);
            txt_MaPhim.TabIndex = 5;
            // 
            // txt_TenPhim
            // 
            txt_TenPhim.Location = new Point(167, 56);
            txt_TenPhim.Name = "txt_TenPhim";
            txt_TenPhim.Size = new Size(270, 27);
            txt_TenPhim.TabIndex = 6;
            // 
            // txt_Tim
            // 
            txt_Tim.Location = new Point(167, 183);
            txt_Tim.Name = "txt_Tim";
            txt_Tim.Size = new Size(270, 27);
            txt_Tim.TabIndex = 9;
            // 
            // numericUpDown_ThoiLuong
            // 
            numericUpDown_ThoiLuong.Location = new Point(167, 142);
            numericUpDown_ThoiLuong.Name = "numericUpDown_ThoiLuong";
            numericUpDown_ThoiLuong.Size = new Size(270, 27);
            numericUpDown_ThoiLuong.TabIndex = 10;
            // 
            // cb_TheLoai
            // 
            cb_TheLoai.FormattingEnabled = true;
            cb_TheLoai.Location = new Point(167, 97);
            cb_TheLoai.Name = "cb_TheLoai";
            cb_TheLoai.Size = new Size(270, 28);
            cb_TheLoai.TabIndex = 11;
            // 
            // btn_them
            // 
            btn_them.Location = new Point(70, 10);
            btn_them.Name = "btn_them";
            btn_them.Size = new Size(135, 43);
            btn_them.TabIndex = 12;
            btn_them.Text = "Thêm";
            btn_them.UseVisualStyleBackColor = true;
            btn_them.Click += btn_them_Click;
            // 
            // btn_sua
            // 
            btn_sua.Location = new Point(70, 66);
            btn_sua.Name = "btn_sua";
            btn_sua.Size = new Size(135, 43);
            btn_sua.TabIndex = 13;
            btn_sua.Text = "Sửa";
            btn_sua.UseVisualStyleBackColor = true;
            btn_sua.Click += btn_sua_Click;
            // 
            // btn_xoa
            // 
            btn_xoa.Location = new Point(70, 120);
            btn_xoa.Name = "btn_xoa";
            btn_xoa.Size = new Size(135, 43);
            btn_xoa.TabIndex = 14;
            btn_xoa.Text = "Xóa";
            btn_xoa.UseVisualStyleBackColor = true;
            btn_xoa.Click += btn_xoa_Click;
            // 
            // btn_tim
            // 
            btn_tim.Location = new Point(70, 178);
            btn_tim.Name = "btn_tim";
            btn_tim.Size = new Size(135, 43);
            btn_tim.TabIndex = 15;
            btn_tim.Text = "Tìm";
            btn_tim.UseVisualStyleBackColor = true;
            btn_tim.Click += btn_tim_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(lb_MaPhim);
            panel1.Controls.Add(lb_TheLoai);
            panel1.Controls.Add(txt_TenPhim);
            panel1.Controls.Add(numericUpDown_ThoiLuong);
            panel1.Controls.Add(lb_TenPhim);
            panel1.Controls.Add(txt_Tim);
            panel1.Controls.Add(txt_MaPhim);
            panel1.Controls.Add(lb_ThoiLuong);
            panel1.Controls.Add(cb_TheLoai);
            panel1.Controls.Add(lb_Tim);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(519, 252);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(btn_them);
            panel2.Controls.Add(btn_tim);
            panel2.Controls.Add(btn_sua);
            panel2.Controls.Add(btn_xoa);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(528, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(254, 252);
            panel2.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.87898F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.1210175F));
            tableLayoutPanel1.Controls.Add(panel2, 1, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(785, 258);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(tableLayoutPanel1);
            flowLayoutPanel1.Controls.Add(dgv_phim);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(800, 450);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // dgv_phim
            // 
            dgv_phim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_phim.Dock = DockStyle.Bottom;
            dgv_phim.Location = new Point(3, 267);
            dgv_phim.Name = "dgv_phim";
            dgv_phim.RowHeadersWidth = 51;
            dgv_phim.Size = new Size(785, 188);
            dgv_phim.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flowLayoutPanel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý rạp phim";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown_ThoiLuong).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_phim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lb_MaPhim;
        private Label lb_TheLoai;
        private Label lb_TenPhim;
        private Label lb_ThoiLuong;
        private Label lb_Tim;
        private TextBox txt_MaPhim;
        private TextBox txt_TenPhim;
        private TextBox txt_Tim;
        private NumericUpDown numericUpDown_ThoiLuong;
        private ComboBox cb_TheLoai;
        private Button btn_them;
        private Button btn_sua;
        private Button btn_xoa;
        private Button btn_tim;
        private Panel panel1;
        private Panel panel2;
        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private DataGridView dgv_phim;
    }
}
