namespace QuanLyGiay.GUI
{
    partial class ThongKe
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
            dgvDoanhThu = new DataGridView();
            cmbBoLocNhanVien = new ComboBox();
            lblTongDoanhThu = new Label();
            label15 = new Label();
            lblTonKho = new Label();
            label7 = new Label();
            panel3 = new Panel();
            lblTongPhieuNhap = new Label();
            label9 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            lblTongPhieuXuat = new Label();
            label10 = new Label();
            label8 = new Label();
            lblKhachHang = new Label();
            panel4 = new Panel();
            groupBox3 = new GroupBox();
            panel1 = new Panel();
            btnThongKe = new Button();
            dtpDenNgay = new DateTimePicker();
            dtpTuNgay = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            dgvNhanVien = new DataGridView();
            btnThongKeNhanh = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            groupBox3.SuspendLayout();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dgvDoanhThu
            // 
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThu.Location = new Point(4, 228);
            dgvDoanhThu.Margin = new Padding(2);
            dgvDoanhThu.Name = "dgvDoanhThu";
            dgvDoanhThu.ReadOnly = true;
            dgvDoanhThu.RowHeadersWidth = 51;
            dgvDoanhThu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoanhThu.Size = new Size(432, 207);
            dgvDoanhThu.TabIndex = 20;
            // 
            // cmbBoLocNhanVien
            // 
            cmbBoLocNhanVien.FormattingEnabled = true;
            cmbBoLocNhanVien.Location = new Point(128, 508);
            cmbBoLocNhanVien.Margin = new Padding(2);
            cmbBoLocNhanVien.Name = "cmbBoLocNhanVien";
            cmbBoLocNhanVien.RightToLeft = RightToLeft.No;
            cmbBoLocNhanVien.Size = new Size(273, 23);
            cmbBoLocNhanVien.TabIndex = 18;
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTongDoanhThu.Location = new Point(170, 457);
            lblTongDoanhThu.Margin = new Padding(2, 0, 2, 0);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(82, 28);
            lblTongDoanhThu.TabIndex = 17;
            lblTongDoanhThu.Text = "label16";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(4, 457);
            label15.Margin = new Padding(2, 0, 2, 0);
            label15.Name = "label15";
            label15.Size = new Size(162, 19);
            label15.TabIndex = 16;
            label15.Text = "Tổng doanh thu của kho";
            // 
            // lblTonKho
            // 
            lblTonKho.AutoSize = true;
            lblTonKho.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTonKho.Location = new Point(50, 64);
            lblTonKho.Margin = new Padding(2, 0, 2, 0);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.Size = new Size(101, 37);
            lblTonKho.TabIndex = 6;
            lblTonKho.Text = "label13";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12.2F, FontStyle.Bold);
            label7.Location = new Point(61, 29);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(73, 23);
            label7.TabIndex = 5;
            label7.Text = "Tồn kho";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Lime;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblTonKho);
            panel3.Controls.Add(label7);
            panel3.Location = new Point(394, 69);
            panel3.Margin = new Padding(2);
            panel3.Name = "panel3";
            panel3.Size = new Size(185, 116);
            panel3.TabIndex = 3;
            // 
            // lblTongPhieuNhap
            // 
            lblTongPhieuNhap.AutoSize = true;
            lblTongPhieuNhap.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTongPhieuNhap.Location = new Point(41, 64);
            lblTongPhieuNhap.Margin = new Padding(2, 0, 2, 0);
            lblTongPhieuNhap.Name = "lblTongPhieuNhap";
            lblTongPhieuNhap.Size = new Size(101, 37);
            lblTongPhieuNhap.TabIndex = 6;
            lblTongPhieuNhap.Text = "label12";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12.2F, FontStyle.Bold);
            label9.Location = new Point(20, 29);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(141, 23);
            label9.TabIndex = 5;
            label9.Text = "Tổng phiếu nhập";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Yellow;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblTongPhieuNhap);
            panel2.Controls.Add(label9);
            panel2.Location = new Point(195, 69);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(185, 123);
            panel2.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(11, 508);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(113, 19);
            label3.TabIndex = 19;
            label3.Text = "Bộ lọc nhân viên";
            // 
            // lblTongPhieuXuat
            // 
            lblTongPhieuXuat.AutoSize = true;
            lblTongPhieuXuat.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTongPhieuXuat.Location = new Point(48, 64);
            lblTongPhieuXuat.Margin = new Padding(2, 0, 2, 0);
            lblTongPhieuXuat.Name = "lblTongPhieuXuat";
            lblTongPhieuXuat.Size = new Size(97, 37);
            lblTongPhieuXuat.TabIndex = 6;
            lblTongPhieuXuat.Text = "label11";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12.2F, FontStyle.Bold);
            label10.Location = new Point(36, 29);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(101, 23);
            label10.TabIndex = 5;
            label10.Text = "Khách hàng";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12.2F, FontStyle.Bold);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(26, 29);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(136, 23);
            label8.TabIndex = 5;
            label8.Text = "Tổng phiếu xuất";
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblKhachHang.Location = new Point(34, 64);
            lblKhachHang.Margin = new Padding(2, 0, 2, 0);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(102, 37);
            lblKhachHang.TabIndex = 6;
            lblKhachHang.Text = "label14";
            // 
            // panel4
            // 
            panel4.BackColor = Color.Cyan;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(lblKhachHang);
            panel4.Controls.Add(label10);
            panel4.Location = new Point(592, 71);
            panel4.Margin = new Padding(2);
            panel4.Name = "panel4";
            panel4.Size = new Size(176, 114);
            panel4.TabIndex = 4;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(panel4);
            groupBox3.Controls.Add(panel1);
            groupBox3.Controls.Add(panel2);
            groupBox3.Controls.Add(panel3);
            groupBox3.Location = new Point(440, 21);
            groupBox3.Margin = new Padding(2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(2);
            groupBox3.Size = new Size(773, 242);
            groupBox3.TabIndex = 14;
            groupBox3.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 128, 0);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblTongPhieuXuat);
            panel1.Controls.Add(label8);
            panel1.Location = new Point(4, 69);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(177, 118);
            panel1.TabIndex = 1;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.PaleTurquoise;
            btnThongKe.Font = new Font("Arial", 14.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThongKe.Image = Properties.Resources.icons8_analytics_302;
            btnThongKe.ImageAlign = ContentAlignment.MiddleLeft;
            btnThongKe.Location = new Point(210, 138);
            btnThongKe.Margin = new Padding(2);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(180, 50);
            btnThongKe.TabIndex = 13;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Font = new Font("Calibri", 12F, FontStyle.Bold);
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(117, 98);
            dtpDenNgay.Margin = new Padding(2);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(273, 27);
            dtpDenNgay.TabIndex = 9;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CalendarTitleBackColor = SystemColors.ActiveCaptionText;
            dtpTuNgay.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(117, 56);
            dtpTuNgay.Margin = new Padding(2);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(273, 27);
            dtpTuNgay.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(39, 103);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(74, 18);
            label1.TabIndex = 4;
            label1.Text = "Đến ngày";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(39, 61);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(66, 18);
            label2.TabIndex = 3;
            label2.Text = "Từ ngày";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnThongKe);
            groupBox1.Controls.Add(dtpDenNgay);
            groupBox1.Controls.Add(dtpTuNgay);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(4, 20);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(432, 285);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bộ lọc thống kê doanh thu";
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Location = new Point(440, 314);
            dgvNhanVien.Margin = new Padding(2);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(773, 708);
            dgvNhanVien.TabIndex = 15;
            // 
            // btnThongKeNhanh
            // 
            btnThongKeNhanh.BackColor = Color.PaleTurquoise;
            btnThongKeNhanh.Font = new Font("Arial", 9.857143F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThongKeNhanh.Location = new Point(240, 548);
            btnThongKeNhanh.Name = "btnThongKeNhanh";
            btnThongKeNhanh.Size = new Size(161, 41);
            btnThongKeNhanh.TabIndex = 21;
            btnThongKeNhanh.Text = "Top Doanh Thu/Đơn";
            btnThongKeNhanh.UseVisualStyleBackColor = false;
            btnThongKeNhanh.Click += btnThongKeNhanh_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(4, 604);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(432, 207);
            dataGridView1.TabIndex = 20;
            // 
            // ThongKe
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1217, 895);
            Controls.Add(btnThongKeNhanh);
            Controls.Add(dataGridView1);
            Controls.Add(dgvDoanhThu);
            Controls.Add(cmbBoLocNhanVien);
            Controls.Add(lblTongDoanhThu);
            Controls.Add(label15);
            Controls.Add(label3);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(dgvNhanVien);
            Margin = new Padding(2);
            Name = "ThongKe";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.WindowsDefaultBounds;
            Text = "ThongKe";
            Load += ThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            groupBox3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDoanhThu;
        private ComboBox cmbBoLocNhanVien;
        private Label lblTongDoanhThu;
        private Label label15;
        private Label lblTonKho;
        private Label label7;
        private Panel panel3;
        private Label lblTongPhieuNhap;
        private Label label9;
        private Panel panel2;
        private Label label3;
        private Label lblTongPhieuXuat;
        private Label label10;
        private Label label8;
        private Label lblKhachHang;
        private Panel panel4;
        private GroupBox groupBox3;
        private Panel panel1;
        private Button btnThongKe;
        private DateTimePicker dtpDenNgay;
        private DateTimePicker dtpTuNgay;
        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private DataGridView dgvNhanVien;
        private Button btnThongKeNhanh;
        private DataGridView dataGridView1;
    }
}