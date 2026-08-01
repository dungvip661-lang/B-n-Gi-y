namespace QuanLyGiay
{
    partial class FormMain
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
            panelSidebar = new Panel();
            btnDangXuat = new Button();
            btnXuatHang = new Button();
            btnNhapHang = new Button();
            btnNCC = new Button();
            btnNV = new Button();
            btnSanPham = new Button();
            btnThongKe = new Button();
            pictureBoxLogo = new PictureBox();
            panelMain = new Panel();
            panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.LightSteelBlue;
            panelSidebar.Controls.Add(btnDangXuat);
            panelSidebar.Controls.Add(btnXuatHang);
            panelSidebar.Controls.Add(btnNhapHang);
            panelSidebar.Controls.Add(btnNCC);
            panelSidebar.Controls.Add(btnNV);
            panelSidebar.Controls.Add(btnSanPham);
            panelSidebar.Controls.Add(btnThongKe);
            panelSidebar.Controls.Add(pictureBoxLogo);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Margin = new Padding(3, 2, 3, 2);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(248, 708);
            panelSidebar.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Dock = DockStyle.Top;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseDownBackColor = Color.CornflowerBlue;
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnDangXuat.ForeColor = SystemColors.ActiveCaptionText;
            btnDangXuat.Image = Properties.Resources.icons8_logout_30;
            btnDangXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.Location = new Point(0, 532);
            btnDangXuat.Margin = new Padding(3, 2, 3, 2);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(248, 58);
            btnDangXuat.TabIndex = 23;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnXuatHang
            // 
            btnXuatHang.Dock = DockStyle.Top;
            btnXuatHang.FlatAppearance.BorderSize = 0;
            btnXuatHang.FlatAppearance.MouseDownBackColor = Color.CornflowerBlue;
            btnXuatHang.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btnXuatHang.FlatStyle = FlatStyle.Flat;
            btnXuatHang.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnXuatHang.ForeColor = SystemColors.ActiveCaptionText;
            btnXuatHang.Image = Properties.Resources.icons8_shopify_30;
            btnXuatHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnXuatHang.Location = new Point(0, 474);
            btnXuatHang.Margin = new Padding(3, 2, 3, 2);
            btnXuatHang.Name = "btnXuatHang";
            btnXuatHang.Size = new Size(248, 58);
            btnXuatHang.TabIndex = 20;
            btnXuatHang.Text = "Xuất hàng";
            btnXuatHang.UseVisualStyleBackColor = true;
            btnXuatHang.Click += btnHoaDon_Click;
            // 
            // btnNhapHang
            // 
            btnNhapHang.Dock = DockStyle.Top;
            btnNhapHang.FlatAppearance.BorderSize = 0;
            btnNhapHang.FlatAppearance.MouseDownBackColor = Color.CornflowerBlue;
            btnNhapHang.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btnNhapHang.FlatStyle = FlatStyle.Flat;
            btnNhapHang.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnNhapHang.ForeColor = SystemColors.ActiveCaptionText;
            btnNhapHang.Image = Properties.Resources.icons8_delivery_time_30;
            btnNhapHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhapHang.Location = new Point(0, 416);
            btnNhapHang.Margin = new Padding(3, 2, 3, 2);
            btnNhapHang.Name = "btnNhapHang";
            btnNhapHang.Size = new Size(248, 58);
            btnNhapHang.TabIndex = 19;
            btnNhapHang.Text = " Nhập hàng";
            btnNhapHang.UseVisualStyleBackColor = true;
            btnNhapHang.Click += btnNhapHang_Click;
            // 
            // btnNCC
            // 
            btnNCC.Dock = DockStyle.Top;
            btnNCC.FlatAppearance.BorderSize = 0;
            btnNCC.FlatAppearance.MouseDownBackColor = Color.CornflowerBlue;
            btnNCC.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btnNCC.FlatStyle = FlatStyle.Flat;
            btnNCC.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnNCC.ForeColor = SystemColors.ActiveCaptionText;
            btnNCC.Image = Properties.Resources.icons8_mortgage_30;
            btnNCC.ImageAlign = ContentAlignment.MiddleLeft;
            btnNCC.Location = new Point(0, 358);
            btnNCC.Margin = new Padding(3, 2, 3, 2);
            btnNCC.Name = "btnNCC";
            btnNCC.Size = new Size(248, 58);
            btnNCC.TabIndex = 18;
            btnNCC.Text = "  Nhà cung cấp";
            btnNCC.UseVisualStyleBackColor = true;
            btnNCC.Click += btnNCC_Click_1;
            // 
            // btnNV
            // 
            btnNV.Dock = DockStyle.Top;
            btnNV.FlatAppearance.BorderSize = 0;
            btnNV.FlatAppearance.MouseDownBackColor = Color.CornflowerBlue;
            btnNV.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btnNV.FlatStyle = FlatStyle.Flat;
            btnNV.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnNV.ForeColor = SystemColors.ActiveCaptionText;
            btnNV.Image = Properties.Resources.icons8_people_30;
            btnNV.ImageAlign = ContentAlignment.MiddleLeft;
            btnNV.Location = new Point(0, 300);
            btnNV.Margin = new Padding(3, 2, 3, 2);
            btnNV.Name = "btnNV";
            btnNV.Size = new Size(248, 58);
            btnNV.TabIndex = 17;
            btnNV.Text = "Nhân viên";
            btnNV.UseVisualStyleBackColor = true;
            btnNV.Click += btnNV_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.Dock = DockStyle.Top;
            btnSanPham.FlatAppearance.BorderSize = 0;
            btnSanPham.FlatAppearance.MouseDownBackColor = Color.CornflowerBlue;
            btnSanPham.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btnSanPham.FlatStyle = FlatStyle.Flat;
            btnSanPham.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnSanPham.ForeColor = SystemColors.ActiveCaptionText;
            btnSanPham.Image = Properties.Resources.icons8_product_30;
            btnSanPham.ImageAlign = ContentAlignment.MiddleLeft;
            btnSanPham.Location = new Point(0, 242);
            btnSanPham.Margin = new Padding(3, 2, 3, 2);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(248, 58);
            btnSanPham.TabIndex = 16;
            btnSanPham.Text = "Sản phẩm";
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += btnSP_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Dock = DockStyle.Top;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatAppearance.MouseDownBackColor = Color.CornflowerBlue;
            btnThongKe.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnThongKe.ForeColor = SystemColors.ActiveCaptionText;
            btnThongKe.Image = Properties.Resources.icons8_analytics_301;
            btnThongKe.ImageAlign = ContentAlignment.MiddleLeft;
            btnThongKe.Location = new Point(0, 184);
            btnThongKe.Margin = new Padding(3, 2, 3, 2);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(248, 58);
            btnThongKe.TabIndex = 15;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = Color.LightSteelBlue;
            pictureBoxLogo.Dock = DockStyle.Top;
            pictureBoxLogo.Image = Properties.Resources.Screenshot_2025_07_08_195922_removebg_preview1;
            pictureBoxLogo.Location = new Point(0, 0);
            pictureBoxLogo.Margin = new Padding(3, 2, 3, 2);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(248, 184);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(248, 0);
            panelMain.Margin = new Padding(3, 2, 3, 2);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(812, 708);
            panelMain.TabIndex = 1;
            panelMain.Paint += panelMain_Paint;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1060, 708);
            Controls.Add(panelMain);
            Controls.Add(panelSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phần mềm Quản Lý Kho Hàng Giày";
            WindowState = FormWindowState.Maximized;
            Load += FormMain_Load;
            panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private PictureBox pictureBoxLogo;
        private Panel panelMain;
        private Button btnDangXuat;
        private Button btnXuatHang;
        private Button btnNhapHang;
        private Button btnNCC;
        private Button btnNV;
        private Button btnSanPham;
        private Button btnThongKe;
    }
}
