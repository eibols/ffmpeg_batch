using FFBatch.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FFBatch
{
    public partial class Form19 : Form
    {
        public Form19()
        {
            InitializeComponent();
        }

        public Boolean canceled = false;
        public Boolean subfs = false;
        public Bitmap _original;
        private Boolean _isGrayscale = false;

        private void button2_Click(object sender, EventArgs e)
        {
            canceled = true;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            canceled = false;
            if (textBox1.Text.Length == 0)
            {
                MessageBox.Show(FFBatch.Properties.Strings.path_empty);
                return;
            }
            if (textBox1.Text.Length < 2)
            {
                MessageBox.Show(FFBatch.Properties.Strings.invalid_path);
                return;
            }
            this.Close();
        }

        public static long GetFolderSizeSafe(string folderPath)
        {
            long size = 0;
            var dirInfo = new DirectoryInfo(folderPath);

            foreach (var file in dirInfo.EnumerateFiles("*", SearchOption.AllDirectories))
            {
                try { size += file.Length; }
                catch (UnauthorizedAccessException) { /* skip protected files */ }
                catch (FileNotFoundException) { /* skip files deleted mid-enumeration */ }
            }

            return size;
        }
        public static Bitmap ToGrayscaleDisabled(Bitmap original)
        {
            Bitmap result = new Bitmap(original.Width, original.Height);

            using (Graphics g = Graphics.FromImage(result))
            {
                float scale = 0.3f;  // reduce contrast
                float offset = 0.55f; // push toward light grey

                var colorMatrix = new ColorMatrix(new float[][]
                {
            new float[] { 0.299f * scale, 0.299f * scale, 0.299f * scale, 0,      0 },
            new float[] { 0.587f * scale, 0.587f * scale, 0.587f * scale, 0,      0 },
            new float[] { 0.114f * scale, 0.114f * scale, 0.114f * scale, 0,      0 },
            new float[] { 0,              0,              0,              1,      0 },
            new float[] { offset,         offset,         offset,         0,      1 }
                });

                var attrs = new ImageAttributes();
                attrs.SetColorMatrix(colorMatrix);

                g.DrawImage(original,
                    new Rectangle(0, 0, original.Width, original.Height),
                    0, 0, original.Width, original.Height,
                    GraphicsUnit.Pixel, attrs);
            }

            return result;
        }
        private void Form19_Load(object sender, EventArgs e)
        {
            refresh_lang();
            this.Icon = Resources.FFbatch_logo_oct_2019;
            this.Text = FFBatch.Properties.Strings.man_path;
            chk_blu.Text = Properties.Strings.blu_p1;
            textBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            textBox1.AutoCompleteSource = AutoCompleteSource.FileSystem;
            canceled = true;
            if (Directory.Exists(Clipboard.GetText()))
            {
                textBox1.Text = Clipboard.GetText();
                textBox1.Select(0, 0);
            }
            else textBox1.Focus();

            this.Text = FFBatch.Properties.Strings.man_path;

            if (subfs == true) label4.Text = FFBatch.Properties.Strings.subs_en;
            else label4.Text = FFBatch.Properties.Strings.subs_dis;
            if (Properties.Settings.Default.dark_mode == true)
            {
                foreach (Control c in this.Controls) UpdateColorDark(c);
                this.BackColor = Color.FromArgb(255, 64, 64, 64);
            }
            foreach (Control ct in this.Controls) ct.AccessibleDescription = ct.Text;

            pic_bl.Image = ToGrayscaleDisabled(_original);
            _isGrayscale = true;

            pic_bl.Left = chk_blu.Left + chk_blu.Width + 2;
            pic_bl.Top = chk_blu.Top + 1;
        }

        public void UpdateColorDark(Control myControl)
        {
            myControl.BackColor = Color.FromArgb(255, 64, 64, 64);
            myControl.ForeColor = Color.White;
            foreach (Control subC in myControl.Controls)
            {
                UpdateColorDark(subC);
            }
        }

        private void refresh_lang()
        {
            //Thread.CurrentThread.CurrentCulture = new CultureInfo(FFBatch.Properties.Settings.Default.app_lang, true);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(FFBatch.Properties.Settings.Default.app_lang, true);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form19));
            RefreshResources(this, resources);
        }

        private void RefreshResources(Control ctrl, ComponentResourceManager res)
        {
            ctrl.SuspendLayout();
            res.ApplyResources(ctrl, ctrl.Name, Thread.CurrentThread.CurrentUICulture);
            foreach (Control control in ctrl.Controls)
                RefreshResources(control, res); // recursion
            ctrl.ResumeLayout(false);
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) button1.PerformClick();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fd = new FolderBrowserDialog();
            fd.ShowNewFolderButton = false;
            if (chk_blu.Checked == true)
            {
                fd.Description = fd.Description + " (Bluray)";
            }
            if (fd.ShowDialog() == DialogResult.OK)
                textBox1.Text = fd.SelectedPath;
        }

        private void chk_blu_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_blu.Checked) pic_bl.Image = _original;
            else pic_bl.Image = ToGrayscaleDisabled(_original);
        }
    }
}