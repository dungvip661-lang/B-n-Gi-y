using QuanLyGiay.BLL;
using QuanLyGiay.Helpers;
using QuanLyGiay.GUI;
using QuanLyGiay.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyGiay
{
    public partial class QuanLySanPham : Form
    {
        GenericBLL<ChiTietSanPham> ctspBll = new GenericBLL<ChiTietSanPham>();
        GenericBLL<KichThuoc> ktBll = new GenericBLL<KichThuoc>();
        GenericBLL<MauSac> msBll = new GenericBLL<MauSac>();
        GenericBLL<ThuongHieu> thBll = new GenericBLL<ThuongHieu>();
        GenericBLL<NhaCungCap> nccBll = new GenericBLL<NhaCungCap>();
        public QuanLySanPham()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);
            LoadDSSP();
            LoadDsKt();
            LoadDsMs();
            LoadTh();
            LoadKt();
            LoadMs();
            LoadNcc();
            rbConHang.Checked = true;
            btnLuuAddSP.Visible = false;
            btnLuuEditSP.Visible = false;
            btnHuyLuu.Visible = false;
        }
        #region Tab Thông Tin Sản Phẩm
        private void LoadDSSP()
        {
            var ds = ctspBll.GetAll(x => x.MaSpNavigation.MaNccNavigation, x => x.MaMauNavigation, x => x.MaKichThuocNavigation, x => x.MaSpNavigation.MaThuongHieuNavigation)
                .Select((x, Index) => new
                {
                    STT = Index + 1,
                    x.MaCtsp,
                    x.MaSpNavigation.TenSp,
                    x.DonGiaNhap,
                    x.SoLuong,
                    x.MaKichThuocNavigation?.TenKichThuoc,
                    x.MaSpNavigation.MaThuongHieuNavigation?.TenThuongHieu,
                    TenMau = x.MaMauNavigation?.TenMau,
                    x.MaSpNavigation.MaNccNavigation?.TenNcc,
                    x.MaSpNavigation.TrangThai
                }).ToList();
            dtgThongTinSP.DataSource = ds;
        }
        private void LoadKt()
        {
            var dskt = ktBll.GetAll();
            cbKichThuoc.DataSource = dskt;
            cbKichThuoc.DisplayMember = "TenKichThuoc";
            cbKichThuoc.ValueMember = "MaKichThuoc";
        }
        private void LoadMs()
        {
            var dsMs = msBll.GetAll();
            cbMau.DataSource = dsMs;
            cbMau.DisplayMember = "TenMau";
            cbMau.ValueMember = "MaMau";
        }
        private void LoadTh()
        {
            var dsThuongHieu = thBll.GetAll()
                .Select((x, Index) => new
                {
                    STT = Index + 1,
                    x.MaThuongHieu,
                    x.TenThuongHieu
                }).ToList();

            cbTH.DataSource = dsThuongHieu;
            cbTH.DisplayMember = "TenThuongHieu";
            cbTH.ValueMember = "MaThuongHieu";

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dsThuongHieu;
        }
        private void LoadNcc()
        {
            var dsNcc = nccBll.GetAll();
            cbNcc.DataSource = dsNcc;
            cbNcc.DisplayMember = "TenNcc";
            cbNcc.ValueMember = "MaNcc";
        }
        private void Clear()
        {
            txtMa.Clear();
            txtTen.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
            txtTim.Clear();
            if (cbTH.Items.Count > 0) cbTH.SelectedIndex = 0;
            if (cbMau.Items.Count > 0) cbMau.SelectedIndex = 0;
            if (cbKichThuoc.Items.Count > 0) cbKichThuoc.SelectedIndex = 0;
            if (cbNcc.Items.Count > 0) cbNcc.SelectedIndex = 0;

            rbConHang.Checked = true;
        }
        private void addSp()
        {
            try
            {
                if (!decimal.TryParse(txtDonGia.Text, out decimal donGiaNhap) ||
                    !int.TryParse(txtSoLuong.Text, out int soLuong) ||
                    soLuong < 0 || donGiaNhap < 0)
                {
                    MessageBox.Show("Đơn giá và số lượng phải là số dương!", "Thông báo");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên sản phẩm!");
                    return;
                }
                SanPham sp = new SanPham();
                sp.TenSp = txtTen.Text.Trim();
                sp.MaNcc = Convert.ToInt32(cbNcc.SelectedValue);
                sp.MaThuongHieu = Convert.ToInt32(cbTH.SelectedValue);
                sp.TrangThai = rbConHang.Checked ? "Còn hàng" : "Ngừng kinh doanh";

                ChiTietSanPham ctsp = new ChiTietSanPham();
                ctsp.DonGiaNhap = donGiaNhap;
                ctsp.SoLuong = soLuong;
                ctsp.MaKichThuoc = Convert.ToInt32(cbKichThuoc.SelectedValue);
                ctsp.MaMau = Convert.ToInt32(cbMau.SelectedValue);

                ctsp.MaSpNavigation = sp;

                ctspBll.Add(ctsp);

                LoadDSSP();
                Clear();
                MessageBox.Show("Thêm sản phẩm và chi tiết thành công!");

                ResetGiaoDienBanDau();
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi Database: " + inner);
            }
        }
        private void deleteSp()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMa.Text))
                {
                    MessageBox.Show("Vui lòng chọn dữ liệu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = int.Parse(txtMa.Text);

                var timId = ctspBll.GetAll(x => x.MaSpNavigation).FirstOrDefault(x => x.MaCtsp == id);

                if (timId == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa sản phẩm này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.No)
                    return;
                int maSp = timId.MaSp;
                ctspBll.Delete(id);

                bool conChiTietKhac = ctspBll.Exists(x => x.MaSp == maSp);
                if (!conChiTietKhac)
                {
                    GenericBLL<SanPham> spBll = new GenericBLL<SanPham>();
                    spBll.Delete(maSp);
                }

                LoadDSSP();
                Clear();

                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException != null ? ex.InnerException.Message : ex.Message;

                if (inner.Contains("FOREIGN KEY") || inner.Contains("REFERENCE"))
                {
                    MessageBox.Show("Không thể xóa sản phẩm này vì đã có dữ liệu hóa đơn/phếu nhập liên quan!\n\nGợi ý: Bạn nên chuyển trạng thái sang 'Ngừng kinh doanh' thay vì xóa.",
                                    "Cảnh báo ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi Database: " + inner, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void editSp()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMa.Text))
                {
                    MessageBox.Show("Vui lòng chọn dữ liệu cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtMa.Text, out int id))
                {
                    MessageBox.Show("Mã sản phẩm không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTen.Text) ||
                    !decimal.TryParse(txtDonGia.Text, out decimal donGiaNhap) ||
                    !int.TryParse(txtSoLuong.Text, out int soLuong) ||
                    soLuong < 0 || donGiaNhap < 0)
                {
                    MessageBox.Show("Vui lòng nhập đúng và đầy đủ thông tin hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var ctsp = ctspBll.GetAll(x => x.MaSpNavigation).FirstOrDefault(x => x.MaCtsp == id);

                if (ctsp == null)
                {
                    MessageBox.Show("Dữ liệu không tồn tại hoặc đã bị xóa trước đó. Vui lòng làm mới lại danh sách!",
                                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LoadDSSP();
                    ResetGiaoDienBanDau();
                    return;
                }

                ctsp.DonGiaNhap = donGiaNhap;
                ctsp.SoLuong = soLuong;
                ctsp.MaKichThuoc = Convert.ToInt32(cbKichThuoc.SelectedValue);
                ctsp.MaMau = Convert.ToInt32(cbMau.SelectedValue);

                if (ctsp.MaSpNavigation != null)
                {
                    ctsp.MaSpNavigation.TenSp = txtTen.Text.Trim();
                    ctsp.MaSpNavigation.MaThuongHieu = Convert.ToInt32(cbTH.SelectedValue);
                    ctsp.MaSpNavigation.MaNcc = Convert.ToInt32(cbNcc.SelectedValue);
                    ctsp.MaSpNavigation.TrangThai = rbConHang.Checked ? "Còn hàng" : "Ngừng kinh doanh";
                }

                ctspBll.Update(ctsp);

                LoadDSSP();
                Clear();
                MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetGiaoDienBanDau();
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi Database: " + inner, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void findSp()
        {
            string keyword = txtTim.Text.Trim().ToLower();
            var danhSach = ctspBll.GetAll(x => x.MaSpNavigation);

            var ketQua = danhSach.Where(x =>
                x.MaSpNavigation.TenSp.ToLower().Contains(keyword) ||
                x.MaSpNavigation.MaThuongHieuNavigation.TenThuongHieu.ToString().ToLower().Contains(keyword) ||
                x.MaSpNavigation.MaNccNavigation.TenNcc.ToString().ToLower().Contains(keyword)
            ).Select((x, Index) => new
            {
                STT = Index + 1,
                x.MaCtsp,
                x.MaSpNavigation.TenSp,
                x.DonGiaNhap,
                x.SoLuong,
                x.MaKichThuocNavigation?.TenKichThuoc,
                x.MaSpNavigation.MaThuongHieuNavigation?.TenThuongHieu,
                x.MaMauNavigation?.TenMau,
                x.MaSpNavigation.MaNccNavigation?.TenNcc,
                x.MaSpNavigation.TrangThai
            }).ToList();

            dtgThongTinSP.DataSource = ketQua;
        }


        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void QuanLySanPham_Load(object sender, EventArgs e)
        {
            LoadKt(); LoadMs(); LoadTh(); LoadNcc(); LoadDSSP();

            int maVaiTro = Program.MaVaiTroDangNhap;
            string chucVu = Program.ChucVuDangNhap;

            if (maVaiTro != 1 && maVaiTro != 2)
            {
                btnThem.Visible = false;
                btnSua.Visible = false;
                btnXoa.Visible = false;
                btnLamMoi.Visible = true;

                if (tabControl1.TabPages.Contains(tabThuocTinh))
                {
                    tabControl1.TabPages.Remove(tabThuocTinh);
                }
                ThietLapCheDoChinhSua(false);
                txtTen.ReadOnly = true;
                txtDonGia.ReadOnly = true;
                txtSoLuong.ReadOnly = true;
                cbKichThuoc.Enabled = false;
                cbMau.Enabled = false;
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            Clear();
            txtMa.Text = SinhMaTuDong();
            txtMa.ReadOnly = true;
            txtMa.Enabled = false;

            ThietLapCheDoChinhSua(true);
            btnHuyLuu.Visible = true;
            btnLuuAddSP.Visible = true;

            btnThem.Visible = false;
            btnSua.Visible = false;
            btnXoa.Visible = false;
            btnLamMoi.Visible = false;

            txtTen.Focus();
        }
        private string SinhMaTuDong()
        {
            return "SP" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            ThietLapCheDoChinhSua(true);
            btnHuyLuu.Visible = true;
            btnLuuEditSP.Visible = true;

            btnThem.Visible = false;
            btnSua.Visible = false;
            btnXoa.Visible = false;
            btnLamMoi.Visible = false;
        }
        private void btnLuuAddSP_Click(object sender, EventArgs e)
        {
            addSp();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            deleteSp();
        }
        private void btnLuuEditSP_Click(object sender, EventArgs e)
        {
            editSp();
        }
        private void btnHuyLuu_Click(object sender, EventArgs e)
        {
            ResetGiaoDienBanDau();
            Clear();
        }
        private bool allowCellClick = true;

        private void dtgThongTinSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!allowCellClick || e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dtgThongTinSP.Rows[e.RowIndex];

                txtMa.Text = row.Cells["MaCtsp"].Value?.ToString();
                txtTen.Text = row.Cells["TenSp"].Value?.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
                cbKichThuoc.Text = row.Cells["TenKichThuoc"].Value?.ToString();
                cbMau.Text = row.Cells["TenMau"].Value?.ToString();
                cbTH.Text = row.Cells["TenThuongHieu"].Value?.ToString();
                cbNcc.Text = row.Cells["TenNcc"].Value?.ToString();
                txtDonGia.Text = row.Cells["DonGiaNhap"].Value?.ToString();

                string trangThai = row.Cells["TrangThai"].Value?.ToString();
                rbConHang.Checked = (trangThai == "Còn hàng");
                rbNgung.Checked = (trangThai == "Ngừng kinh doanh");

                ThietLapCheDoChinhSua(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi hiển thị chi tiết: " + ex.Message,
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ThietLapCheDoChinhSua(bool allows)
        {
            // TextBox
            txtTen.ReadOnly = !allows;
            txtDonGia.ReadOnly = !allows;
            txtSoLuong.ReadOnly = !allows;

            cbTH.Enabled = allows;
            cbMau.Enabled = allows;
            cbKichThuoc.Enabled = allows;
            cbNcc.Enabled = allows;

            rbConHang.Enabled = allows;
            rbNgung.Enabled = allows;
        }


        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            findSp();
        }
        #endregion
        #region Tab Thuộc Tính Sản Phẩm
        private void LoadDsKt()
        {
            var dsKt = ktBll.GetAll()
                .Select((x, Index) => new
                {
                    STT = Index + 1,
                    x.MaKichThuoc,
                    x.TenKichThuoc
                }).ToList();
            dgvKt.DataSource = dsKt;
        }

        private void LoadDsMs()
        {
            var dsMs = msBll.GetAll()
                .Select((x, Index) => new
                {
                    STT = Index + 1,
                    x.MaMau,
                    x.TenMau
                }).ToList();
            dgvMs.DataSource = dsMs;
        }
        private void AddKt()
        {
            try
            {
                string tenKt = txbKt.Text.Trim();
                if (string.IsNullOrWhiteSpace(tenKt))
                {
                    MessageBox.Show("Vui lòng nhập kích thước!");
                    return;
                }

                if (ktBll.Exists(x => x.TenKichThuoc.ToLower() == tenKt.ToLower()))
                {
                    MessageBox.Show("Kích thước này đã tồn tại!");
                    return;
                }

                ktBll.Add(new KichThuoc { TenKichThuoc = tenKt });
                LoadDsKt();
                txbKt.Clear();
                MessageBox.Show("Thêm kích thước thành công!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void AddMs()
        {
            try
            {
                string tenMoi = txbMs.Text.Trim();
                if (string.IsNullOrWhiteSpace(tenMoi))
                {
                    MessageBox.Show("Vui lòng nhập tên màu sắc!");
                    return;
                }
                if (msBll.Exists(x => x.TenMau.ToLower() == tenMoi.ToLower()))
                {
                    MessageBox.Show("Tên màu này đã tồn tại!");
                    return;
                }

                msBll.Add(new MauSac { TenMau = tenMoi });
                LoadDsMs();
                LoadMs();
                txbMs.Clear();
                MessageBox.Show("Thêm màu sắc thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void EditMs()
        {
            try
            {
                if (dgvMs.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn màu cần sửa!");
                    return;
                }

                int ma = int.Parse(dgvMs.CurrentRow.Cells["MaMau"].Value.ToString());
                var mau = msBll.GetById(ma);

                mau.TenMau = txbMs.Text.Trim();

                msBll.Update(mau);
                LoadDsMs();
                LoadMs();
                txbMs.Clear();
                MessageBox.Show("Sửa màu sắc thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
        private void DeleteMs()
        {
            try
            {
                if (dgvMs.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn màu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int ma = int.Parse(dgvMs.CurrentRow.Cells["MaMau"].Value.ToString());
                bool isUsed = ctspBll.Exists(x => x.MaMau == ma);
                if (isUsed)
                {
                    MessageBox.Show("Xóa màu sắc có thể ảnh hưởng đến sản phẩm liên quan hoặc không thể xóa do đang có sản phẩm sử dụng!",
                                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa màu này không?",
                                                       "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    msBll.Delete(ma);
                    LoadDsMs();
                    LoadMs();
                    txbMs.Clear();
                    MessageBox.Show("Xóa màu sắc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void editKt()
        {
            try
            {
                if (dgvKt.Rows.Count == 0)
                {
                    MessageBox.Show($"Vui lòng chọn dòng cần sửa!");
                    return;
                }

                var duLieu = int.Parse(dgvKt.CurrentRow.Cells["MaKichThuoc"].Value.ToString());
                var timDuLieu = ktBll.GetById(duLieu);

                timDuLieu.TenKichThuoc = txbKt.Text.Trim();

                ktBll.Update(timDuLieu);
                LoadDsKt();
                MessageBox.Show($"Sửa thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void deleteKt()
        {
            try
            {
                if (dgvKt.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn kích thước cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maKichThuoc = int.Parse(dgvKt.CurrentRow.Cells["MaKichThuoc"].Value.ToString());

                bool isUsed = ctspBll.Exists(x => x.MaKichThuoc == maKichThuoc);
                if (isUsed)
                {
                    MessageBox.Show("Xóa kích thước có thể ảnh hưởng đến sản phẩm liên quan hoặc không thể xóa do đang có sản phẩm sử dụng!",
                                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa kích thước này không?",
                                                       "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    ktBll.Delete(maKichThuoc);
                    LoadDsKt();
                    LoadKt();
                    txbKt.Clear();
                    MessageBox.Show("Xóa kích thước thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void btnAddKt_Click(object sender, EventArgs e)
        {
            AddKt();
        }

        private void btnEditKt_Click(object sender, EventArgs e)
        {
            editKt();
        }

        private void btnDeleteKt_Click(object sender, EventArgs e)
        {
            deleteKt();
        }

        private void btnAddMs_Click(object sender, EventArgs e)
        {
            AddMs();
            LoadMs();
            LoadDSSP();
        }

        private void btnEditMs_Click(object sender, EventArgs e)
        {
            EditMs();
        }

        private void btnDeleteMs_Click(object sender, EventArgs e)
        {
            DeleteMs();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txbMs.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txbKt.Clear();
        }

        private void dgvKt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvKt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvKt.Rows.Count) return;

            var val = dgvKt.Rows[e.RowIndex].Cells["TenKichThuoc"].Value;
            txbKt.Text = val != null ? val.ToString() : "";
        }
        private void dgvMs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvMs.Rows.Count)
            {
                var val = dgvMs.Rows[e.RowIndex].Cells["TenMau"].Value;
                txbMs.Text = val != null ? val.ToString() : "";
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                var val = dataGridView1.Rows[e.RowIndex].Cells["TenThuongHieu"].Value;
                textBox1.Text = val != null ? val.ToString() : "";
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtMa_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtDonGia_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbTH_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvMs_CellContentClick(object sender, EventArgs e)
        {

        }
        private void AddTH()
        {
            try
            {
                string tenTH = textBox1.Text.Trim();
                if (string.IsNullOrWhiteSpace(tenTH))
                {
                    MessageBox.Show("Vui lòng nhập tên thương hiệu!");
                    return;
                }

                if (thBll.Exists(x => x.TenThuongHieu.ToLower() == tenTH.ToLower()))
                {
                    MessageBox.Show("Thương hiệu này đã tồn tại!");
                    return;
                }

                thBll.Add(new ThuongHieu { TenThuongHieu = tenTH });
                LoadTh();
                textBox1.Clear();
                MessageBox.Show("Thêm thương hiệu thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
        private void EditTH()
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn thương hiệu cần sửa!");
                    return;
                }

                int ma = int.Parse(dataGridView1.CurrentRow.Cells["MaThuongHieu"].Value.ToString());
                var th = thBll.GetById(ma);

                th.TenThuongHieu = textBox1.Text.Trim();

                thBll.Update(th);
                LoadTh();
                textBox1.Clear();
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void deleteTH()
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn thương hiệu cần xóa!", "Thông báo");
                    return;
                }

                int ma = int.Parse(dataGridView1.CurrentRow.Cells["MaThuongHieu"].Value.ToString());
                bool isUsed = ctspBll.Exists(x => x.MaSpNavigation.MaThuongHieu == ma);
                if (isUsed)
                {
                    MessageBox.Show("Không thể xóa! Thương hiệu này đang được sử dụng cho sản phẩm trong kho.",
                                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa thương hiệu này?",
                                              "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    thBll.Delete(ma);
                    LoadTh();
                    textBox1.Clear();
                    MessageBox.Show("Xóa thương hiệu thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void btnAddTh_Click(object sender, EventArgs e)
        {
            AddTH();
            LoadDSSP();
        }

        private void btnEditTh_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có chắc chắn muốn sửa thương hiệu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                EditTH();
                LoadDSSP();
            }
        }
        private void btnDeleteTh_Click(object sender, EventArgs e)
        {
            deleteTH();
            LoadDSSP();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }
        private void ResetGiaoDienBanDau()
        {
            txtTen.ReadOnly = true;
            txtDonGia.ReadOnly = true;
            txtSoLuong.ReadOnly = true;

            btnHuyLuu.Visible = false;
            btnLuuEditSP.Visible = false;
            btnLuuAddSP.Visible = false;

            btnThem.Visible = true;
            btnSua.Visible = true;
            btnXoa.Visible = true;
            btnLamMoi.Visible = true;

            allowCellClick = true;
            ThietLapCheDoChinhSua(false);
        }
    }
}

