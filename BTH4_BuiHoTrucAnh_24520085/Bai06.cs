using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH4_BuiHoTrucAnh_24520085
{
    public partial class Bai06 : Form
    {
        GroupBox gbSaoChep, gbTienTrinh;
        Label lblNguon, lblDich;
        TextBox txtNguon, txtDich;
        Button btnNguon, btnDich, btnSaoChep;
        ProgressBar progressBar;
        Timer timerReset = new Timer();
        ToolTip toolTip = new ToolTip();


        public Bai06()
        {
            InitializeComponent();
            this.Text = "Sao chép tập tin";
            this.Size = new Size(820, 450);

            timerReset.Interval = 2000;
            timerReset.Tick += TimerReset_Tick;

            gbSaoChep = new GroupBox
            {
                Text = "Sao chép tập tin",
                Font = new Font("Arial", 12),
                Size = new Size(700, 200),
                Location = new Point(50, 30),
            };
            this.Controls.Add(gbSaoChep);

            gbTienTrinh = new GroupBox
            {
                Text = "Tiến trình sao chép",
                Font = new Font("Arial", 12),
                Size = new Size(700, 100),
                Location = new Point(50, 250),
            };
            this.Controls.Add(gbTienTrinh);

            lblNguon = new Label
            {
                Text = "Đường Dẫn Thư Mục Nguồn",
                Font = new Font("Arial", 11),
                Location = new Point(30, 40),
                Size = new Size(200,30)
            };
            gbSaoChep.Controls.Add(lblNguon);

            lblDich = new Label
            {
                Text = "Đường Dẫn Thư Mục Đích",
                Font = new Font("Arial", 11),
                Location = new Point(30, 90),
                Size = new Size(200,30)
            };
            gbSaoChep.Controls.Add(lblDich);

            btnNguon = new Button
            {
                Text = "...",
                Font = new Font("Arial", 12),
                Location = new Point(600, 35),
                Size = new Size(40, 30),
            };
            gbSaoChep.Controls.Add(btnNguon);

            btnDich = new Button
            {
                Text = "...",
                Font = new Font("Arial", 12),
                Location = new Point(600, 85),
                Size = new Size(40, 30),
            };
            gbSaoChep.Controls.Add(btnDich);
            btnSaoChep = new Button
            {
                Text = "Sao Chép",
                Font = new Font("Arial", 12),
                Location = new Point(230, 140),
                Size = new Size(150, 30),
                BackColor = Color.LightGray
            };
            gbSaoChep.Controls.Add(btnSaoChep);

            progressBar = new ProgressBar
            {
                Location = new Point(30, 40),
                Size = new Size(640, 30),
            };
            gbTienTrinh.Controls.Add(progressBar);

            txtNguon = new TextBox
            {
                Location = new Point(230,40),
                Size = new Size(350,30)
            };

            gbSaoChep.Controls.Add(txtNguon);

            txtDich = new TextBox
            {
                Location = new Point(230,90),
                Size = new Size(350, 30)
            };

            gbSaoChep.Controls.Add(txtDich);

            toolStripStatusLabel1.Text = " ";


            btnNguon.Click += BtnNguon_Click;
            btnDich.Click += BtnDich_Click;
            btnSaoChep.Click += BtnSaoChep_Click;

            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 500;
            toolTip.ShowAlways = true;


            toolTip.SetToolTip(txtNguon, "Chọn hoặc nhập đường dẫn tập tin nguồn");
            toolTip.SetToolTip(btnNguon, "Mở hộp thoại để chọn tập tin nguồn");

            toolTip.SetToolTip(txtDich, "Chọn hoặc nhập đường dẫn thư mục đích");
            toolTip.SetToolTip(btnDich, "Mở hộp thoại để chọn thư mục đích");

            toolTip.SetToolTip(btnSaoChep, "Bắt đầu sao chép tập tin từ nguồn sang đích");

            
        }

        private void BtnNguon_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Chọn tập tin nguồn";
                if (dlg.ShowDialog() ==DialogResult.OK)
                {
                    txtNguon.Text = dlg.FileName;
                }
            }
        }

        private void BtnDich_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Chọn nơi lưu tập tin đích";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string fileName = Path.GetFileName(txtNguon.Text.Trim());
                }  
                txtDich.Text = Path.Combine(dlg.SelectedPath, Path.GetFileName(txtNguon.Text.Trim()));
            }
        }

        bool KiemTraDuongDanNguon(string path)
        {
            return File.Exists(path);
        }

        bool KiemTraDuongDanDich(string path)
        {
            string folder = Path.GetDirectoryName(path);
            return Directory.Exists(folder);
        }

        private async void BtnSaoChep_Click(object sender, EventArgs e)
        {
            string Nguon = txtNguon.Text.Trim();
            string Dich = txtDich.Text.Trim();

            if (string.IsNullOrWhiteSpace(Nguon) || string.IsNullOrWhiteSpace(Dich))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ đường dẫn nguồn và đích!");
                return;
            }
            if (!KiemTraDuongDanNguon(Nguon))
            {
                MessageBox.Show("Đường dẫn nguồn không tồn tại!");
                return;
            }

            if (Directory.Exists(Dich))
            {
                string fileName = Path.GetFileName(Nguon);
                Dich = Path.Combine(Dich, fileName);
                txtDich.Text = Dich; 
            }

            if (!KiemTraDuongDanDich(Dich))
            {
                MessageBox.Show("Đường dẫn đích không tồn tại!");
                return;
            }

            toolStripStatusLabel1.Text = "Đang sao chép: " + Nguon;
            progressBar.Value = 0;

            await Task.Run(async () =>
            {
                for (int i = 0; i <= 100; i++)
                {
                    await Task.Delay(5);
                    this.Invoke(new Action(() =>
                    {
                        progressBar.Value = i;
                    }));
                }
                File.Copy(Nguon, Dich, true);
            });

            toolStripStatusLabel1.Text = "Sao chép hoàn tất!";
            timerReset.Start();
        }

        private void TimerReset_Tick(object sender, EventArgs e)
        {
            progressBar.Value = 0;
            toolStripStatusLabel1.Text = " ";
            timerReset.Stop();
        }

    }

}
