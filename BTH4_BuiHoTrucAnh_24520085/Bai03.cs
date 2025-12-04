using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH4_BuiHoTrucAnh_24520085
{
    public partial class Bai03 : Form
    {
        public Bai03()
        {
            InitializeComponent();
            this.Text = "Chương trình Windows Media Player";
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Chọn file media";
                openFileDialog.Filter = "Media files|*.avi;*.mpeg;*.mpg;*.wav;*.midi;*.mp3;*.mp4|All files|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        axWindowsMediaPlayer1.URL = openFileDialog.FileName;
                        axWindowsMediaPlayer1.Ctlcontrols.play();


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi mở file: \n" + ex.Message);
                    }
                }
            }

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            string today = DateTime.Now.ToString("dd/MM/yyyy");
            string time = DateTime.Now.ToString("hh:mm:ss tt");

            toolStripStatusLabel1.Text = $"Hôm nay là ngày {today} - Bây giờ là {time}";
        }

    }
}
