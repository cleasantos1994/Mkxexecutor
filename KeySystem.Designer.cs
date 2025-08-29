namespace mkxecutor
{
    partial class KeySystem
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
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.freecontinue = new Guna.UI2.WinForms.Guna2Button();
            this.checkkey = new Guna.UI2.WinForms.Guna2Button();
            this.ox = new Guna.UI2.WinForms.Guna2TextBox();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // freecontinue
            // 
            this.freecontinue.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.freecontinue.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.freecontinue.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.freecontinue.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.freecontinue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.freecontinue.ForeColor = System.Drawing.Color.White;
            this.freecontinue.Location = new System.Drawing.Point(12, 12);
            this.freecontinue.Name = "freecontinue";
            this.freecontinue.Size = new System.Drawing.Size(180, 45);
            this.freecontinue.TabIndex = 0;
            this.freecontinue.Text = "Continue with Free Version";
            this.freecontinue.Click += new System.EventHandler(this.freecontinue_Click);
            // 
            // checkkey
            // 
            this.checkkey.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.checkkey.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.checkkey.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.checkkey.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.checkkey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkkey.ForeColor = System.Drawing.Color.White;
            this.checkkey.Location = new System.Drawing.Point(12, 77);
            this.checkkey.Name = "checkkey";
            this.checkkey.Size = new System.Drawing.Size(180, 45);
            this.checkkey.TabIndex = 1;
            this.checkkey.Text = "Check Key";
            this.checkkey.Click += new System.EventHandler(this.checkkey_Click);
            // 
            // ox
            // 
            this.ox.Animated = true;
            this.ox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.ox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ox.DefaultText = "";
            this.ox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.ox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.ox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ox.FillColor = System.Drawing.Color.Black;
            this.ox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.ox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ox.Location = new System.Drawing.Point(12, 145);
            this.ox.Name = "ox";
            this.ox.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.ox.PlaceholderText = "Put The Key Here";
            this.ox.SelectedText = "";
            this.ox.Size = new System.Drawing.Size(180, 150);
            this.ox.TabIndex = 2;
            // 
            // KeySystem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(748, 358);
            this.Controls.Add(this.ox);
            this.Controls.Add(this.checkkey);
            this.Controls.Add(this.freecontinue);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "KeySystem";
            this.Text = "KeySystem";
            this.Load += new System.EventHandler(this.KeySystem_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2TextBox ox;
        private Guna.UI2.WinForms.Guna2Button checkkey;
        private Guna.UI2.WinForms.Guna2Button freecontinue;
    }
}