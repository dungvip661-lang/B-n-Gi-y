using System;
using QuanLyGiay.Helpers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyGiay.BLL;
using QuanLyGiay.DAL;
using QuanLyGiay.GUI;
using QuanLyGiay.Models;

namespace QuanLyGiay
{
    public partial class FormDangNhap : Form
    {
        GenericDAL<TaiKhoanNhanVien> taikhoanbll = new GenericDAL<TaiKhoanNhanVien>(new QuanLyKhoHangGiayContext());
        GenericBLL<NhanVien> nhanvienbll = new GenericBLL<NhanVien>();

        public FormDangNhap()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);
        }

        private void LabeledQuenMatKhauDiChuotVao(object sender, EventArgs e)
        {
            lbQuenMatKhau.BackColor = Color.LightBlue;
            lbQuenMatKhau.Cursor = Cursors.Hand;
        }

        private void LabeledQuenMatKhauRoiChuotRa(object sender, EventArgs e)
        {
            lbQuenMatKhau.BackColor = Color.Transparent;
            lbQuenMatKhau.Cursor = Cursors.Default;
        }

        private void NutDangNhapNhan(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tendangnhap = txtUser.Text;
                string matkhau = txtPass.Text;

                var taikhoan = taikhoanbll.GetAllAccount(tk => tk.NhanVien, tk => tk.NhanVien.MaChucVuNavigation)
                                           .FirstOrDefault(tk => tk.TenDangNhap == tendangnhap);

                if (taikhoan != null)
                {
                    if (taikhoan.MatKhau.Equals(matkhau))
                    {
                        var nhanvien = taikhoan.NhanVien;
                        string hoten = nhanvien?.HoTen ?? "Người dùng";
                        string chucvu = nhanvien?.MaChucVuNavigation?.TenChucVu ?? "Không xác định";
                        Program.ChucVuDangNhap = chucvu;
                        Program.TenDangNhap = taikhoan.TenDangNhap;
                        Program.MaNV = taikhoan.NhanVienId;

                        if (nhanvien != null)
                        {
                            Program.MaVaiTroDangNhap = nhanvien.MaChucVu ?? 0;
                        }

                        MessageBox.Show($"Xin chào {hoten} ({chucvu})", "Đăng nhập thành công");
                        this.Hide();

                        var formchinh = new FormMain();
                        formchinh.NhanVien = nhanvien;
                        formchinh.ShowDialog();

                        this.txtPass.Clear();
                        this.Show();
                    }
                    else
                    {
                        MessageBox.Show("Mật khẩu không chính xác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Tài khoản không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NutThoatNhan(object sender, EventArgs e)
        {
            DialogResult ketqua = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ketqua == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void HopChonHienThiMatKhauThayDoi(object sender, EventArgs e)
        {
            txtPass.PasswordChar = HienThiMk.Checked ? '\0' : '*';
        }

        private void LabeledQuenMatKhauNhan(object sender, EventArgs e)
        {
            QuenMatKhauF quenmatkhauf = new QuenMatKhauF();
            this.Hide();
            quenmatkhauf.ShowDialog();
            this.Show();
        }

        private void FormDangNhapTaiLai(object sender, EventArgs e)
        {
            this.ActiveControl = txtUser;
        }

        private void HinhAnhNhan(object sender, EventArgs e)
        {

        }

        private void VanBanMatKhauThayDoi(object sender, EventArgs e)
        {

        }
    }
}