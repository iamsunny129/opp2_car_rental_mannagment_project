namespace apptwo
{
    partial class Payment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payment));
            this.btnback = new System.Windows.Forms.Button();
            this.btnpayonline = new System.Windows.Forms.Button();
            this.btnbKash = new System.Windows.Forms.Button();
            this.btncash = new System.Windows.Forms.Button();
            this.btnnagad = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnback
            // 
            this.btnback.Location = new System.Drawing.Point(12, 12);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(77, 28);
            this.btnback.TabIndex = 20;
            this.btnback.Text = "Back";
            this.btnback.UseVisualStyleBackColor = true;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // btnpayonline
            // 
            this.btnpayonline.Image = ((System.Drawing.Image)(resources.GetObject("btnpayonline.Image")));
            this.btnpayonline.Location = new System.Drawing.Point(174, 77);
            this.btnpayonline.Name = "btnpayonline";
            this.btnpayonline.Size = new System.Drawing.Size(145, 116);
            this.btnpayonline.TabIndex = 21;
            this.btnpayonline.Text = "Pay online";
            this.btnpayonline.UseVisualStyleBackColor = true;
            this.btnpayonline.Click += new System.EventHandler(this.btnpayonline_Click);
            // 
            // btnbKash
            // 
            this.btnbKash.Image = ((System.Drawing.Image)(resources.GetObject("btnbKash.Image")));
            this.btnbKash.Location = new System.Drawing.Point(23, 281);
            this.btnbKash.Name = "btnbKash";
            this.btnbKash.Size = new System.Drawing.Size(145, 143);
            this.btnbKash.TabIndex = 22;
            this.btnbKash.UseVisualStyleBackColor = true;
            this.btnbKash.Click += new System.EventHandler(this.btnbKash_Click);
            // 
            // btncash
            // 
            this.btncash.Image = ((System.Drawing.Image)(resources.GetObject("btncash.Image")));
            this.btncash.Location = new System.Drawing.Point(12, 77);
            this.btncash.Name = "btncash";
            this.btncash.Size = new System.Drawing.Size(156, 116);
            this.btncash.TabIndex = 23;
            this.btncash.Text = "Pay Cash";
            this.btncash.UseVisualStyleBackColor = true;
            this.btncash.Click += new System.EventHandler(this.btncash_Click);
            // 
            // btnnagad
            // 
            this.btnnagad.Image = ((System.Drawing.Image)(resources.GetObject("btnnagad.Image")));
            this.btnnagad.Location = new System.Drawing.Point(197, 281);
            this.btnnagad.Name = "btnnagad";
            this.btnnagad.Size = new System.Drawing.Size(151, 143);
            this.btnnagad.TabIndex = 24;
            this.btnnagad.UseVisualStyleBackColor = true;
            this.btnnagad.Click += new System.EventHandler(this.btnnagad_Click);
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(833, 538);
            this.Controls.Add(this.btnnagad);
            this.Controls.Add(this.btncash);
            this.Controls.Add(this.btnbKash);
            this.Controls.Add(this.btnpayonline);
            this.Controls.Add(this.btnback);
            this.Name = "Payment";
            this.Text = "Payment";
            this.Load += new System.EventHandler(this.Payment_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnback;
        private System.Windows.Forms.Button btnpayonline;
        private System.Windows.Forms.Button btnbKash;
        private System.Windows.Forms.Button btncash;
        private System.Windows.Forms.Button btnnagad;
    }
}