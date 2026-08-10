using System.Data;
using QuanLyGiay.Helpers;
using System.Globalization;
using System.Windows.Forms;
using QuanLyGiay.BLL;
using QuanLyGiay.GUI.Hóa_đơn;
using QuanLyGiay.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace QuanLyGiay.GUI
{
    public partial class PhieuXuatF : Form
    {
        private GenericBLL<ChiTietSanPham> _ctSanphamBLL = new GenericBLL<ChiTietSanPham>();
        private GenericBLL<PhieuXuat> _phieuXuatBLL = new GenericBLL<PhieuXuat>();
        private GenericBLL<PhieuXuatChiTiet> _ctPhieuXuatBLL = new GenericBLL<PhieuXuatChiTiet>();
        NhanVien _nhanVien;
        public PhieuXuatF(NhanVien nhanVien)
        {
            InitializeComponent();
            ThemeHelper.Apply(this);
            _nhanVien = nhanVien;
        }
        private void LoadSanPham()
        {
            var list = _ctSanphamBLL.GetAll(x => x.MaSpNavigation, x => x.MaMauNavigation, x => x.MaKichThuocNavigation);
            dtgDanhSachSP.DataSource = list.Select((sp, index) => new
            {
                STT = index + 1,
                MaSP = sp.MaCtsp,
                TenSP = sp.MaSpNavigation.TenSp,
                MauSac = sp.MaMauNavigation?.TenMau,
                KichThuoc = sp.MaKichThuocNavigation?.TenKichThuoc,
                SoLuong = sp.SoLuong,
                DonGiaNhap = sp.DonGiaNhap,
                DonGiaXuat = sp.DonGiaNhap * 1.2m
            }).ToList();
            dtgDanhSachSP.Columns["STT"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["MaSP"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["TenSP"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["MauSac"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["KichThuoc"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["SoLuong"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["DonGiaNhap"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["DonGiaXuat"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dtgDanhSachSP.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachSP.Columns["MaSP"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachSP.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachSP.Columns["DonGiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachSP.Columns["DonGiaXuat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dtgDanhSachSP.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
            dtgDanhSachSP.Columns["DonGiaXuat"].DefaultCellStyle.Format = "N0";

            dtgDanhSachSP.Columns["MaSP"].HeaderText = "Mã sản phẩm";
            dtgDanhSachSP.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            dtgDanhSachSP.Columns["MauSac"].HeaderText = "Màu sắc";
            dtgDanhSachSP.Columns["KichThuoc"].HeaderText = "Kích thước";
            dtgDanhSachSP.Columns["SoLuong"].HeaderText = "Số lượng";
            dtgDanhSachSP.Columns["DonGiaNhap"].HeaderText = "Đơn giá nhập";
            dtgDanhSachSP.Columns["DonGiaXuat"].HeaderText = "Đơn giá xuất";

            dtgDanhSachSP.Columns["TenSP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        }


        private void LoadPhieuXuat()
        {
            var list = _phieuXuatBLL.GetAll(x => x.MaKhNavigation, x => x.MaNvNavigation).Where(x => x.TrangThaiThanhToan == "Chưa thanh toán");
            dtgDanhSachHD.DataSource = list.Select((px, index) => new
            {
                STT = index + 1,
                MaPX = px.MaPhieuXuat,
                TenKH = px.MaKhNavigation.Ten,
                TenNV = px.MaNvNavigation.HoTen,
                NgayXuat = px.NgayXuat,
                TrangThai = px.TrangThaiThanhToan,
            }).ToList();
            if (dtgDanhSachHD.Rows.Count <= 0)
            {
                btnXoa.Enabled = false; 
                btnSua.Enabled = false; 
                btnThem.Enabled = false; 
            }
            else
            {
                btnXoa.Enabled = true; 
                btnSua.Enabled = true; 
                btnThem.Enabled = true; 
            }

            dtgDanhSachHD.Columns["STT"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachHD.Columns["MaPX"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachHD.Columns["TenKH"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachHD.Columns["NgayXuat"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachHD.Columns["TrangThai"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dtgDanhSachHD.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachHD.Columns["MaPX"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachHD.Columns["NgayXuat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            dtgDanhSachHD.Columns["MaPX"].HeaderText = "Mã phiếu xuất";
            dtgDanhSachHD.Columns["TenKH"].HeaderText = "Tên khách hàng";
            dtgDanhSachHD.Columns["NgayXuat"].HeaderText = "Ngày xuất";
            dtgDanhSachHD.Columns["TrangThai"].HeaderText = "Trạng thái";
            dtgDanhSachHD.Columns["TenNV"].HeaderText = "Tên nhân viên";


            if (dtgDanhSachHD.Rows.Count > 0)
            {
                int maPX = Convert.ToInt32(dtgDanhSachHD.Rows[0].Cells["MaPX"].Value);
                var px = _phieuXuatBLL.GetById(maPX);
                LoadKhachHang(_phieuXuatBLL.GetById(maPX).MaKhNavigation); 
                lbNV.Text = "Nhân viên: " + px.MaNvNavigation.HoTen;
                LoadCTPX(maPX);
            }

        }
        private void LoadCTPX(int maPX)
        {
            var list = _ctPhieuXuatBLL.GetAll(
                    x => x.MaCtspNavigation.MaSpNavigation,
                    x => x.MaCtspNavigation.MaMauNavigation,
                    x => x.MaCtspNavigation.MaKichThuocNavigation,
                    x => x.MaPhieuXuatNavigation)
                    .Where(x => x.MaPhieuXuat == maPX)
                    .ToList();

            dtgGioHang.DataSource = list.Select((ct, index) => {
                decimal giaNhap = ct.MaCtspNavigation?.DonGiaNhap ?? 0;
                decimal giaBanHienTai = giaNhap * 1.2m;

                return new
                {
                    STT = index + 1,
                    MaCT = ct.MaCt,
                    TenSP = ct.MaCtspNavigation?.MaSpNavigation?.TenSp ?? "",
                    MauSac = ct.MaCtspNavigation?.MaMauNavigation?.TenMau ?? "",
                    KichThuoc = ct.MaCtspNavigation?.MaKichThuocNavigation?.TenKichThuoc ?? "",
                    SoLuong = ct.SoLuong,
                    DonGia = giaBanHienTai,
                    ThanhTien = ct.SoLuong * giaBanHienTai
                };
            }).ToList();

            lbTongtienhd.Text = "Tổng tiền: " + TinhTongTien().ToString("N0") + " VNĐ";
            dtgGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dtgGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            dtgGioHang.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgGioHang.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgGioHang.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgGioHang.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgGioHang.Columns["MaCT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewColumn column in dtgGioHang.Columns)
            {
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; 

            }

            dtgGioHang.Columns["MaCT"].HeaderText = "Mã chi tiết";
            dtgGioHang.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            dtgGioHang.Columns["MauSac"].HeaderText = "Màu sắc";
            dtgGioHang.Columns["KichThuoc"].HeaderText = "Kích thước";
            dtgGioHang.Columns["DonGia"].HeaderText = "Đơn giá";
            dtgGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dtgGioHang.Columns["SoLuong"].HeaderText = "Số lượng";

            dtgGioHang.Columns["TenSP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            if (dtgGioHang.Rows.Count <= 0)
            {
                btnXoa.Enabled = false; 
                btnSua.Enabled = false;
                txtTienkhach.ReadOnly = true; 
            }
            else
            {
                btnXoa.Enabled = true; 
                btnSua.Enabled = true; 
                txtTienkhach.ReadOnly = false; 

            }
        }

        private decimal TinhTongTien()
        {
            decimal tongTien = 0;
            foreach (DataGridViewRow row in dtgGioHang.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null)
                {
                    tongTien += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                }
            }

            return tongTien;
        }


        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void dtgDanhSachHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int maPx = Convert.ToInt32(dtgDanhSachHD.Rows[e.RowIndex].Cells[1].Value);

            var px = _phieuXuatBLL.GetById(maPx);

            LoadCTPX(maPx);
            LoadKhachHang(_phieuXuatBLL.GetById(maPx).MaKhNavigation); 
            lbNV.Text = "Nhân viên: " + px.MaNvNavigation.HoTen;

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgDanhSachHD.Rows.Count < 0)
            {
                MessageBox.Show("Vui lòng tạo phiếu xuất trước khi xóa sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var px = dtgDanhSachHD.CurrentRow.Cells["MaPX"].Value;
            var ctpx = dtgGioHang.CurrentRow?.Cells["MaCT"].Value;
            if (dtgGioHang.Rows.Count < 2)
            {
                MessageBox.Show("Không thể xóa sản phẩm vì giỏ hàng chỉ còn một sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (ctpx == null)
            {
                MessageBox.Show("Vui lòng chọn sản phầm trong giỏ để xóa"); return;
            }
            var ct = _ctPhieuXuatBLL.GetById((int)ctpx);
            var sp = _ctSanphamBLL.GetById(ct.MaCtsp);
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm {sp.MaSpNavigation.TenSp} không?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (sp != null)
                {
                    sp.SoLuong += ct.SoLuong;
                    _ctSanphamBLL.Update(sp);
                    _ctPhieuXuatBLL.Delete(ct.MaCt);
                    LoadSanPham();
                    LoadCTPX((int)px);
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm");
                }
            }
            else
            {
                return;
            }
        }
        private void HoaDon_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            LoadPhieuXuat();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var list = _ctSanphamBLL.GetAll(x => x.MaSpNavigation, x => x.MaMauNavigation, x => x.MaKichThuocNavigation)
                .Where(x => x.MaSpNavigation.TenSp.Contains(textBox1.Text, StringComparison.OrdinalIgnoreCase));
            dtgDanhSachSP.DataSource = list.Select((sp, index) => new
            {
                STT = index + 1,
                MaSP = sp.MaCtsp,
                TenSP = sp.MaSpNavigation.TenSp,
                MauSac = sp.MaMauNavigation?.TenMau,
                KichThuoc = sp.MaKichThuocNavigation?.TenKichThuoc,
                SoLuong = sp.SoLuong,
                DonGiaNhap = sp.DonGiaNhap,
                DonGiaXuat = sp.DonGiaXuat

            }).ToList();

            dtgDanhSachSP.Columns["STT"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["MaSP"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["TenSP"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["MauSac"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["KichThuoc"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["SoLuong"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["DonGiaNhap"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgDanhSachSP.Columns["DonGiaXuat"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;


            dtgDanhSachSP.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachSP.Columns["MaSP"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachSP.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachSP.Columns["DonGiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachSP.Columns["DonGiaXuat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachSP.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
            dtgDanhSachSP.Columns["DonGiaXuat"].DefaultCellStyle.Format = "N0";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dtgDanhSachHD.Rows.Count < 0)
            {
                MessageBox.Show("Vui lòng tạo phiếu xuất trước khi thêm sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            var sp = dtgDanhSachSP.CurrentRow.Cells["MaSP"].Value;
            var px = dtgDanhSachHD.CurrentRow.Cells["MaPX"].Value;
            var donGia = dtgDanhSachSP.CurrentRow.Cells["DonGiaXuat"].Value;
            var soLuong = 0;
            if (_ctPhieuXuatBLL.GetAll().FirstOrDefault(x => x.MaPhieuXuat == (int)px && x.MaCtsp == (int)sp) != null)
            {
                MessageBox.Show("Sản phẩm đã có trong giỏ hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            SoLuong soLuongForm = new SoLuong();
            soLuongForm.ShowDialog();
            soLuong = soLuongForm.SoLuongSanPham;
            if (soLuong == 0)
            {
                return;
            }
            var ctpx = new PhieuXuatChiTiet
            {
                MaCtsp = (int)sp,
                GiaBan = Convert.ToDecimal(donGia),
                SoLuong = soLuong,
                MaPhieuXuat = (int)px
            };

            var ctSanPham = _ctSanphamBLL.GetById(ctpx.MaCtsp);
            if (ctSanPham.SoLuong < soLuong)
            {
                MessageBox.Show("Số lượng sản phẩm không đủ để xuất", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            else
            {
                ctSanPham.SoLuong -= soLuong; 
                _ctSanphamBLL.Update(ctSanPham); 
                _ctPhieuXuatBLL.Add(ctpx);
                LoadSanPham();
                LoadCTPX((int)px); 

            }
        }
        private void btnTao_Click(object sender, EventArgs e)
        {
            KhachHangF khachHangForm = new KhachHangF();
            khachHangForm.ShowDialog();
            var kh = khachHangForm.Kh;
            if (kh == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng trước khi tạo phiếu xuất", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            var nhanVien = _nhanVien;
            if (nhanVien == null)
            {
                MessageBox.Show("Vui lòng đăng nhập trước khi tạo phiếu xuất", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            if (kh == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng trước khi tạo phiếu xuất", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            var phieuXuat = new PhieuXuat()
            {
                MaKh = kh.MaKh, 
                MaNv = nhanVien.Id,
                NgayXuat = DateOnly.FromDateTime(DateTime.Now),
                TrangThaiThanhToan = "Chưa thanh toán",
            };
            _phieuXuatBLL.Add(phieuXuat); 
            LoadPhieuXuat(); 
            dtgDanhSachHD.ClearSelection(); 

            dtgDanhSachHD.Rows[dtgDanhSachHD.Rows.Count - 1].Selected = true; 
            dtgDanhSachHD.CurrentCell = dtgDanhSachHD.Rows[dtgDanhSachHD.Rows.Count - 1].Cells[0]; 
            dtgDanhSachHD.FirstDisplayedScrollingRowIndex = dtgDanhSachHD.Rows.Count - 1;

            LoadCTPX(phieuXuat.MaPhieuXuat); 


        }
        private void LoadKhachHang(KhachHang khachHang)
        {
            txtTen.Text = khachHang.Ten;
            txtsdt.Text = khachHang.Sdt;
        }


        private void ResetForm_XuatHang()
        {
            txtsdt.Clear();

            txtTen.Clear();

            txtTienkhach.Clear();
            txtsdt.Clear();
            txtTen.Clear();

            lbNV.Text = "Nhân viên: ";
            lbTongtienhd.Text = "Tổng tiền: 0";

            dtgGioHang.DataSource = null;
            LoadSanPham();
            LoadPhieuXuat();
        }
        bool isTyping = false;

        private void txtTienkhach_TextChanged(object sender, EventArgs e)
        {


            var px = dtgDanhSachHD.CurrentRow?.Cells["MaPX"].Value;
            if (px == null)
            {

                txtTienkhach.Clear(); 
                return;
            }


            if (isTyping) return;

            isTyping = true;

            TextBox txt = sender as TextBox;
            string text = txt.Text;
            string clean = new string(text.Where(char.IsDigit).ToArray());

            if (decimal.TryParse(clean, out decimal value))
            {
                txt.Text = string.Format(CultureInfo.GetCultureInfo("en-US"), "{0:N0}", value);
                txt.SelectionStart = txt.Text.Length; 
                var tongTien = TinhTongTien(); 
                var tienKhach = value;
                var tienThua = tienKhach - tongTien;

                if (tienThua >= 0)
                    lbTienthua.Text = "Tiền thừa: " + tienThua.ToString("C0", CultureInfo.GetCultureInfo("vi-VN"));

                else
                    lbTienthua.Text = "Chưa đủ tiền!";
            }
            else
            {
                lbTienthua.Text = "Tiền thừa: 0 đ";
            }

            isTyping = false;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            var pxXoa = dtgDanhSachHD.CurrentRow?.Cells["MaPX"].Value;
            if (pxXoa == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu xuất để hủy", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return; 
            }

            var px = _phieuXuatBLL.GetById((int)pxXoa);
            var list = _ctPhieuXuatBLL.GetAll().Where(x => x.MaPhieuXuat == (int)pxXoa).ToList();
            foreach (var item in list)
            {
                var ctsp = _ctSanphamBLL.GetById(item.MaCtsp);
                if (ctsp != null)
                {
                    ctsp.SoLuong += item.SoLuong; 
                    _ctSanphamBLL.Update(ctsp); 

                }
            }

            px.TrangThaiThanhToan = "Đã hủy"; 

            _phieuXuatBLL.Update(px); 
            LoadPhieuXuat(); 
            ResetForm_XuatHang(); 
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgDanhSachHD.Rows.Count <= 0)
            {
                MessageBox.Show("Vui lòng tạo phiếu xuất trước khi sửa sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            var ctpx = dtgGioHang.CurrentRow?.Cells["MaCT"].Value;
            if (ctpx == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm trong giỏ hàng để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var ct = _ctPhieuXuatBLL.GetById((int)ctpx);
            var sp = _ctSanphamBLL.GetById(ct.MaCtsp);
            if (sp == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SoLuong soLuongForm = new SoLuong();

            soLuongForm.ShowDialog();
            int soLuong = soLuongForm.SoLuongSanPham;
            if (soLuong == 0)
            {
                return; 
            }

            if (soLuong > sp.SoLuong + ct.SoLuong)
            {
                MessageBox.Show("Số lượng sản phẩm không đủ để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            sp.SoLuong += ct.SoLuong - soLuong; 
            _ctSanphamBLL.Update(sp); 
            ct.SoLuong = soLuong; 
            _ctPhieuXuatBLL.Update(ct); 
            LoadSanPham(); 
            LoadCTPX((int)dtgDanhSachHD.CurrentRow.Cells["MaPX"].Value); 
            MessageBox.Show("Cập nhật số lượng sản phẩm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            var px = dtgDanhSachHD.CurrentRow?.Cells["MaPX"].Value;
            if (px == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu xuất để thanh toán", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var phieuXuat = _phieuXuatBLL.GetById((int)px);
            var list = _ctPhieuXuatBLL.GetAll().Where(x => x.MaPhieuXuat == (int)px).ToList();
            if (list.Count() == 0)
            {
                MessageBox.Show("Giỏ hàng không có sản phẩm nào để thanh toán", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tienKhach = 0;
            string raw = txtTienkhach.Text.Trim()
                .Replace(".", "")
                .Replace(",", "")
                .Replace("đ", "")
                .Replace("VNĐ", "")
                .Trim();

            if (!decimal.TryParse(raw, out tienKhach))
            {
                MessageBox.Show("Xin vui lòng nhập số tiền hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var tongTien = TinhTongTien();
            if (tienKhach < tongTien)
            {
                MessageBox.Show("Số tiền khách đưa không đủ để thanh toán", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (phieuXuat == null)
            {
                MessageBox.Show("Phiếu xuất không tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            phieuXuat.TrangThaiThanhToan = "Đã thanh toán";
            _phieuXuatBLL.Update(phieuXuat);

            if (MessageBox.Show("Bạn có muốn in hóa đơn không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string folderPath = Path.Combine(Application.StartupPath, @"..\..\..\GUI\PhieuXuat\HoaDon");
                folderPath = Path.GetFullPath(folderPath);

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, $"HoaDon_{phieuXuat.MaPhieuXuat}.pdf");

                XuatHoaDonPDF(
                    filePath,
                    phieuXuat.MaPhieuXuat.ToString(),
                    phieuXuat.MaKhNavigation.Ten,
                    DateTime.Now, 
                    tongTien,
                    tienKhach,
                    list
                );
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể tự động mở hóa đơn: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            MessageBox.Show("Thanh toán thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetForm_XuatHang();
            LoadPhieuXuat();
        }
        public static void XuatHoaDonPDF(string filePath, string maHoaDon, string tenKhach, DateTime ngayLap, decimal tongTien, decimal tienKhach, List<PhieuXuatChiTiet> chiTiet)
        {
            Document document = new Document(PageSize.A4, 36, 36, 36, 36);
            try
            {
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arialuni.ttf");
                if (!File.Exists(fontPath))
                {
                    fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf");
                }
                BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                iTextSharp.text.Font titleFont = new iTextSharp.text.Font(baseFont, 22, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font normalFont = new iTextSharp.text.Font(baseFont, 13, iTextSharp.text.Font.NORMAL);
                iTextSharp.text.Font tableHeaderFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font summaryFont = new iTextSharp.text.Font(baseFont, 18, iTextSharp.text.Font.BOLD);
                Paragraph title = new Paragraph("HÓA ĐƠN BÁN HÀNG\n\n", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                document.Add(title);
                Paragraph info = new Paragraph();
                info.Add(new Chunk($"Mã hóa đơn: {maHoaDon}\n", normalFont));
                info.Add(new Chunk($"Khách hàng: {tenKhach}\n", normalFont));
                info.Add(new Chunk($"Ngày lập: {ngayLap:dd/MM/yyyy HH:mm:ss}\n\n", normalFont)); 
                document.Add(info);

                PdfPTable table = new PdfPTable(5);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 10f, 45f, 15f, 15f, 15f });

                string[] headers = { "STT", "Tên sản phẩm", "Số lượng", "Đơn giá", "Thành tiền" };
                for (int i = 0; i < headers.Length; i++)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(headers[i], tableHeaderFont));
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 5;
                    table.AddCell(cell);
                }

                int count = 1;
                foreach (var item in chiTiet)
                {
                    PdfPCell cellStt = new PdfPCell(new Phrase((count++).ToString(), normalFont));
                    cellStt.HorizontalAlignment = Element.ALIGN_CENTER;
                    cellStt.Padding = 5;
                    table.AddCell(cellStt);

                    string tenSp = item.MaCtspNavigation?.MaSpNavigation?.TenSp ?? "";
                    PdfPCell cellTenSp = new PdfPCell(new Phrase(tenSp, normalFont));
                    cellTenSp.HorizontalAlignment = Element.ALIGN_LEFT;
                    cellTenSp.Padding = 5;
                    table.AddCell(cellTenSp);

                    PdfPCell cellSoLuong = new PdfPCell(new Phrase(item.SoLuong.ToString(), normalFont));
                    cellSoLuong.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellSoLuong.Padding = 5;
                    table.AddCell(cellSoLuong);

                    PdfPCell cellGiaBan = new PdfPCell(new Phrase(item.GiaBan.ToString("N0"), normalFont));
                    cellGiaBan.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellGiaBan.Padding = 5;
                    table.AddCell(cellGiaBan);

                    PdfPCell cellThanhTien = new PdfPCell(new Phrase((item.SoLuong * item.GiaBan).ToString("N0"), normalFont));
                    cellThanhTien.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellThanhTien.Padding = 5;
                    table.AddCell(cellThanhTien);
                }

                document.Add(table);
                document.Add(new Paragraph("\n\n"));

                // 4. Tổng tiền
                Paragraph pTongCong = new Paragraph($"Tổng cộng: {tongTien:N0} VND", summaryFont);
                pTongCong.Alignment = Element.ALIGN_RIGHT;
                document.Add(pTongCong);

                document.Add(new Paragraph("\n"));
                Paragraph pTienKhach = new Paragraph($"Tiền khách trả: {tienKhach:N0} VND", summaryFont);
                pTienKhach.Alignment = Element.ALIGN_RIGHT;
                document.Add(pTienKhach);

                document.Add(new Paragraph("\n"));
                Paragraph pTienThua = new Paragraph($"Tiền trả lại: {tienKhach - tongTien:N0} VND", summaryFont);
                pTienThua.Alignment = Element.ALIGN_RIGHT;
                document.Add(pTienThua);

                // 5. Cảm ơn
                document.Add(new Paragraph("\n\n\n"));
                Paragraph pCamOn = new Paragraph("Cảm ơn quý khách!", normalFont);
                pCamOn.Alignment = Element.ALIGN_LEFT;
                document.Add(pCamOn);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xuất PDF: " + ex.Message);
            }
            finally
            {
                document.Close();
            }
        }

        private void dtgGioHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void dtgDanhSachHD_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}

