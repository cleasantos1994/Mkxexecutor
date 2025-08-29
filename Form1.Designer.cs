namespace mkxecutor
{
    partial class executor
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Editor = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.consoleBox = new System.Windows.Forms.RichTextBox();
            this.runcode = new Guna.UI2.WinForms.Guna2Button();
            this.Attach = new Guna.UI2.WinForms.Guna2Button();
            this.autoattachtimer = new System.Windows.Forms.Timer(this.components);
            this.auto = new System.Windows.Forms.CheckBox();
            this.bypass = new System.Windows.Forms.CheckBox();
            this.CloseTheExecutor = new Guna.UI2.WinForms.Guna2Button();
            this.MinimizeTheExecutor = new Guna.UI2.WinForms.Guna2Button();
            this.Toolbox = new System.Windows.Forms.ListBox();
            this.executorthing = new Guna.UI2.WinForms.Guna2Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.Editor)).BeginInit();
            this.SuspendLayout();
            // 
            // Editor
            // 
            this.Editor.AllowExternalDrop = true;
            this.Editor.CreationProperties = null;
            this.Editor.DefaultBackgroundColor = System.Drawing.Color.White;
            this.Editor.Location = new System.Drawing.Point(13, 14);
            this.Editor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Editor.Name = "Editor";
            this.Editor.Size = new System.Drawing.Size(693, 370);
            this.Editor.TabIndex = 0;
            this.Editor.ZoomFactor = 1D;
            // 
            // consoleBox
            // 
            this.consoleBox.BackColor = System.Drawing.SystemColors.InfoText;
            this.consoleBox.ForeColor = System.Drawing.Color.Lime;
            this.consoleBox.Location = new System.Drawing.Point(13, 413);
            this.consoleBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.consoleBox.Name = "consoleBox";
            this.consoleBox.Size = new System.Drawing.Size(691, 156);
            this.consoleBox.TabIndex = 1;
            this.consoleBox.Text = "";
            // 
            // runcode
            // 
            this.runcode.Animated = true;
            this.runcode.AnimatedGIF = true;
            this.runcode.AutoRoundedCorners = true;
            this.runcode.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.runcode.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.runcode.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.runcode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.runcode.FillColor = System.Drawing.Color.Black;
            this.runcode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.runcode.ForeColor = System.Drawing.Color.White;
            this.runcode.Location = new System.Drawing.Point(730, 14);
            this.runcode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.runcode.Name = "runcode";
            this.runcode.Size = new System.Drawing.Size(174, 55);
            this.runcode.TabIndex = 2;
            this.runcode.Text = "Execute";
            this.runcode.Click += new System.EventHandler(this.runcode_Click);
            // 
            // Attach
            // 
            this.Attach.Animated = true;
            this.Attach.AnimatedGIF = true;
            this.Attach.AutoRoundedCorners = true;
            this.Attach.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Attach.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Attach.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Attach.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Attach.FillColor = System.Drawing.Color.Black;
            this.Attach.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Attach.ForeColor = System.Drawing.Color.White;
            this.Attach.Location = new System.Drawing.Point(730, 91);
            this.Attach.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Attach.Name = "Attach";
            this.Attach.Size = new System.Drawing.Size(174, 58);
            this.Attach.TabIndex = 3;
            this.Attach.Text = "Attach";
            this.Attach.Click += new System.EventHandler(this.Attach_Click);
            // 
            // auto
            // 
            this.auto.AutoSize = true;
            this.auto.Location = new System.Drawing.Point(13, 577);
            this.auto.Name = "auto";
            this.auto.Size = new System.Drawing.Size(120, 24);
            this.auto.TabIndex = 4;
            this.auto.Text = "Auto Attach";
            this.auto.UseVisualStyleBackColor = true;
            this.auto.CheckedChanged += new System.EventHandler(this.auto_CheckedChanged);
            // 
            // bypass
            // 
            this.bypass.AutoSize = true;
            this.bypass.Checked = true;
            this.bypass.CheckState = System.Windows.Forms.CheckState.Checked;
            this.bypass.Location = new System.Drawing.Point(139, 577);
            this.bypass.Name = "bypass";
            this.bypass.Size = new System.Drawing.Size(137, 24);
            this.bypass.TabIndex = 5;
            this.bypass.Text = "Bypass Byfron";
            this.bypass.UseVisualStyleBackColor = true;
            // 
            // CloseTheExecutor
            // 
            this.CloseTheExecutor.Animated = true;
            this.CloseTheExecutor.AutoRoundedCorners = true;
            this.CloseTheExecutor.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.CloseTheExecutor.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.CloseTheExecutor.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.CloseTheExecutor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.CloseTheExecutor.FillColor = System.Drawing.Color.Black;
            this.CloseTheExecutor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.CloseTheExecutor.ForeColor = System.Drawing.Color.White;
            this.CloseTheExecutor.Location = new System.Drawing.Point(1064, 2);
            this.CloseTheExecutor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.CloseTheExecutor.Name = "CloseTheExecutor";
            this.CloseTheExecutor.Size = new System.Drawing.Size(44, 32);
            this.CloseTheExecutor.TabIndex = 6;
            this.CloseTheExecutor.Text = "X";
            this.CloseTheExecutor.Click += new System.EventHandler(this.CloseTheExecutor_Click);
            // 
            // MinimizeTheExecutor
            // 
            this.MinimizeTheExecutor.Animated = true;
            this.MinimizeTheExecutor.AutoRoundedCorners = true;
            this.MinimizeTheExecutor.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.MinimizeTheExecutor.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.MinimizeTheExecutor.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.MinimizeTheExecutor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.MinimizeTheExecutor.FillColor = System.Drawing.Color.Black;
            this.MinimizeTheExecutor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeTheExecutor.ForeColor = System.Drawing.Color.White;
            this.MinimizeTheExecutor.Location = new System.Drawing.Point(1012, 2);
            this.MinimizeTheExecutor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MinimizeTheExecutor.Name = "MinimizeTheExecutor";
            this.MinimizeTheExecutor.Size = new System.Drawing.Size(44, 32);
            this.MinimizeTheExecutor.TabIndex = 7;
            this.MinimizeTheExecutor.Text = "-";
            this.MinimizeTheExecutor.Click += new System.EventHandler(this.MinimizeTheExecutor_Click);
            // 
            // Toolbox
            // 
            this.Toolbox.BackColor = System.Drawing.SystemColors.InfoText;
            this.Toolbox.ForeColor = System.Drawing.SystemColors.Info;
            this.Toolbox.FormattingEnabled = true;
            this.Toolbox.ImeMode = System.Windows.Forms.ImeMode.On;
            this.Toolbox.ItemHeight = 20;
            this.Toolbox.Location = new System.Drawing.Point(711, 413);
            this.Toolbox.Name = "Toolbox";
            this.Toolbox.Size = new System.Drawing.Size(169, 124);
            this.Toolbox.Sorted = true;
            this.Toolbox.TabIndex = 8;
            this.Toolbox.UseTabStops = false;
            // 
            // executorthing
            // 
            this.executorthing.AutoRoundedCorners = true;
            this.executorthing.BackColor = System.Drawing.Color.Red;
            this.executorthing.Location = new System.Drawing.Point(1064, 577);
            this.executorthing.Name = "executorthing";
            this.executorthing.Size = new System.Drawing.Size(34, 33);
            this.executorthing.TabIndex = 9;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // executor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1110, 622);
            this.Controls.Add(this.executorthing);
            this.Controls.Add(this.Toolbox);
            this.Controls.Add(this.MinimizeTheExecutor);
            this.Controls.Add(this.CloseTheExecutor);
            this.Controls.Add(this.bypass);
            this.Controls.Add(this.auto);
            this.Controls.Add(this.Attach);
            this.Controls.Add(this.runcode);
            this.Controls.Add(this.consoleBox);
            this.Controls.Add(this.Editor);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "executor";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.executor_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.executor_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.executor_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.executor_MouseUp);
            ((System.ComponentModel.ISupportInitialize)(this.Editor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Microsoft.Web.WebView2.WinForms.WebView2 Editor;
        private Guna.UI2.WinForms.Guna2Button Attach;
        private Guna.UI2.WinForms.Guna2Button runcode;
        private System.Windows.Forms.RichTextBox consoleBox;
        private System.Windows.Forms.CheckBox bypass;
        private System.Windows.Forms.CheckBox auto;
        private System.Windows.Forms.Timer autoattachtimer;
        private Guna.UI2.WinForms.Guna2Button CloseTheExecutor;
        private Guna.UI2.WinForms.Guna2Button MinimizeTheExecutor;
        private System.Windows.Forms.ListBox Toolbox;
        private Guna.UI2.WinForms.Guna2Panel executorthing;
        private System.Windows.Forms.Timer timer1;
    }
}

