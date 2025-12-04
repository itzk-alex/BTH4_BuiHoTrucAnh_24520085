using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BTH4_BuiHoTrucAnh_24520085
{
    public partial class Bai05_child : Form
    {
        private List<SinhVien> danhSachSV;

        Label lblMssv, lblTsv, lblKhoa, lblDiemTB;
        TextBox txtMssv, txtTsv, txtDiemTB;
        ComboBox cbKhoa;
        Button btnThemMoi, btnThoat;

        public Bai05_child(List<SinhVien> ds)
        {
            danhSachSV = ds;

            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Thêm sinh viên";
            this.Size = new Size(500, 350);

            lblMssv = new Label { 
                Text = "Mã số sinh viên:", 
                Font = new Font("Arial", 12), 
                Location = new Point(50, 50),
                Width = 150 
            };
            lblTsv = new Label { 
                Text = "Tên sinh viên:", 
                Font = new Font("Arial", 12), 
                Location = new Point(50, 100), 
                Width = 150 
            };
            lblKhoa = new Label { 
                Text = "Khoa:", 
                Font = new Font("Arial", 12), 
                Location = new Point(50, 150) 
            };
            lblDiemTB = new Label { 
                Text = "Điểm TB:", 
                Font = new Font("Arial", 12), 
                Location = new Point(50, 200) 
            };

            txtMssv = new TextBox { 
                Font = new Font("Arial", 12), 
                Location = new Point(200, 50),
                Width = 150 
            };
            txtTsv = new TextBox { 
                Font = new Font("Arial", 12), 
                Location = new Point(200, 100), 
                Width = 250 
            };
            txtDiemTB = new TextBox { 
                Font = new Font("Arial", 12), 
                Location = new Point(200, 200), 
                Width = 100 
            };

            cbKhoa = new ComboBox { 
                Font = new Font("Segoe UI", 12),
                Location = new Point(200, 150), 
                Width = 250, 
                DropDownStyle = ComboBoxStyle.DropDownList 
            };
            cbKhoa.Items.AddRange(new string[] {
                "Truyền thông Đa phương tiện",
                "Thương mại điện tử",
                "Khoa học dữ liệu",
                "Khoa học máy tính",
                "Mạng máy tính và truyền thông dữ liệu",
                "Kỹ thuật phần mềm",
                "Hệ thống thông tin",
                "Hệ thống thông tin (tiên tiến)",
                "Kỹ thuật máy tính",
                "Trí tuệ nhân tạo",
                "Công nghệ thông tin",
                "Công nghệ thông tin Việt Nhật",
                "An toàn thông tin",
                "Thiết kế Vi mạch"
            });


            btnThemMoi = new Button { 
                Text = "Thêm mới", BackColor = Color.LightGreen, 
                Font = new Font("Arial", 12), 
                Location = new Point(250, 250), 
                Size = new Size(100, 30) 
            };
            btnThoat = new Button { 
                Text = "Thoát", 
                BackColor = Color.Orange, 
                Font = new Font("Arial", 12), 
                Location = new Point(350, 250), 
                Size = new Size(100, 30) 
            };

            btnThemMoi.Click += BtnThemMoi_Click;
            btnThoat.Click += (s, e) => this.Close();

            Controls.AddRange(new Control[] { lblMssv, lblTsv, lblKhoa, lblDiemTB, txtMssv, txtTsv, txtDiemTB, cbKhoa, btnThemMoi, btnThoat });
        }

        private void BtnThemMoi_Click(object sender, EventArgs e)
        {
            string mssv = txtMssv.Text.Trim();
            string tsv = txtTsv.Text.Trim();
            string khoa = cbKhoa.SelectedItem?.ToString();
            string diemStr = txtDiemTB.Text.Trim();

            if (string.IsNullOrEmpty(mssv) || string.IsNullOrEmpty(tsv) ||
                string.IsNullOrEmpty(khoa) || string.IsNullOrEmpty(diemStr))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!double.TryParse(diemStr, out double diemTB))
            {
                MessageBox.Show("Điểm TB phải là số!");
                return;
            }

            SinhVien sv = new SinhVien
            {
                MSSV = mssv,
                TenSV = tsv,
                Khoa = khoa,
                DiemTB = diemTB
            };

            danhSachSV.Add(sv);

            MessageBox.Show("Thêm sinh viên thành công!");
            this.Close();
        }
    }
}