using FFBatch.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
//using System.Runtime.Remoting.Messaging;
//using System.Security.Cryptography;
//using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FFBatch
{
    public partial class Form8 : Form
    {
        private ImageList img_full = new ImageList();
        private ImageList image_streams = new ImageList();
        public String format_ext = String.Empty;
        public String cookies = String.Empty;
        public String url_dg_item = String.Empty;
        public String thumb_url_streams = String.Empty;
        public String format_ID = "";
        private Boolean working = true;
        private Boolean abort = false;
        private Process yt = new Process();

        public Form8()
        {
            InitializeComponent();
            pic_wait_1.Image = Resources.pic_wait_1;
        }

        private void init_dg()
        {
            dg_streams.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dg_streams.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dg_streams.RowHeadersVisible = false;
            dg_streams.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dg_streams.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dg_streams.Columns[2].ReadOnly = true;
            dg_streams.Columns[3].ReadOnly = true;
            dg_streams.Columns[4].ReadOnly = true;
            dg_streams.Rows.Clear();
        }

        private void RefreshResources(Control ctrl, ComponentResourceManager res)
        {
            ctrl.SuspendLayout();
        res.ApplyResources(ctrl, ctrl.Name, Thread.CurrentThread.CurrentUICulture);
            foreach (Control control in ctrl.Controls)
                RefreshResources(control, res); // recursion
            ctrl.ResumeLayout(false);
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

        public void UpdateColorDefault(Control myControl)
        {
            myControl.BackColor = SystemColors.InactiveBorder;
            myControl.ForeColor = Control.DefaultForeColor;
            foreach (Control subC in myControl.Controls)
            {
                UpdateColorDefault(subC);
            }
        }

        private static void KillProcessTree(int pid)
        {
            try
            {
                var psi = new ProcessStartInfo("taskkill", $"/PID {pid} /T /F")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                using (var killer = Process.Start(psi))
                    killer.WaitForExit();
            }
            catch { /* process already gone */ }
        }

        private void Form8_Load(object sender, EventArgs e)
        {   
            this.Icon = Resources.FFbatch_logo_oct_2019;
            img_full.ImageSize = new Size(20, 20);
            img_full.ColorDepth = ColorDepth.Depth32Bit;
            image_streams.ImageSize = new Size(20, 20);
            image_streams.ColorDepth = ColorDepth.Depth32Bit;
            img_full.Images.Add(Properties.Resources.image_streams_full_0);
            image_streams.Images.Add(Properties.Resources.image_streams_yt_0);
            image_streams.Images.Add(Properties.Resources.image_streams_yt_1);

            init_dg();
            if (Properties.Settings.Default.dark_mode == true)
            {
                foreach (Control c in this.Controls) UpdateColorDark(c);
                this.BackColor = Color.FromArgb(255, 64, 64, 64);
                dg_streams.BackgroundColor = Color.Gray;
                dg_streams.RowsDefaultCellStyle.BackColor = Color.Gray;
            }
            else
            {
                foreach (Control c in this.Controls) UpdateColorDefault(c);
                this.BackColor = SystemColors.InactiveBorder;
                dg_streams.BackgroundColor = SystemColors.InactiveBorder;
                dg_streams.RowsDefaultCellStyle.BackColor = Color.White;
            }
            btn_close.Focus();
            this.Text = FFBatch.Properties.Strings.yt_str_av2;
            dg_streams.Columns[1].HeaderText = FFBatch.Properties.Strings.Use;
            dg_streams.Columns[2].HeaderText = FFBatch.Properties.Strings.format_id;
            dg_streams.Columns[3].HeaderText = FFBatch.Properties.Strings.extension;
            dg_streams.Columns[4].HeaderText = FFBatch.Properties.Strings.size;
            dg_streams.Columns[5].HeaderText = FFBatch.Properties.Strings.codec;
            dg_streams.Columns[6].HeaderText = FFBatch.Properties.Strings.resolution;
            dg_streams.Columns[7].HeaderText = FFBatch.Properties.Strings.bitrate;
            foreach (Control ct in this.Controls) ct.AccessibleDescription = ct.Text;
            DataGridViewColumn c0 = dg_streams.Columns[0];
            c0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            c0.MinimumWidth = 28;
            c0.Width = 28;
            c0.Resizable = DataGridViewTriState.False;
            ((DataGridViewImageColumn)c0).ImageLayout = DataGridViewImageCellLayout.Zoom;
            get_streams();
        }
        static string NiceCodec(string c)
        {
            if (string.IsNullOrEmpty(c) || c == "none" || c == "unknown") return "-";
            if (c.StartsWith("avc1")) return "H264";
            if (c.StartsWith("av01")) return "AV1";
            if (c.StartsWith("vp09") || c.StartsWith("vp9")) return "VP9";
            if (c.StartsWith("hvc1") || c.StartsWith("hev1")) return "H265";
            return c;
        }
        private void get_streams()
        {
            Task t2 = Task.Run(() =>
            {
                String json = String.Empty;
                string errs = string.Empty;
                try
                {
                    yt.StartInfo.FileName = System.IO.Path.Combine(Application.StartupPath, "yt-dlp.exe");
                    yt.StartInfo.Arguments = cookies + " -J --no-playlist --no-warnings " + url_dg_item;
                    yt.StartInfo.RedirectStandardOutput = true;
                    yt.StartInfo.StandardOutputEncoding = Encoding.UTF8;
                    yt.StartInfo.RedirectStandardError = true;
                    yt.StartInfo.StandardErrorEncoding = Encoding.UTF8;
                    yt.StartInfo.UseShellExecute = false;
                    yt.StartInfo.CreateNoWindow = true;
                    yt.Start();
                    json = yt.StandardOutput.ReadToEnd();   // retorna cuando muere el proceso (cancelación)
                    errs = yt.StandardError.ReadToEnd();
                    yt.WaitForExit();
                }
                catch { json = String.Empty; }

                working = false;
                try
                {
                    this.Invoke(new MethodInvoker(delegate
                    {
                        int count = 0;
                        if (!abort && json.Length > 0)
                        {
                            try
                            {
                                using (JsonDocument doc = JsonDocument.Parse(json))
                                {
                                    if (doc.RootElement.TryGetProperty("formats", out JsonElement formats)
                                        && formats.ValueKind == JsonValueKind.Array)
                                    {
                                        foreach (JsonElement f in formats.EnumerateArray())
                                        {
                                            dg_streams.Rows.Add(BuildRow(f));
                                            count++;
                                        }
                                    }
                                }
                            }
                            catch (JsonException) { /* salida no válida */ }
                        }

                        yt.StartInfo.Arguments = String.Empty;
                        pic_wait_1.Visible = false;
                        pic_yout.Visible = true;
                        dg_streams.Visible = true;
                        txt_file.Text = url_dg_item;
                        txt_name.Enabled = true;
                        txt_name.Text = FFBatch.Properties.Strings.yt_str_av;

                        if (count == 0)
                        {
                            btn_select.Enabled = false;
                            label1.Visible = true;
                            if (abort) label1.Text = Properties.Strings.task_abort;
                            label1.Left = dg_streams.Width / 2 - label1.Width / 2;
                            btn_close.Text = Properties.Strings.close_win;
                        }
                        else btn_close.Enabled = true;

                        dg_streams.Sort(dg_streams.Columns[4], ListSortDirection.Descending);
                        dg_streams.Refresh();
                        if (errs.Length > 0) MessageBox.Show(errs);
                    }));
                }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            });
            btn_close.Text = Properties.Strings.close_win;
        }

        static string Str(JsonElement e, string name)
        {
            return e.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.String
                ? v.GetString() : null;
        }

        static double? Num(JsonElement e, string name)
        {
            return e.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.Number
                ? v.GetDouble() : (double?)null;
        }

        object[] BuildRow(JsonElement f)
        {
            string id = Str(f, "format_id") ?? "-";
            string ext = Str(f, "ext") ?? "-";
            string vc = Str(f, "vcodec") ?? "none";
            string ac = Str(f, "acodec") ?? "none";
            int? w = (int?)Num(f, "width");
            int? h = (int?)Num(f, "height");
            double? br = Num(f, "tbr") ?? Num(f, "vbr") ?? Num(f, "abr");

            string bitrate = br.HasValue ? Math.Round(br.Value).ToString(CultureInfo.InvariantCulture) + "k" : "-";

            double? size = Num(f, "filesize");
            bool approx = false;
            if (!size.HasValue) { size = Num(f, "filesize_approx"); approx = size.HasValue; }
            string sizeStr = size.HasValue
                ? (approx ? "~" : "") + (size.Value / 1048576.0).ToString("0.00", CultureInfo.InvariantCulture) + "MiB"
                : "-";

            string resol = (w.HasValue && h.HasValue) ? w + "x" + h : "-";
            string p = h.HasValue ? h + "p" : "-";

            bool images = ext == "mhtml" || Str(f, "format_note") == "storyboard";
            bool audioOnly = !images && vc == "none";
            bool videoOnly = !images && !audioOnly && (ac == "none");

            // Tamaño añadido AL FINAL: necesitas una columna nueva en dg_streams en esa posición
            if (audioOnly) return new object[] { image_streams.Images[1], false, id, ext, "Audio", NiceCodec(ac), "-", bitrate, "-", sizeStr };
            if (images) return new object[] { img_full.Images[0], false, id, ext, resol, "-", p, "-", "-", sizeStr };
            if (videoOnly) return new object[] { img_full.Images[0], false, id, ext, resol, NiceCodec(vc), p, bitrate, "-", sizeStr };
            return new object[] { image_streams.Images[0], false, id, ext, resol, NiceCodec(vc), p, bitrate,
                          (ac == "unknown") ? "-" : ac, sizeStr };
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            abort = true;
            try { if (!yt.HasExited) KillProcessTree(yt.Id); } catch { }
        }

        private void btn_select_Click(object sender, EventArgs e)
        {
            String f_vid = String.Empty;
            String f_aud = String.Empty;
            int i = 0;
            Boolean mark = false;

            foreach (DataGridViewRow row1 in dg_streams.Rows)
            {
                if (row1.Cells[1].Value.ToString().ToLower() == "true")
                {
                    mark = true;
                    break;
                }
            }
            if (mark == false)
            {
                MessageBox.Show(FFBatch.Properties.Strings.no_chk_str);
                return;
            }
            Boolean full_v = false;

            foreach (DataGridViewRow row in dg_streams.Rows)
            {
                if (Convert.ToBoolean(row.Cells[1].Value) == true && row.Cells[8].Value.ToString() != "-")
                {
                    format_ID = row.Cells[2].Value.ToString();
                    full_v= true;
                    break;             
                }
            }

            if (full_v == true) this.Close();

            foreach (DataGridViewRow row in dg_streams.Rows)
            {
                if (Convert.ToBoolean(row.Cells[1].Value) == true)
                {
                    i++;
                    if (row.Cells[4].Value.ToString().ToLower().Contains("audio"))
                    {
                        f_aud = row.Cells[2].Value.ToString();
                    }
                    else
                    {
                        f_vid = row.Cells[2].Value.ToString();
                        format_ext = row.Cells[3].Value.ToString();
                    }
                    if (i > 2)
                    {
                        MessageBox.Show(FFBatch.Properties.Strings.two_comp_f);
                        return;
                    }
                }
            }

            if (f_vid == String.Empty) format_ID = f_aud;
            if (f_aud == String.Empty) format_ID = f_vid;
            if (f_vid != String.Empty && f_aud != String.Empty) format_ID = f_vid + "+" + f_aud;
            this.Close();
        }

        public string UppercaseFirst(string text)
        {
            // Check for empty string.
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            // Return char and concat substring.
            return char.ToUpper(text[0]) + text.Substring(1);
        }

        private void Form8_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (working == true)
            {
                abort = true;
                try { if (!yt.HasExited) KillProcessTree(yt.Id); } catch { }                
            }
        }

        private void dg_streams_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;
            if (dg_streams.Rows[e.RowIndex].Cells[8].Value.ToString() != "-")
            {
                foreach (DataGridViewRow row in dg_streams.Rows) row.Cells[1].Value = false;
            }
            else
            {
                foreach (DataGridViewRow row in dg_streams.Rows)
                {                    
                    if (row.Cells[1].Value.ToString() == "True" && row.Cells[8].Value.ToString() != "-")
                    {
                        row.Cells[1].Value = false;
                    }
                }
            }
        }
    }
}