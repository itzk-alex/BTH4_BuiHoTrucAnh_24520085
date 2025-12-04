using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BTH4_BuiHoTrucAnh_24520085
{
    public partial class Bai05 : Form
    {
        private MenuStrip menuStrip1;
        private ToolStripMenuItem ChucNangToolStripMenuItem;
        private ToolStripMenuItem ThemMoiToolStripMenuItem;
        private ToolStripMenuItem ThoatToolStripMenuItem;

        private ToolStrip toolStrip1;
        private ToolStripButton ThemMoitoolStripButton;
        private ToolStripLabel toolStripLabel;
        private ToolStripTextBox toolStripTextBox;

        private DataGridView dgvSV;

        private List<SinhVien> danhSachSV = new List<SinhVien>();

        public Bai05()
        {
            this.Text = "Quản lý sinh viên";
            this.Size = new Size(800, 500);

            menuStrip1 = new MenuStrip { Font = new Font("Segoe UI", 12F) };
            ChucNangToolStripMenuItem = new ToolStripMenuItem("Chức năng");

            ThemMoiToolStripMenuItem = new ToolStripMenuItem("Thêm mới");
            ThemMoiToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            ThemMoiToolStripMenuItem.Click += ThemMoiToolStripMenuItem_Click;

            ThoatToolStripMenuItem = new ToolStripMenuItem("Thoát");
            ThoatToolStripMenuItem.Click += ThoatToolStripMenuItem_Click;

            ChucNangToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                ThemMoiToolStripMenuItem,
                ThoatToolStripMenuItem
            });

            menuStrip1.Items.Add(ChucNangToolStripMenuItem);
            this.MainMenuStrip = menuStrip1;
            menuStrip1.Dock = DockStyle.Top;

            toolStrip1 = new ToolStrip { Font = new Font("Segoe UI", 12F), Dock = DockStyle.Top };

            ThemMoitoolStripButton = new ToolStripButton("Thêm mới")
            {
                Font = new Font("Segoe UI", 16.2F),
            };
            ThemMoitoolStripButton.Click += ThemMoitoolStripButton_Click;

            toolStripLabel = new ToolStripLabel("Tìm kiếm theo tên")
            {
                Font = new Font("Segoe UI", 10.8F)
            };

            toolStripTextBox = new ToolStripTextBox
            {
                ToolTipText = "Tìm kiếm theo tên",
                Size = new Size(450, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            toolStripTextBox.TextChanged += ToolStripTextBox_TextChanged;

            toolStrip1.Items.AddRange(new ToolStripItem[]
            {
                ThemMoitoolStripButton,
                toolStripLabel,
                toolStripTextBox
            });

            this.Controls.Add(toolStrip1);
            this.Controls.Add(menuStrip1);

            this.Load += Bai05_Load;
        }

        private void Bai05_Load(object sender, EventArgs e)
        {
            dgvSV = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvSV.Columns.Add("STT", "Số TT");
            dgvSV.Columns.Add("Mssv", "Mã Số SV");
            dgvSV.Columns.Add("TenSV", "Tên Sinh Viên");
            dgvSV.Columns.Add("Khoa", "Khoa");
            dgvSV.Columns.Add("DiemTB", "Điểm TB");

            this.Controls.Add(dgvSV);
            dgvSV.BringToFront();

            LoadData();
        }

        private void LoadData()
        {
            dgvSV.Rows.Clear();
            int stt = 1;
            foreach (var sv in danhSachSV)
            {
                dgvSV.Rows.Add(stt++, sv.MSSV, sv.TenSV, sv.Khoa, sv.DiemTB);
            }
        }

        private void ThemMoitoolStripButton_Click(object sender, EventArgs e)
        {
            Bai05_child childForm = new Bai05_child(danhSachSV);
            childForm.ShowDialog();
            LoadData();
        }

        private void ThemMoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ThemMoitoolStripButton_Click(sender, e);
        }

        private void ThoatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ToolStripTextBox_TextChanged(object sender, EventArgs e)
        {
            string filterText = toolStripTextBox.Text.Trim().ToLower();
            foreach (DataGridViewRow row in dgvSV.Rows)
            {
                if (row.IsNewRow) continue;
                string tenSV = row.Cells["TenSV"].Value?.ToString().ToLower() ?? "";
                row.Visible = tenSV.Contains(filterText);
            }
        }
    }
    public struct SinhVien
    {
        public string MSSV { get; set; }
        public string TenSV { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }
    }
}