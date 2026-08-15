        using QuanLyGiay.BLL;
        using QuanLyGiay.Helpers;
        using QuanLyGiay.Models;
        using System;
        using System.Collections.Generic;
        using System.ComponentModel;
        using System.Data;
        using System.Drawing;
        using System.Linq;
        using System.Text;
        using System.Text.RegularExpressions;
        using System.Threading.Tasks;
        using System.Windows.Forms;

        namespace QuanLyGiay.GUI
        {
            public partial class QuanLyNhanVien : Form
            {
                GenericBLL<NhanVien> nvBll = new GenericBLL<NhanVien>();
                GenericBLL<ChucVu> cvBll = new GenericBLL<ChucVu>();
                GenericBLL<TaiKhoanNhanVien> tkBll = new GenericBLL<TaiKhoanNhanVien>();

                private bool allowCellClick1 = true;
                private bool allowCellClick2 = true;
            private bool isAddingTK = false;

                public QuanLyNhanVien()
                {
                    InitializeComponent();
                    ThemeHelper.Apply(this);
                    LoadDsNv();
                    LoadDsTk();
                    LoadCv();
                    rbHD.Checked = true;
                    btnLuu.Visible = false;
                    btnHuyLuu.Visible = false;
                    btnLuuThem.Visible = false;
                    btnHuyTK.Visible = false;
                    btnLuuAddTK.Visible = false;
                    btnLuuEditTK.Visible = false;
                }

                #region Tab Thông Tin Nhân Viên
                private void LoadDsNv()
                {
                    var dsnv = nvBll.GetAll(x => x.MaChucVuNavigation)
                        .Select((x, Index) => new
                        {
                            STT = Index + 1,
                            Id = x.Id,
                            HoTen = x.HoTen,
                            SoDienThoai = x.SoDienThoai,
                            Email = x.Email,
                            TenChucVu = x.MaChucVuNavigation != null ? x.MaChucVuNavigation.TenChucVu : ""
                        }).ToList();

                    dataGridView1.DataSource = dsnv;
                }
                private void LoadCv()
                {
                    var dsCv = cvBll.GetAll();
                    cbVaiTro.DataSource = dsCv;
                    cbVaiTro.DisplayMember = "TenChucVu";
                    cbVaiTro.ValueMember = "MaChucVu";
                }
                private void clear()
                {
                    txbMa.Clear();
                    txbHoTen.Clear();
                    txbSDT.Clear();
                    txbEmail.Clear();
                    txbTim.Clear();
                }
                private void addNv()
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(txbHoTen.Text))
                        {
                            MessageBox.Show("Vui lòng nhập họ tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string sdt = txbSDT.Text.Trim();
                        if (!Regex.IsMatch(sdt, @"^0\d{8,10}$"))
                        {
                            MessageBox.Show("Số điện thoại không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string email = txbEmail.Text.Trim().ToLower();
                        if (!email.EndsWith("@gmail.com"))
                        {
                            MessageBox.Show("Email phải có định dạng @gmail.com", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (nvBll.Exists(x => x.SoDienThoai == sdt))
                        {
                            MessageBox.Show("Số điện thoại này đã thuộc về nhân viên khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (nvBll.Exists(x => x.Email == email))
                        {
                            MessageBox.Show("Email này đã được sử dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        NhanVien nv = new NhanVien
                        {
                            HoTen = txbHoTen.Text.Trim(),
                            SoDienThoai = sdt,
                            Email = email,
                            MaChucVu = Convert.ToInt32(cbVaiTro.SelectedValue)
                        };

                        nvBll.Add(nv);
                        LoadDsNv();

                        txbHoTen.Clear();
                        txbSDT.Clear();
                        txbEmail.Clear();

                        MessageBox.Show($"Thêm thành công nhân viên: {nv.HoTen}\nMã Nhân Viên: {nv.Id}",
                                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnHuyLuu_Click(null, null);
                    }
                    catch (Exception ex)
                    {
                        string errorDetail = ex.InnerException?.InnerException?.Message
                                             ?? ex.InnerException?.Message
                                             ?? ex.Message;
                        MessageBox.Show($"Lỗi hệ thống/Database: {errorDetail}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                private void editNv()
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(txbMa.Text))
                        {
                            MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                            return;
                        }

                        var ma = int.Parse(txbMa.Text);
                        var timMa = nvBll.GetById(ma);

                        if (timMa == null)
                        {
                            MessageBox.Show("Không tìm thấy nhân viên trong hệ thống!");
                            return;
                        }

                        if (string.IsNullOrWhiteSpace(txbHoTen.Text))
                        {
                            MessageBox.Show("Vui lòng nhập họ tên.");
                            return;
                        }

                        if (!Regex.IsMatch(txbSDT.Text.Trim(), @"^0\d{8,}$"))
                        {
                            MessageBox.Show("Số điện thoại phải bắt đầu bằng số 0 và có ít nhất 9 chữ số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (string.IsNullOrWhiteSpace(txbEmail.Text) || !txbEmail.Text.Contains("@"))
                        {
                            MessageBox.Show("Vui lòng nhập email hợp lệ.");
                            return;
                        }

                        if (!txbEmail.Text.Trim().EndsWith("@gmail.com"))
                        {
                            MessageBox.Show("Email phải kết thúc bằng @gmail.com", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (nvBll.Exists(x => x.SoDienThoai == txbSDT.Text.Trim() && x.Id != ma))
                        {
                            MessageBox.Show("Số điện thoại đã tồn tại!");
                            return;
                        }

                        var emailNhap = txbEmail.Text.Trim().ToLower();
                        var nhanVienTrung = nvBll.GetAll().FirstOrDefault(x => x.Email.ToLower() == emailNhap && x.Id != ma);

                        if (nhanVienTrung != null)
                        {
                            MessageBox.Show($"Email đã tồn tại!\nNgười đang sử dụng: {nhanVienTrung.HoTen} (Mã NV: {nhanVienTrung.Id})",
                                            "Thông báo trùng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        timMa.HoTen = txbHoTen.Text.Trim();
                        timMa.SoDienThoai = txbSDT.Text.Trim();
                        timMa.Email = txbEmail.Text.Trim().ToLower();
                        timMa.MaChucVu = Convert.ToInt32(cbVaiTro.SelectedValue);

                        nvBll.Update(timMa);
                        LoadDsNv();
                        clear();

                        MessageBox.Show("Sửa thành công!");
                        btnHuyLuu_Click(null, null);
                    }
                    catch (Exception ex)
                    {
                        string errorDetail = ex.InnerException?.InnerException?.Message
                                             ?? ex.InnerException?.Message
                                             ?? ex.Message;

                        MessageBox.Show("Lỗi chi tiết từ hệ thống: " + errorDetail, "Lỗi Database",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                private void deletenv()
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(txbMa.Text))
                        {
                            MessageBox.Show("Vui lòng chọn dòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (!int.TryParse(txbMa.Text, out int ma))
                        {
                            MessageBox.Show("Mã nhân viên không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        var timMa = nvBll.GetById(ma);
                        if (timMa == null)
                        {
                            MessageBox.Show("Không tìm thấy nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Kiểm tra xem nhân viên này đã có tài khoản hay chưa
                        bool hasAccount = tkBll.Exists(x => x.NhanVienId == ma);
                        if (hasAccount)
                        {
                            MessageBox.Show("Nhân viên này hiện đang có tài khoản! Bạn cần xóa tài khoản của nhân viên này trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.No) return;

                        nvBll.Delete(timMa.Id);
                        LoadDsNv();
                        clear();

                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                private void findNv()
                {
                    try
                    {
                        var duLieu = txbTim.Text.Trim().ToLower();
                        var dsnv = nvBll.GetAll(x => x.MaChucVuNavigation)
                            .Where(x =>
                                (x.HoTen != null && x.HoTen.ToLower().Contains(duLieu)) ||
                                (x.SoDienThoai != null && x.SoDienThoai.ToLower().Contains(duLieu)) ||
                                (x.Email != null && x.Email.ToLower().Contains(duLieu)))
                            .Select((x, Index) => new
                            {
                                STT = Index + 1,
                                Id = x.Id,
                                HoTen = x.HoTen,
                                SoDienThoai = x.SoDienThoai,
                                Email = x.Email,
                                TenChucVu = x.MaChucVuNavigation != null ? x.MaChucVuNavigation.TenChucVu : ""
                            }).ToList();

                        dataGridView1.DataSource = dsnv;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                    }
                }
                private void txbTim_TextChanged(object sender, EventArgs e)
                {
                    findNv();
                }
                private void findTk()
                {
                    try
                    {
                        var duLieu = txbTimTk.Text.Trim().ToLower();
                        var ds = tkBll.GetAll();

                        string vaiTroHienTai = Program.ChucVuDangNhap;

                        var dsSearch = ds.Where(x =>
                            ((x.NhanVien != null && x.NhanVien.HoTen.ToLower().Contains(duLieu)) ||
                             (x.TenDangNhap != null && x.TenDangNhap.ToLower().Contains(duLieu)))
                        );

                        if (vaiTroHienTai != "Quản trị viên")
                        {
                            dsSearch = dsSearch.Where(x => x.NhanVienId == Program.MaNV);
                        }

                        var finalResult = dsSearch.Select((x, Index) => new
                        {
                            STT = Index + 1,
                            Id = x.Id,
                            NhanVienId = x.NhanVienId,
                            HoTen = x.NhanVien != null ? x.NhanVien.HoTen : "Chưa xác định",
                            TenDangNhap = x.TenDangNhap,
                            MatKhau = (vaiTroHienTai == "Quản trị viên") ? x.MatKhau : "********",
                            TrangThai = (x.TrangThai.ToString() == "1" || x.TrangThai == "Đang Hoạt Động") ? "Đang hoạt động" : "Ngừng hoạt động"
                        }).ToList();

                        dtgDanhSach.DataSource = finalResult;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                    }
                }
                private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
                {
                    if (tabControl1.SelectedTab == tabTK)
                    {
                        RefreshTaiKhoanTab();
                    }
                }
                private void RefreshTaiKhoanTab()
                {
                    try
                    {
                        LoadDsTk();
                        Clear2();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi làm mới giao diện: " + ex.Message, "Thông báo");
                    }
                }
                private void LoadComboBoxVaiTro()
                {
                    var danhSachVaiTro = new List<ChucVu>
                    {
                        new ChucVu { TenChucVu = "Quản lý kho", MaChucVu = 2 },
                        new ChucVu { TenChucVu = "Nhân viên kiểm kho", MaChucVu = 3 },
                        new ChucVu { TenChucVu = "Nhân viên bán hàng", MaChucVu = 4 }
                    };

                    if (Program.ChucVuDangNhap == "Quản trị viên")
                    {
                        danhSachVaiTro.Insert(0, new ChucVu { TenChucVu = "Quản trị viên", MaChucVu = 1 });
                    }

                    cbVaiTro.DataSource = danhSachVaiTro;
                    cbVaiTro.DisplayMember = "TenChucVu";
                    cbVaiTro.ValueMember = "MaChucVu";

                    if (cbVaiTro.Items.Count > 0)
                        cbVaiTro.SelectedIndex = 0;
                }

                private void PhanQuyenGiaoDien()
                {
                    string vaiTro = Program.ChucVuDangNhap;

                    if (vaiTro == "Nhân viên kiểm kho" || vaiTro == "Nhân viên bán hàng" || vaiTro == "Nhân viên nhập hàng")
                    {
                        txbHoTen.ReadOnly = true;
                        txbSDT.ReadOnly = true;
                        txbEmail.ReadOnly = true;
                        cbVaiTro.Enabled = false;

                        btnLuu.Visible = false;
                        btnXoa.Visible = false;
                    }
                }
                private void QuanLyNhanVien_Load(object sender, EventArgs e)
                {
                    LoadComboBoxVaiTro();
                    PhanQuyenGiaoDien();
                    cbVaiTro.Enabled = false;
                }
                private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
                {
                    if (!allowCellClick1) return;
                    try
                    {
                        if (e.RowIndex >= 0)
                        {
                            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                            txbMa.Text = row.Cells["Id"]?.Value?.ToString() ?? "";
                            txbHoTen.Text = row.Cells["HoTen"]?.Value?.ToString() ?? "";
                            txbSDT.Text = row.Cells["SoDienThoai"]?.Value?.ToString() ?? "";
                            txbEmail.Text = row.Cells["Email"]?.Value?.ToString() ?? "";

                            if (dataGridView1.Columns.Contains("TenChucVu") && row.Cells["TenChucVu"].Value != null)
                            {
                                cbVaiTro.Text = row.Cells["TenChucVu"].Value.ToString();
                            }
                            else if (dataGridView1.Columns.Contains("MaChucVu") && row.Cells["MaChucVu"].Value != null)
                            {
                                cbVaiTro.SelectedValue = row.Cells["MaChucVu"].Value;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi tại CellClick: " + ex.Message);
                    }
                }
                private void ThemNhanVien_Click(object sender, EventArgs e)
                {
                    button4.Visible = false;
                    button3.Visible = false;
                    button2.Visible = false;
                    button1.Visible = false;

                    btnLuuThem.Visible = true;
                    btnHuyLuu.Visible = true;

                    clear();
                    HienThiMaNvTiepTheo();

                    txbHoTen.ReadOnly = false;
                    txbSDT.ReadOnly = false;
                    txbEmail.ReadOnly = false;
                    cbVaiTro.Enabled = true;

                    allowCellClick1 = false;
                }
                private void button3_Click(object sender, EventArgs e)
                {
                    if (string.IsNullOrEmpty(txbMa.Text))
                    {
                        MessageBox.Show("Vui lòng chọn nhân viên cần sửa từ danh sách!");
                        return;
                    }

                    button4.Visible = false;
                    button3.Visible = false;
                    button2.Visible = false;
                    button1.Visible = false;

                    btnLuu.Visible = true;
                    btnHuyLuu.Visible = true;

                    txbHoTen.ReadOnly = false;
                    txbSDT.ReadOnly = false;
                    txbEmail.ReadOnly = false;
                    cbVaiTro.Enabled = true;
                }

                private void button2_Click(object sender, EventArgs e)
                {
                    deletenv();
                }
                private void button1_Click(object sender, EventArgs e)
                {
                    clear();
                }
                private void btnLuu_Click(object sender, EventArgs e)
                {
                    editNv();
                }
                private void btnHuyLuu_Click(object sender, EventArgs e)
                {
                    button4.Visible = true;
                    button3.Visible = true;
                    button2.Visible = true;
                    button1.Visible = true;
                    btnLuu.Visible = false;
                    btnHuyLuu.Visible = false;
                    btnLuuThem.Visible = false;

                    txbHoTen.ReadOnly = true;
                    txbSDT.ReadOnly = true;
                    txbEmail.ReadOnly = true;
                    cbVaiTro.Enabled = false;

                    clear();
                    HienThiMaNvTiepTheo();
                    allowCellClick1 = true;
                }

                private void btnLuuThem_Click(object sender, EventArgs e)
                {
                    addNv();
                }
                private void LoadDsTk()
                {
                    try
                    {
                        var data = tkBll.GetAll(x => x.NhanVien);

                        var dsTk = data.Select((x, Index) => new
                        {
                            STT = Index + 1,
                            Id = x.Id,
                            NhanVienId = x.NhanVienId,
                            HoTen = x.NhanVien != null ? x.NhanVien.HoTen : "Chưa xác định",
                            TenDangNhap = x.TenDangNhap,
                            MatKhau = x.MatKhau,
                            TrangThai = (x.TrangThai == "Đang Hoạt Động" || x.TrangThai == "1") ? "Đang hoạt động" : "Ngừng hoạt động"
                        }).ToList();

                        dtgDanhSach.DataSource = null;
                        dtgDanhSach.DataSource = dsTk;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi hiển thị danh sách: " + ex.Message);
                    }
                }
                private void HienThiMaTkTiepTheo()
                {
                    try
                    {
                        var dsTk = tkBll.GetAll();
                        int maxId = dsTk.Any() ? dsTk.Max(x => x.Id) : 0;
                        int maMoi = maxId + 1;

                        txbMaTk.Text = maMoi.ToString();
                        txbMaTk.ReadOnly = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi hiển thị mã tài khoản: " + ex.Message);
                    }
                }
                private void Clear2()
                {
                    HienThiMaTkTiepTheo();
                    txbTenNv.Clear();
                    txbTenDangNhap.Clear();
                    txbMk1.Clear();
                    txbTimTk.Clear();
                    rbHD.Checked = true;
                }
                private void AddTk()
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(txbTenNv.Text) ||
                            string.IsNullOrWhiteSpace(txbTenDangNhap.Text) ||
                            string.IsNullOrWhiteSpace(txbMk1.Text))
                        {
                            MessageBox.Show("Vui lòng nhập đầy đủ thông tin tài khoản!");
                            return;
                        }

                        TaiKhoanNhanVien tk = new TaiKhoanNhanVien();
                        tk.NhanVienId = int.Parse(txbTenNv.Text);
                        tk.TenDangNhap = txbTenDangNhap.Text.Trim();
                        tk.MatKhau = txbMk1.Text.Trim();
                        tk.TrangThai = rbHD.Checked ? "Đang Hoạt Động" : "Ngừng Hoạt Động";

                        if (tkBll.Exists(x => x.NhanVienId.ToString() == txbTenNv.Text))
                        {
                            MessageBox.Show($"Nhân viên này đã có tài khoản!");
                            return;
                        }
                        var nhanVien = nvBll.GetById(tk.NhanVienId);
                        if (nhanVien == null)
                        {
                            MessageBox.Show("Nhân viên này chưa tồn tại trong hệ thống!");
                            return;
                        }
                        if (tkBll.Exists(x => x.TenDangNhap.ToLower() == tk.TenDangNhap.ToLower()))
                        {
                            MessageBox.Show($"Tên tài khoản đã tồn tại!");
                            return;
                        }
                        tkBll.Add(tk);
                        LoadDsTk();

                        txbMaTk.Text = tk.Id.ToString();
                        txbTenNv.Clear();
                        txbTenDangNhap.Clear();
                        txbMk1.Clear();

                        MessageBox.Show($"Thêm thành công tài khoản (Mã TK: {tk.Id})!");
                        btnThem.Visible = true;
                        btnSua.Visible = true;
                        btnXoa.Visible = true;
                        btnLamMoi.Visible = true;

                        btnLuuAddTK.Visible = false;
                        btnLuuEditTK.Visible = false;
                        btnHuyTK.Visible = false;

                        txbTenNv.Enabled = false;
                        txbTenDangNhap.ReadOnly = true;
                        txbMk1.ReadOnly = true;

                        allowCellClick2 = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi xảy ra: " + ex.Message);
                    }
                }
                private void deleteTk()
                {
                    try
                    {
                        if (string.IsNullOrEmpty(txbMaTk.Text))
                        {
                            MessageBox.Show($"Vui lòng chọn tài khoản cần xóa!");
                            return;
                        }
                        var ma = int.Parse(txbMaTk.Text);
                        var timMa = tkBll.GetById(ma);

                        DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.No) return;

                        tkBll.Delete(timMa.Id);
                        LoadDsTk();
                        Clear2();

                        MessageBox.Show($"Xóa thành công!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi xảy ra: " + ex.Message);
                    }
                }
                private void editTk()
                {
                    try
                    {
                        if (string.IsNullOrEmpty(txbMaTk.Text))
                        {
                            MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                            return;
                        }

                        var ma = int.Parse(txbMaTk.Text);
                        var timMa = tkBll.GetById(ma);

                        if (timMa == null)
                        {
                            MessageBox.Show("Không tìm thấy tài khoản trong hệ thống!");
                            return;
                        }

                        if (string.IsNullOrWhiteSpace(txbTenDangNhap.Text) || string.IsNullOrWhiteSpace(txbMk1.Text))
                        {
                            MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!");
                            return;
                        }

                        if (txbTenDangNhap.Text.ToLower() != timMa.TenDangNhap.ToLower())
                        {
                            if (tkBll.Exists(x => x.TenDangNhap.ToLower() == txbTenDangNhap.Text.Trim().ToLower()))
                            {
                                MessageBox.Show("Tên đăng nhập này đã tồn tại, vui lòng chọn tên khác!");
                                return;
                            }
                        }

                        timMa.TenDangNhap = txbTenDangNhap.Text.Trim();
                        timMa.MatKhau = txbMk1.Text.Trim();
                        timMa.TrangThai = rbHD.Checked ? "Đang Hoạt Động" : "Ngừng Hoạt Động";

                        tkBll.Update(timMa);

                        LoadDsTk();
                        Clear2();

                        btnThem.Visible = true;
                        btnSua.Visible = true;
                        btnXoa.Visible = true;
                        btnLamMoi.Visible = true;

                        btnLuuAddTK.Visible = false;
                        btnLuuEditTK.Visible = false;
                        btnHuyTK.Visible = false;

                        txbTenNv.Enabled = false;
                        txbTenDangNhap.ReadOnly = true;
                        txbMk1.ReadOnly = true;

                        allowCellClick2 = true;

                        MessageBox.Show("Cập nhật tài khoản thành công!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xảy ra: " + ex.Message);
                    }
                }
                private void dtgDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
                {
                    if (!allowCellClick2) return;
                    try
                    {
                        if (e.RowIndex >= 0)
                        {
                            var row = dtgDanhSach.Rows[e.RowIndex];
                            txbMaTk.Text = row.Cells["id"].Value?.ToString() ?? "";
                            txbTenNv.Text = row.Cells["NhanVienId"].Value?.ToString() ?? "";
                            txbTenDangNhap.Text = row.Cells["TenDangNhap"].Value?.ToString() ?? "";
                            txbMk1.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";

                            string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";

                            if (trangThai.Equals("Đang hoạt động", StringComparison.OrdinalIgnoreCase))
                            {
                                rbHD.Checked = true;
                            }
                            else
                            {
                                rbNgung.Checked = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi: " + ex.Message);
                    }
                }
                private void btnThem_Click(object sender, EventArgs e)
                {
                    isAddingTK = true;
                    txbTenNv.ReadOnly = false;
                    txbTenNv.Enabled = true;
                    btnThem.Visible = false;
                    btnSua.Visible = false;
                    btnXoa.Visible = false;
                    btnLamMoi.Visible = false;

                    txbTenDangNhap.ReadOnly = false;
                    txbMk1.ReadOnly = false;

                    Clear2();

                    btnLuuAddTK.Visible = true;
                    btnHuyTK.Visible = true;

                    allowCellClick2 = false;
                }
                private void btnSua_Click(object sender, EventArgs e)
                {
                    isAddingTK = false;
                    txbTenNv.ReadOnly = false;
                    txbTenNv.Enabled = true;
                    btnThem.Visible = false;
                    btnSua.Visible = false;
                    btnXoa.Visible = false;
                    btnLamMoi.Visible = false;

                    btnLuuEditTK.Visible = true;
                    btnHuyTK.Visible = true;

                    txbMaTk.ReadOnly = true;
                    txbTenNv.Enabled = false;

                    txbTenDangNhap.ReadOnly = false;
                    txbMk1.ReadOnly = false;

                    rbHD.Enabled = true;
                    rbNgung.Enabled = true;
                }
                private void btnBatDauThem_Click(object sender, EventArgs e)
                {
                    txbMa.Text = SinhMaNhanVienTuDong();
                    txbMa.ReadOnly = true;

                    txbHoTen.Clear();
                    txbEmail.Clear();
                    txbSDT.Clear();
                }
                private string SinhMaNhanVienTuDong()
                {
                    string lastMa = "NV005";

                    if (string.IsNullOrEmpty(lastMa))
                    {
                        return "NV001";
                    }

                    int soHienTai = int.Parse(lastMa.Substring(2));
                    int soMoi = soHienTai + 1;

                    return "NV" + soMoi.ToString("D3");
                }
                private void btnXoa_Click(object sender, EventArgs e)
                {
                    deleteTk();
                }

                private void btnLamMoi_Click(object sender, EventArgs e)
                {
                    Clear2();
                }

                private void txbTimTk_TextChanged(object sender, EventArgs e)
                {
                    findTk();
                }

                private void btnHuyTK_Click(object sender, EventArgs e)
                {
                    btnThem.Visible = true;
                    btnSua.Visible = true;
                    btnXoa.Visible = true;
                    btnLamMoi.Visible = true;

                    txbTenNv.Enabled = false;
                    txbTenDangNhap.ReadOnly = true;
                    txbMk1.ReadOnly = true;

                    btnLuuAddTK.Visible = false;
                    btnLuuEditTK.Visible = false;
                    btnHuyTK.Visible = false;

                    allowCellClick2 = true;
                }

                private void btnLuuAddTK_Click(object sender, EventArgs e)
                {
                    if (isAddingTK)
                    {
                        AddTk();
                    }
                    else
                    {
                        editTk();
                    }
                }

                private void btnLuuEditTK_Click(object sender, EventArgs e)
                {
                    editTk();
                }

                private void HienThiMaNvTiepTheo()
                {
                    try
                    {
                        var dsnv = nvBll.GetAll();
                        int maxId = dsnv.Any() ? dsnv.Max(x => x.Id) : 0;
                        int maMoi = maxId + 1;

                        txbMa.Text = maMoi.ToString();
                        txbMa.ReadOnly = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi tự động sinh mã nhân viên: " + ex.Message);
                    }
                }

                private void txbMa_TextChanged(object sender, EventArgs e) { }
                private void groupBox4_Enter(object sender, EventArgs e) { }
                private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
                private void label6_Click(object sender, EventArgs e) { }
                #endregion
            }
        }