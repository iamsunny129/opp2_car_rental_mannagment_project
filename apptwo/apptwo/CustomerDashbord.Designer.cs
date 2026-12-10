namespace apptwo
{
    partial class CustomerDashbord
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerDashbord));
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.dgvCarDetails = new System.Windows.Forms.DataGridView();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.txtRentTime = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button1.BackgroundImage")));
            this.button1.Location = new System.Drawing.Point(825, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(174, 168);
            this.button1.TabIndex = 0;
            this.button1.Text = "profile";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.Location = new System.Drawing.Point(853, 393);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(122, 110);
            this.button2.TabIndex = 1;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(-10, 0);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(829, 52);
            this.button3.TabIndex = 2;
            this.button3.Text = "Available Cars";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // dgvCarDetails
            // 
            this.dgvCarDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCarDetails.Location = new System.Drawing.Point(0, 58);
            this.dgvCarDetails.Name = "dgvCarDetails";
            this.dgvCarDetails.RowHeadersWidth = 62;
            this.dgvCarDetails.RowTemplate.Height = 28;
            this.dgvCarDetails.Size = new System.Drawing.Size(819, 138);
            this.dgvCarDetails.TabIndex = 3;
            // 
            // btnConfirm
            // 
            this.btnConfirm.Location = new System.Drawing.Point(56, 354);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(88, 31);
            this.btnConfirm.TabIndex = 10;
            this.btnConfirm.Text = "Comfirm";
            this.btnConfirm.UseVisualStyleBackColor = true;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // txtRentTime
            // 
            this.txtRentTime.Location = new System.Drawing.Point(12, 299);
            this.txtRentTime.Name = "txtRentTime";
            this.txtRentTime.Size = new System.Drawing.Size(217, 26);
            this.txtRentTime.TabIndex = 11;
            this.txtRentTime.TextChanged += new System.EventHandler(this.txtRentTime_TextChanged_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(8, 258);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(237, 20);
            this.label1.TabIndex = 12;
            this.label1.Text = "How many days you want to rent";
            // 
            // CustomerDashbord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1000, 515);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRentTime);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.dgvCarDetails);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "CustomerDashbord";
            this.Text = "CustomerDashbord";
            this.Load += new System.EventHandler(this.CustomerDashbord_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dgvCarDetails;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.TextBox txtRentTime;
        private System.Windows.Forms.Label label1;
    }
}