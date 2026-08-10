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
using QuanLyGiay.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyGiay.GUI
{
    public partial class QuanLyNCC : Form
    {
        GenericBLL<NhaCungCap> nhaCungCapBAL;
        public QuanLyNCC()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);
            nhaCungCapBAL = new GenericBLL<NhaCungCap>();
        }
        private void LoadNCC()
        {
            var danhSachNCC = nhaCungCapBAL.GetAll();
            dtgDanhSachNCC.DataSource = danhSachNCC;

            dtgDanhSachNCC.Columns["MaNcc"].HeaderText = "Mã nhà cung cấp";
            dtgDanhSachNCC.Columns["TenNcc"].HeaderText = "Tên nhà cung cấp";
            dtgDanhSachNCC.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            dtgDanhSachNCC.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dtgDanhSachNCC.Columns["Email"].HeaderText = "Email";

            foreach (DataGridViewColumn column in dtgDanhSachNCC.Columns)
            {
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn thêm nhà cung cấp mới không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            AddAndUpdate form = new AddAndUpdate(null);
            form.ShowDialog();
            LoadNCC();
            ClearForm();
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgDanhSachNCC.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 nhà cung cấp để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var maNCC = dtgDanhSachNCC.SelectedRows[0].Cells["MaNcc"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(maNCC))
            {
                MessageBox.Show("Không tìm thấy mã nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var ncc = nhaCungCapBAL.GetAll().FirstOrDefault(n => n.MaNcc.ToString() == maNCC);
            if (ncc == null)
            {
                MessageBox.Show("Nhà cung cấp không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn cập nhật nhà cung cấp không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            AddAndUpdate form = new AddAndUpdate(ncc);
            form.ShowDialog();
            LoadNCC();
            ClearForm();
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadNCC();
            ClearForm();

        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgDanhSachNCC.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 nhà cung cấp để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var maNCC = dtgDanhSachNCC.SelectedRows[0].Cells["MaNcc"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(maNCC))
            {
                MessageBox.Show("Không tìm thấy mã nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                nhaCungCapBAL.Delete(int.Parse(maNCC));
                MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNCC();
                ClearForm();
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Không thể xóa nhà cung cấp này vì đã có dữ liệu sản phẩm/phiếu nhập liên quan!\n\nLỗi chi tiết: " + inner,
                                "Lỗi xóa dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dtgDanhSachNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dtgDanhSachNCC.Rows[e.RowIndex];
            txtMaNCC.Text = row.Cells["MaNcc"].Value.ToString();
            txtTenNCC.Text = row.Cells["TenNcc"].Value.ToString();
            txtSDT.Text = row.Cells["SoDienThoai"].Value.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
        }
        private void QuanLyNCC_Load(object sender, EventArgs e)
        {
            LoadNCC();
            ClearForm();
            string chucVu = Program.ChucVuDangNhap;
            if (chucVu == "Nhân viên kiểm kho")
            {
                btnThem.Visible = false;
                btnSua.Visible = false;
                btnXoa.Visible = false;
                txtTenNCC.ReadOnly = true;
                txtDiaChi.ReadOnly = true;
                txtSDT.ReadOnly = true;
                txtEmail.ReadOnly = true;
                btnLamMoi.Visible = true;
            }
        }
        private void ClearForm()
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
        }
        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTim.Text.Trim().ToLower();

            var ketQua = nhaCungCapBAL.GetAll()
               .Where(ncc =>
                    ncc.TenNcc.ToLower().Contains(tuKhoa)                
                )
                .ToList();
            dtgDanhSachNCC.DataSource = ketQua;

        }
        private void groupBoxTTNCC_Enter(object sender, EventArgs e)
        {
        }
        private void txtMaNCC_TextChanged(object sender, EventArgs e)
        {

        }
        private void dtgDanhSachNCC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
