using QuanLyGiay.GUI;
using QuanLyGiay.Helpers;
using QuanLyGiay.GUI.Nhập_hàng;
using QuanLyGiay.Models;
using System.ComponentModel;
using System.Windows.Forms;
using System;
using System.Drawing;

namespace QuanLyGiay
{
    public partial class FormMain : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public NhanVien NhanVien { get; set; }
        public FormMain()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);
        }
        private void TaiFormVaoPanel(Form form)
        {
            panelMain.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelMain.Controls.Add(form);
            form.Show();
        }

        private void NutSanPhamNhan(object sender, EventArgs e)
        {
            TaiFormVaoPanel(new QuanLySanPham());
            LoiNoiBatNut((Button)sender);
        }

        private void NutNhanVienNhan(object sender, EventArgs e)
        {
            TaiFormVaoPanel(new QuanLyNhanVien());
            LoiNoiBatNut((Button)sender);
        }

        private void NutNhapHangNhan(object sender, EventArgs e)
        {
            TaiFormVaoPanel(new PhieuNhapF(NhanVien));
            LoiNoiBatNut((Button)sender);
        }

        private void NutHoaDonNhan(object sender, EventArgs e)
        {
            TaiFormVaoPanel(new GUI.PhieuXuatF(NhanVien));
            LoiNoiBatNut((Button)sender);
        }

        private void FormChinhTaiLai(object sender, EventArgs e)
        {
            TaiFormVaoPanel(new ThongKe());
            string chucvu = Program.ChucVuDangNhap;
            if (chucvu != "Quản trị viên")
            {
                btnNV.Visible = false; 
            }

            PhanQuyenChiTiet(chucvu);
        }

        private void PhanQuyenChiTiet(string chucvu)
        {
            btnNV.Visible = true;
            btnNhapHang.Visible = true;
            btnXuatHang.Visible = true;
            btnThongKe.Visible = true;
            panelMain.Controls.Clear();

            if (chucvu == "Nhân viên bán hàng")
            {
                btnThongKe.Visible = false;
                btnNV.Visible = false;
                btnNhapHang.Visible = false;
                btnNCC.Visible = false;

                panelMain.Controls.Clear();
                TaiFormVaoPanel(new QuanLySanPham());
            }
            else if (chucvu == "Nhân viên kiểm kho")
            {
                btnThongKe.Visible = false;
                btnXuatHang.Visible = false;
                btnNV.Visible = false;

                panelMain.Controls.Clear();
            }
            else if (chucvu == "Quản lý kho")
            {
                btnNV.Visible = false;
                btnThongKe.Visible = false;
                btnXuatHang.Visible = false;
            }
        }
        private void NutNhaCungCapNhan(object sender, EventArgs e)
        {
            TaiFormVaoPanel(new QuanLyNCC());
            LoiNoiBatNut((Button)sender);
        }
        private void LoiNoiBatNut(Button nutduocnhan) 
        {
            foreach (Control dieukhien in panelSidebar.Controls)
            {
                if (dieukhien is Button nut)
                {
                    nut.BackColor = ThemeHelper.Primary;
                    nut.ForeColor = Color.White;

                    if (nut.Image != null)
                    {
                        nut.ImageAlign = ContentAlignment.MiddleLeft;
                        nut.TextImageRelation = TextImageRelation.ImageBeforeText;
                        nut.Padding = new Padding(12, 0, 0, 0);
                    }
                }
            }
            nutduocnhan.BackColor = ThemeHelper.PrimaryDark;
            nutduocnhan.ForeColor = Color.White;

            if (nutduocnhan.Image != null)
            {
                nutduocnhan.ImageAlign = ContentAlignment.MiddleLeft;
                nutduocnhan.TextImageRelation = TextImageRelation.ImageBeforeText;
                nutduocnhan.Padding = new Padding(12, 0, 0, 0);
            }
        }
        private void NutDangXuatNhan(object sender, EventArgs e)
        {
            LoiNoiBatNut((Button)sender);

            DialogResult ketqua = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketqua == DialogResult.Yes)
            {
                this.Hide();

                FormDangNhap formdangnhap = new FormDangNhap();
                formdangnhap.Show();

                formdangnhap.FormClosed += (s, args) => this.Close();
            }
        }
        private void NutThongKeNhan(object sender, EventArgs e)
        {
            TaiFormVaoPanel(new ThongKe());
            LoiNoiBatNut((Button)sender);
        }
        private void PanelChinhVe(object sender, PaintEventArgs e)
        {
        }
    }
}