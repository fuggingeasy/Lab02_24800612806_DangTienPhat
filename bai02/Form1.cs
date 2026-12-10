using System.ComponentModel;
using System.Globalization;

namespace Bai02
{
    public partial class Form1 : Form
    {
        
        private readonly List<SinhVien> danhSachSV = new List<SinhVien>();

  
        private readonly string[] danhSachKhoa =
        {
            "Công nghệ thông tin",
            "Quản trị kinh doanh",
            "Kỹ thuật Công trình",
            "Ngôn ngữ Anh",
            "Dược"
        };

     
        private SinhVien? svDangChon = null;
        private bool dangCapNhatBoLocKhoa = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KhoiTaoDuLieuMau();
            KhoiTaoComboBoxKhoa();
            KhoiTaoCotDataGridView();
            rdoNam.Checked = true;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            CapNhatThongKeKhoa();
            CapNhatDataGridView();
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            if (svDangChon == null)
            {
                dgvSinhVien.ClearSelection();
            }
        }

        private void KhoiTaoComboBoxKhoa()
        {
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Items.Clear();
            foreach (string khoa in danhSachKhoa)
            {
                cboKhoa.Items.Add(khoa);
            }
            cboKhoa.SelectedIndex = 0;
        }

        private void KhoiTaoDuLieuMau()
        {
            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV001",
                HoTen = "Nguyễn Văn An",
                NgaySinh = new DateTime(2003, 5, 12),
                GioiTinh = "Nam",
                Khoa = "Công nghệ thông tin",
                DiemTB = 8.2
            });

            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV002",
                HoTen = "Trần Thị Bích",
                NgaySinh = new DateTime(2003, 8, 20),
                GioiTinh = "Nữ",
                Khoa = "Quản trị kinh doanh",
                DiemTB = 7.5
            });

            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV003",
                HoTen = "Lê Văn Cường",
                NgaySinh = new DateTime(2004, 1, 15),
                GioiTinh = "Nam",
                Khoa = "Kỹ thuật Công trình",
                DiemTB = null
            });
        }

        private void KhoiTaoCotDataGridView()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.Columns.Clear();

            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaSV",
                DataPropertyName = "MaSV",
                HeaderText = "Mã SV",
                FillWeight = 75
            });

            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHoTen",
                DataPropertyName = "HoTen",
                HeaderText = "Họ và Tên",
                FillWeight = 140
            });

            var colNgaySinh = new DataGridViewTextBoxColumn
            {
                Name = "colNgaySinh",
                DataPropertyName = "NgaySinh",
                HeaderText = "Ngày sinh",
                FillWeight = 90
            };
            colNgaySinh.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvSinhVien.Columns.Add(colNgaySinh);

            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGioiTinh",
                DataPropertyName = "GioiTinh",
                HeaderText = "Giới tính",
                FillWeight = 70
            });

            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colKhoa",
                DataPropertyName = "Khoa",
                HeaderText = "Khoa",
                FillWeight = 140
            });

            var colDiemTB = new DataGridViewTextBoxColumn
            {
                Name = "colDiemTB",
                DataPropertyName = "DiemTB",
                HeaderText = "Điểm TB",
                FillWeight = 75
            };
            colDiemTB.DefaultCellStyle.NullValue = "Chưa có";
            dgvSinhVien.Columns.Add(colDiemTB);
        }

        private void dgvSinhVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSinhVien.Columns[e.ColumnIndex].DataPropertyName == "DiemTB")
            {
                if (e.Value == null)
                {
                    e.Value = "Chưa có";
                    e.FormattingApplied = true;
                }
            }
        }

        private void CapNhatThongKeKhoa()
        {
            
            var thongKeTheoKhoa = danhSachSV
                .GroupBy(sv => sv.Khoa)
                .ToDictionary(g => g.Key, g => g.Count());

            if (thongKeTheoKhoa.Count == 0)
            {
                lblThongKeKhoa.Text = "Thống kê theo Khoa: Chưa có sinh viên";
            }
            else
            {
                string chuoiThongKe = string.Join("  |  ",
                    thongKeTheoKhoa.Select(kv => $"{kv.Key}: {kv.Value}"));
                lblThongKeKhoa.Text = $"Thống kê theo Khoa: {chuoiThongKe}";
            }

            dangCapNhatBoLocKhoa = true;
            string khoaDangLoc = LayTenKhoaDangLoc();

            cboLocKhoa.Items.Clear();
            cboLocKhoa.Items.Add($"Tất cả Khoa ({danhSachSV.Count})");
            int indexChon = 0;

            for (int i = 0; i < danhSachKhoa.Length; i++)
            {
                string tenKhoa = danhSachKhoa[i];
                int soLuong = thongKeTheoKhoa.TryGetValue(tenKhoa, out int sl) ? sl : 0;
                cboLocKhoa.Items.Add($"{tenKhoa} ({soLuong})");
                if (tenKhoa == khoaDangLoc)
                {
                    indexChon = i + 1;
                }
            }

            cboLocKhoa.SelectedIndex = indexChon;
            dangCapNhatBoLocKhoa = false;
        }

        private string LayTenKhoaDangLoc()
        {
            if (cboLocKhoa.SelectedIndex <= 0)
            {
                return "";
            }

            int idx = cboLocKhoa.SelectedIndex - 1;
            return idx >= 0 && idx < danhSachKhoa.Length ? danhSachKhoa[idx] : "";
        }

        private void CapNhatDataGridView(string? maSVCanChon = null)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string khoaLoc = LayTenKhoaDangLoc();

            IEnumerable<SinhVien> truyVan = danhSachSV;

            if (!string.IsNullOrEmpty(khoaLoc))
            {
                truyVan = truyVan.Where(sv =>
                    sv.Khoa.Equals(khoaLoc, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                truyVan = truyVan.Where(sv =>
                    sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.Khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
            }

            List<SinhVien> danhSachHienThi = truyVan.ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = new BindingList<SinhVien>(danhSachHienThi);

         
            if (string.IsNullOrEmpty(tuKhoa) && string.IsNullOrEmpty(khoaLoc))
            {
                lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";
            }
            else
            {
                lblTongSo.Text = $"Tổng số sinh viên: {danhSachHienThi.Count} / {danhSachSV.Count}";
            }

            if (!string.IsNullOrEmpty(maSVCanChon))
            {
                dgvSinhVien.ClearSelection();
                foreach (DataGridViewRow row in dgvSinhVien.Rows)
                {
                    if (row.DataBoundItem is SinhVien sv &&
                        sv.MaSV.Equals(maSVCanChon, StringComparison.OrdinalIgnoreCase))
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }
            else if (svDangChon == null)
            {
                dgvSinhVien.ClearSelection();
            }
        }

        private bool TryLayDiemTB(out double? diemTB)
        {
            diemTB = null;
            string chuoiDiem = txtDiemTB.Text.Trim();

          
            if (string.IsNullOrEmpty(chuoiDiem))
            {
                return true;
            }

            string chuanHoa = chuoiDiem.Replace(',', '.');
            if (!double.TryParse(chuanHoa, NumberStyles.Float, CultureInfo.InvariantCulture, out double giaTri) ||
                giaTri < 0 || giaTri > 10)
            {
                MessageBox.Show(
                    "Điểm trung bình phải là số hợp lệ trong khoảng từ 0 đến 10!",
                    "Lỗi nhập liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtDiemTB.Focus();
                return false;
            }

            diemTB = Math.Round(giaTri, 2);
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

      
            if (string.IsNullOrWhiteSpace(maSV))
            {
                MessageBox.Show(
                    "Mã SV không được để trống!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show(
                    "Họ và tên không được để trống!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            
            if (cboKhoa.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cboKhoa.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn Khoa!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return;
            }

         
            if (danhSachSV.Any(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(
                    $"Mã sinh viên \"{maSV}\" đã tồn tại! Vui lòng nhập Mã SV khác (hoặc bấm Làm mới để nhập mới).",
                    "Trùng Mã SV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                if (txtMaSV.ReadOnly)
                    btnLamMoi.Focus();
                else
                    txtMaSV.Focus();

                return;
            }

        
            if (!TryLayDiemTB(out double? diemTB))
            {
                return;
            }

        
            SinhVien svMoi = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                Khoa = cboKhoa.SelectedItem?.ToString() ?? cboKhoa.Text,
                DiemTB = diemTB
            };

            danhSachSV.Add(svMoi);
            CapNhatThongKeKhoa();
            CapNhatDataGridView(svMoi.MaSV);

            MessageBox.Show(
                "Thêm sinh viên mới thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LamMoiOnhap();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSinhVien.Rows.Count)
            {
                return;
            }

            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv)
            {
                return;
            }

            svDangChon = sv;

            
            txtMaSV.Text = sv.MaSV;
            txtMaSV.ReadOnly = true;   
            txtMaSV.BackColor = SystemColors.Control;

            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh != "Nam";

            int idxKhoa = cboKhoa.Items.IndexOf(sv.Khoa);
            if (idxKhoa >= 0)
            {
                cboKhoa.SelectedIndex = idxKhoa;
            }

            txtDiemTB.Text = sv.DiemTB.HasValue
                ? sv.DiemTB.Value.ToString(CultureInfo.InvariantCulture)
                : "";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (svDangChon == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sinh viên cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string hoTen = txtHoTen.Text.Trim();
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show(
                    "Họ và tên không được để trống!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            if (cboKhoa.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cboKhoa.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn Khoa!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return;
            }

            if (!TryLayDiemTB(out double? diemTB))
            {
                return;
            }

        
            svDangChon.HoTen = hoTen;
            svDangChon.NgaySinh = dtpNgaySinh.Value.Date;
            svDangChon.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            svDangChon.Khoa = cboKhoa.SelectedItem?.ToString() ?? cboKhoa.Text;
            svDangChon.DiemTB = diemTB;

            string maSVVuaSua = svDangChon.MaSV;
            CapNhatThongKeKhoa();
            CapNhatDataGridView(maSVVuaSua);

            MessageBox.Show(
                "Cập nhật thông tin sinh viên thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LamMoiOnhap();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (svDangChon == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sinh viên cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var ketQuaXacNhan = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{svDangChon.HoTen}\" (Mã SV: {svDangChon.MaSV}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQuaXacNhan == DialogResult.Yes)
            {
                danhSachSV.Remove(svDangChon);
                svDangChon = null;
                CapNhatThongKeKhoa();
                LamMoiOnhap();
                CapNhatDataGridView();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            if (cboLocKhoa.Items.Count > 0)
            {
                cboLocKhoa.SelectedIndex = 0;
            }
            LamMoiOnhap();
            CapNhatDataGridView();
        }

        private void LamMoiOnhap()
        {
            svDangChon = null;

            txtMaSV.ReadOnly = false;
            txtMaSV.BackColor = SystemColors.Window;
            txtMaSV.Clear();

            txtHoTen.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0)
            {
                cboKhoa.SelectedIndex = 0;
            }
            txtDiemTB.Clear();

            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            svDangChon = null;
            txtMaSV.ReadOnly = false;
            txtMaSV.BackColor = SystemColors.Window;
            CapNhatDataGridView();
        }

        private void cboLocKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangCapNhatBoLocKhoa)
            {
                return;
            }

            svDangChon = null;
            txtMaSV.ReadOnly = false;
            txtMaSV.BackColor = SystemColors.Window;
            CapNhatDataGridView();
        }
    }
}
