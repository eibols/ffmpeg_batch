namespace FFBatch
{
    partial class Form9
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form9));
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_abort_pls = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lab_count = new System.Windows.Forms.Label();
            this.lab_err = new System.Windows.Forms.Label();
            this.pic_w = new System.Windows.Forms.PictureBox();
            this.pic_wait = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pic_w)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_wait)).BeginInit();
            this.SuspendLayout();
            // 
            // progressBar1
            // 
            resources.ApplyResources(this.progressBar1, "progressBar1");
            this.progressBar1.MarqueeAnimationSpeed = 30;
            this.progressBar1.Maximum = 0;
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // btn_abort_pls
            // 
            resources.ApplyResources(this.btn_abort_pls, "btn_abort_pls");
            this.btn_abort_pls.Name = "btn_abort_pls";
            this.btn_abort_pls.UseVisualStyleBackColor = true;
            this.btn_abort_pls.Click += new System.EventHandler(this.btn_abort_pls_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 4000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lab_count
            // 
            resources.ApplyResources(this.lab_count, "lab_count");
            this.lab_count.Name = "lab_count";
            // 
            // lab_err
            // 
            resources.ApplyResources(this.lab_err, "lab_err");
            this.lab_err.Name = "lab_err";
            // 
            // pic_w
            // 
            resources.ApplyResources(this.pic_w, "pic_w");
            this.pic_w.Name = "pic_w";
            this.pic_w.TabStop = false;
            // 
            // pic_wait
            // 
            resources.ApplyResources(this.pic_wait, "pic_wait");
            this.pic_wait.Name = "pic_wait";
            this.pic_wait.TabStop = false;
            // 
            // Form9
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pic_wait);
            this.Controls.Add(this.pic_w);
            this.Controls.Add(this.lab_err);
            this.Controls.Add(this.lab_count);
            this.Controls.Add(this.btn_abort_pls);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.progressBar1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form9";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form9_FormClosing);
            this.Load += new System.EventHandler(this.Form9_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form9_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.pic_w)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_wait)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.ProgressBar progressBar1;
        public System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
        public System.Windows.Forms.Button btn_abort_pls;
        public System.Windows.Forms.Label lab_count;
        public System.Windows.Forms.Label lab_err;
        public System.Windows.Forms.PictureBox pic_w;
        public System.Windows.Forms.PictureBox pic_wait;
    }
}