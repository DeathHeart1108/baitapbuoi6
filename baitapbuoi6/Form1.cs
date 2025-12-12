using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using baitapbuoi6.Models; // Đảm bảo namespace này đúng với project của bạn

namespace baitapbuoi6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupDataGridView(); // Tạo cột cho bảng để tránh lỗi "Columns must be added first"
            WireEvents();
        }

        // Tạo các cột cho DataGridView nếu bạn chưa tạo trong Designer
        private void SetupDataGridView()
        {
            dgvStudents.Columns.Clear();
            dgvStudents.Columns.Add("MSSV", "Mã Số SV");
            dgvStudents.Columns.Add("HoTen", "Họ Tên");
            dgvStudents.Columns.Add("Khoa", "Khoa");
            dgvStudents.Columns.Add("DiemTB", "Điểm TB");
        }

        private void WireEvents()
        {
            this.Load += Form1_Load;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click; // Sửa lỗi CS0103 cho BtnXoa
            btnThoat.Click += BtnThoat_Click;
            dgvStudents.SelectionChanged += DgvStudents_SelectionChanged; // Sửa lỗi CS0103 cho DgvStudents
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                FillFacultyCombobox();
                LoadDataFromDatabase();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void FillFacultyCombobox()
        {
            cmbKhoa.Items.Clear();
            cmbKhoa.Items.AddRange(new string[] { "Công nghệ thông tin", "Ngôn ngữ Anh", "Quản trị kinh doanh" });
            cmbKhoa.SelectedIndex = 0;
        }

        private void LoadDataFromDatabase()
        {
            using (var db = new Model2())
            {
                var list = db.SinhViens.ToList();
                BindGrid(list);
            }
        }

        private void BindGrid(List<SinhVien> listStudents)
        {
            dgvStudents.Rows.Clear();
            foreach (var item in listStudents)
            {
                // Sử dụng thuộc tính DiemTrungBinh khớp với SQL của bạn
                dgvStudents.Rows.Add(item.MSSV, item.HoTen, item.Khoa, item.DiemTrungBinh);
            }
        }

        // --- CÁC HÀM BẠN ĐANG THIẾU (GÂY LỖI CS0103) ---

        private void DgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null && dgvStudents.CurrentRow.Cells[0].Value != null)
            {
                var cells = dgvStudents.CurrentRow.Cells;
                txtMaSV.Text = cells[0].Value.ToString();
                txtHoTen.Text = cells[1].Value.ToString();
                cmbKhoa.Text = cells[2].Value.ToString();
                txtDiemTB.Text = cells[3].Value?.ToString() ?? "0";
            }
        }

        private bool ValidateInputs(out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                errorMessage = "Mã SV và Họ tên không được để trống!";
                return false;
            }
            if (!decimal.TryParse(txtDiemTB.Text.Trim(), out _))
            {
                errorMessage = "Điểm phải là số hợp lệ!";
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            if (cmbKhoa.Items.Count > 0) cmbKhoa.SelectedIndex = 0;
            txtMaSV.Focus();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(out string err)) { MessageBox.Show(err); return; }
                using (var db = new Model2())
                {
                    if (db.SinhViens.Any(s => s.MSSV == txtMaSV.Text.Trim()))
                    {
                        MessageBox.Show("Mã SV đã tồn tại!"); return;
                    }
                    var sv = new SinhVien
                    {
                        MSSV = txtMaSV.Text.Trim(),
                        HoTen = txtHoTen.Text.Trim(),
                        Khoa = cmbKhoa.Text,
                        DiemTrungBinh = decimal.Parse(txtDiemTB.Text.Trim())
                    };
                    db.SinhViens.Add(sv);
                    db.SaveChanges();
                    LoadDataFromDatabase();
                    MessageBox.Show("Thêm thành công!");
                    ClearInputs();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(out string err)) return;
                using (var db = new Model2())
                {
                    string msv = txtMaSV.Text.Trim();
                    var sv = db.SinhViens.FirstOrDefault(s => s.MSSV == msv);
                    if (sv != null)
                    {
                        sv.HoTen = txtHoTen.Text.Trim();
                        sv.Khoa = cmbKhoa.Text;
                        sv.DiemTrungBinh = decimal.Parse(txtDiemTB.Text.Trim());
                        db.SaveChanges();
                        LoadDataFromDatabase();
                        MessageBox.Show("Cập nhật thành công!");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string msv = txtMaSV.Text.Trim();
                using (var db = new Model2())
                {
                    var sv = db.SinhViens.FirstOrDefault(s => s.MSSV == msv);
                    if (sv != null && MessageBox.Show("Xác nhận xóa?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        db.SinhViens.Remove(sv);
                        db.SaveChanges();
                        LoadDataFromDatabase();
                        ClearInputs();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnThoat_Click(object sender, EventArgs e) => this.Close();
    }
}