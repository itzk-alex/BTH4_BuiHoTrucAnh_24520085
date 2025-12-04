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
    public partial class Bai04 : Form
    {
        string currentFilePath = "";
        bool isNewFile = true;
        bool isTextChanged = false;

        public Bai04()
        {
            InitializeComponent();
            this.Text = "Soạn thảo văn bản";
            this.Size = new Size(720, 480); 
            
            foreach (FontFamily font in FontFamily.Families)
            {                 
                FontToolStripComboBox.Items.Add(font.Name);
            }

            int[] sizes = {8 ,9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72};
            foreach (int size in sizes)
            {
                SizeToolStripComboBox.Items.Add(size.ToString());
            }

            FontToolStripComboBox.Text = "Tahoma";
            SizeToolStripComboBox.Text = "14";

            SoanThao.Font = new Font("Tahoma", 14);
        }
        private void SoanThao_TextChanged(object sender, EventArgs e)
        {
            isTextChanged = true;
        }


        private void NewFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show(
                    "Lưu văn bản trước khi tạo mới?",
                    "Xác nhận",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    SaveToolStripButton_Click(sender, e);
                }
                else if (result == DialogResult.Cancel)
                {
                    return; 
                }
            }
            SoanThao.Clear();

            FontToolStripComboBox.Text = "Tahoma";
            SizeToolStripComboBox.Text = "14";
            SoanThao.Font = new Font("Tahoma", 14);

            currentFilePath = "";
            isNewFile = true;
        }
        private void OpenFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|Plain Text (*.txt)|*.txt|All files (*.*)|*.*";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = dlg.FileName;
                isNewFile = false;

                if (currentFilePath.EndsWith(".rtf"))
                {
                    SoanThao.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    SoanThao.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);
                }
            }
        }

        private void SaveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isNewFile)
            {
                SaveFileDialog saveDlg = new SaveFileDialog();
                saveDlg.Filter = "Rich Text Format (*.rtf)|*.rtf";

                if (saveDlg.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveDlg.FileName;
                    isNewFile = false;
                    SoanThao.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);

                    MessageBox.Show("Lưu file thành công!");
                }

                return;
            }
            else
            {
                SoanThao.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu file thành công!");
            }
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void NewToolStripButton_Click(object sender, EventArgs e)
        {
            NewFileToolStripMenuItem_Click(sender, e);
        }

        private void SaveToolStripButton_Click(object sender, EventArgs e)
        {
            SaveFileToolStripMenuItem_Click(sender, e); 
        }

        private void FontToolStripComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FontToolStripComboBox.SelectedItem != null)
            {
                SoanThao.SelectionFont = new Font(FontToolStripComboBox.SelectedItem.ToString(), SoanThao.SelectionFont.Size, SoanThao.SelectionFont.Style);
            }
        }

        private void SizeToolStripComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SizeToolStripComboBox.SelectedItem != null)
            {
                if (SizeToolStripComboBox.SelectedItem != null)
                {
                    float size = float.Parse(SizeToolStripComboBox.SelectedItem.ToString());

                    SoanThao.SelectionFont = new Font(SoanThao.SelectionFont.FontFamily, size, SoanThao.SelectionFont.Style);
                }
            }
        }

        private void BoldToolStripButton_Click(object sender, EventArgs e)
        {
            Font current = SoanThao.SelectionFont;
            FontStyle newStyle = current.Style ^ FontStyle.Bold;
            SoanThao.SelectionFont = new Font(current, newStyle);
        }

        private void ItalicToolStripButton_Click(object sender, EventArgs e)
        {
            Font current = SoanThao.SelectionFont;
            FontStyle newStyle = current.Style ^ FontStyle.Italic;
            SoanThao.SelectionFont = new Font(current, newStyle);
        }

        private void UnderlineToolStripButton_Click(object sender, EventArgs e)
        {
            Font current = SoanThao.SelectionFont;
            FontStyle newStyle = current.Style ^ FontStyle.Underline;
            SoanThao.SelectionFont = new Font(current, newStyle);
        }

        private void DinhDangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = SoanThao.SelectionFont ?? SoanThao.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                SoanThao.SelectionFont = fontDialog1.Font;

                FontToolStripComboBox.Text = fontDialog1.Font.Name;
                SizeToolStripComboBox.Text = fontDialog1.Font.Size.ToString();
            }
        } 
    }
}
