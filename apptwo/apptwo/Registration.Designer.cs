namespace apptwo
{
    partial class Registration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registration));
            this.back = new System.Windows.Forms.Button();
            this.Clear = new System.Windows.Forms.Button();
            this.register = new System.Windows.Forms.Button();
            this.textBox_name = new System.Windows.Forms.TextBox();
            this.textBox_email = new System.Windows.Forms.TextBox();
            this.textBox_pass = new System.Windows.Forms.TextBox();
            this.textBox_con_pass = new System.Windows.Forms.TextBox();
            this.name = new System.Windows.Forms.Label();
            this.email = new System.Windows.Forms.Label();
            this.passwpd = new System.Windows.Forms.Label();
            this.com_pass = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox_role = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // back
            // 
            this.back.Location = new System.Drawing.Point(12, 12);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(84, 31);
            this.back.TabIndex = 0;
            this.back.Text = "Back";
            this.back.UseVisualStyleBackColor = true;
            this.back.Click += new System.EventHandler(this.back_Click);
            // 
            // Clear
            // 
            this.Clear.Location = new System.Drawing.Point(548, 389);
            this.Clear.Name = "Clear";
            this.Clear.Size = new System.Drawing.Size(82, 35);
            this.Clear.TabIndex = 1;
            this.Clear.Text = "Clear";
            this.Clear.UseVisualStyleBackColor = true;
            this.Clear.Click += new System.EventHandler(this.Clear_Click);
            // 
            // register
            // 
            this.register.Location = new System.Drawing.Point(652, 389);
            this.register.Name = "register";
            this.register.Size = new System.Drawing.Size(106, 35);
            this.register.TabIndex = 2;
            this.register.Text = "Register";
            this.register.UseVisualStyleBackColor = true;
            this.register.Click += new System.EventHandler(this.register_Click);
            // 
            // textBox_name
            // 
            this.textBox_name.Location = new System.Drawing.Point(382, 180);
            this.textBox_name.Name = "textBox_name";
            this.textBox_name.Size = new System.Drawing.Size(408, 26);
            this.textBox_name.TabIndex = 3;
            this.textBox_name.TextChanged += new System.EventHandler(this.textBox_name_TextChanged);
            // 
            // textBox_email
            // 
            this.textBox_email.Location = new System.Drawing.Point(382, 243);
            this.textBox_email.Name = "textBox_email";
            this.textBox_email.Size = new System.Drawing.Size(408, 26);
            this.textBox_email.TabIndex = 4;
            this.textBox_email.TextChanged += new System.EventHandler(this.textBox_email_TextChanged);
            // 
            // textBox_pass
            // 
            this.textBox_pass.Location = new System.Drawing.Point(382, 292);
            this.textBox_pass.Name = "textBox_pass";
            this.textBox_pass.Size = new System.Drawing.Size(408, 26);
            this.textBox_pass.TabIndex = 5;
            this.textBox_pass.TextChanged += new System.EventHandler(this.textBox_pass_TextChanged);
            // 
            // textBox_con_pass
            // 
            this.textBox_con_pass.Location = new System.Drawing.Point(382, 343);
            this.textBox_con_pass.Name = "textBox_con_pass";
            this.textBox_con_pass.Size = new System.Drawing.Size(408, 26);
            this.textBox_con_pass.TabIndex = 6;
            this.textBox_con_pass.TextChanged += new System.EventHandler(this.textBox_con_pass_TextChanged);
            // 
            // name
            // 
            this.name.AutoSize = true;
            this.name.BackColor = System.Drawing.Color.Transparent;
            this.name.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name.ForeColor = System.Drawing.SystemColors.Control;
            this.name.Location = new System.Drawing.Point(206, 186);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(55, 20);
            this.name.TabIndex = 7;
            this.name.Text = "Name";
            this.name.Click += new System.EventHandler(this.name_Click);
            // 
            // email
            // 
            this.email.AutoSize = true;
            this.email.BackColor = System.Drawing.Color.Transparent;
            this.email.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email.ForeColor = System.Drawing.SystemColors.Control;
            this.email.Location = new System.Drawing.Point(208, 249);
            this.email.Name = "email";
            this.email.Size = new System.Drawing.Size(53, 20);
            this.email.TabIndex = 8;
            this.email.Text = "Email";
            this.email.Click += new System.EventHandler(this.label2_Click);
            // 
            // passwpd
            // 
            this.passwpd.AutoSize = true;
            this.passwpd.BackColor = System.Drawing.Color.Transparent;
            this.passwpd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwpd.ForeColor = System.Drawing.SystemColors.Control;
            this.passwpd.Location = new System.Drawing.Point(206, 298);
            this.passwpd.Name = "passwpd";
            this.passwpd.Size = new System.Drawing.Size(86, 20);
            this.passwpd.TabIndex = 9;
            this.passwpd.Text = "Password";
            this.passwpd.Click += new System.EventHandler(this.passwpd_Click);
            // 
            // com_pass
            // 
            this.com_pass.AutoSize = true;
            this.com_pass.BackColor = System.Drawing.Color.Transparent;
            this.com_pass.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.com_pass.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.com_pass.Location = new System.Drawing.Point(206, 349);
            this.com_pass.Name = "com_pass";
            this.com_pass.Size = new System.Drawing.Size(168, 20);
            this.com_pass.TabIndex = 10;
            this.com_pass.Text = "Comfirm Password";
            this.com_pass.Click += new System.EventHandler(this.com_pass_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(208, 134);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 20);
            this.label1.TabIndex = 12;
            this.label1.Text = "Role";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // comboBox_role
            // 
            this.comboBox_role.FormattingEnabled = true;
            this.comboBox_role.Items.AddRange(new object[] {
            "Admin",
            "User"});
            this.comboBox_role.Location = new System.Drawing.Point(382, 122);
            this.comboBox_role.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBox_role.Name = "comboBox_role";
            this.comboBox_role.Size = new System.Drawing.Size(408, 28);
            this.comboBox_role.TabIndex = 11;
            this.comboBox_role.SelectedIndexChanged += new System.EventHandler(this.comboBox_role_SelectedIndexChanged);
            // 
            // Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1048, 537);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox_role);
            this.Controls.Add(this.com_pass);
            this.Controls.Add(this.passwpd);
            this.Controls.Add(this.email);
            this.Controls.Add(this.name);
            this.Controls.Add(this.textBox_con_pass);
            this.Controls.Add(this.textBox_pass);
            this.Controls.Add(this.textBox_email);
            this.Controls.Add(this.textBox_name);
            this.Controls.Add(this.register);
            this.Controls.Add(this.Clear);
            this.Controls.Add(this.back);
            this.Name = "Registration";
            this.Text = "Registration";
            this.Load += new System.EventHandler(this.Registration_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button back;
        private System.Windows.Forms.Button Clear;
        private System.Windows.Forms.Button register;
        private System.Windows.Forms.TextBox textBox_name;
        private System.Windows.Forms.TextBox textBox_email;
        private System.Windows.Forms.TextBox textBox_pass;
        private System.Windows.Forms.TextBox textBox_con_pass;
        private System.Windows.Forms.Label name;
        private System.Windows.Forms.Label email;
        private System.Windows.Forms.Label passwpd;
        private System.Windows.Forms.Label com_pass;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox_role;
    }
}