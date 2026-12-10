namespace apptwo
{
    partial class Car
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
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtRate = new System.Windows.Forms.TextBox();
            this.txtCarModel = new System.Windows.Forms.TextBox();
            this.txtCarName = new System.Windows.Forms.TextBox();
            this.cmbCarID = new System.Windows.Forms.ComboBox();
            this.button4 = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.dgvCarRentInfo = new System.Windows.Forms.DataGridView();
            this.btnRent = new System.Windows.Forms.Button();
            this.txtRentTime = new System.Windows.Forms.TextBox();
            this.lblRentTime = new System.Windows.Forms.Label();
            this.cmbUserID = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarRentInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(82, 496);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 20);
            this.label3.TabIndex = 30;
            this.label3.Text = "Car Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(414, 499);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 29;
            this.label2.Text = "Car Model";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(716, 502);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 20);
            this.label1.TabIndex = 28;
            this.label1.Text = "Rate";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(898, 554);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(81, 33);
            this.btnAdd.TabIndex = 27;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(791, 556);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(81, 33);
            this.btnClear.TabIndex = 26;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtRate
            // 
            this.txtRate.Location = new System.Drawing.Point(800, 496);
            this.txtRate.Name = "txtRate";
            this.txtRate.Size = new System.Drawing.Size(179, 26);
            this.txtRate.TabIndex = 24;
            // 
            // txtCarModel
            // 
            this.txtCarModel.Location = new System.Drawing.Point(501, 496);
            this.txtCarModel.Name = "txtCarModel";
            this.txtCarModel.Size = new System.Drawing.Size(185, 26);
            this.txtCarModel.TabIndex = 23;
            // 
            // txtCarName
            // 
            this.txtCarName.Location = new System.Drawing.Point(202, 496);
            this.txtCarName.Name = "txtCarName";
            this.txtCarName.Size = new System.Drawing.Size(177, 26);
            this.txtCarName.TabIndex = 22;
            // 
            // cmbCarID
            // 
            this.cmbCarID.FormattingEnabled = true;
            this.cmbCarID.Location = new System.Drawing.Point(12, 226);
            this.cmbCarID.Name = "cmbCarID";
            this.cmbCarID.Size = new System.Drawing.Size(188, 28);
            this.cmbCarID.TabIndex = 21;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(12, 15);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(81, 28);
            this.button4.TabIndex = 20;
            this.button4.Text = "Back";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(12, 49);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(81, 28);
            this.btnDelete.TabIndex = 18;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 83);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(81, 33);
            this.button1.TabIndex = 17;
            this.button1.Text = "Comfirm";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // dgvCarRentInfo
            // 
            this.dgvCarRentInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCarRentInfo.Location = new System.Drawing.Point(269, 3);
            this.dgvCarRentInfo.Name = "dgvCarRentInfo";
            this.dgvCarRentInfo.RowHeadersWidth = 62;
            this.dgvCarRentInfo.RowTemplate.Height = 28;
            this.dgvCarRentInfo.Size = new System.Drawing.Size(867, 453);
            this.dgvCarRentInfo.TabIndex = 16;
            // 
            // btnRent
            // 
            this.btnRent.Location = new System.Drawing.Point(12, 173);
            this.btnRent.Name = "btnRent";
            this.btnRent.Size = new System.Drawing.Size(117, 33);
            this.btnRent.TabIndex = 31;
            this.btnRent.Text = "Give Rent";
            this.btnRent.UseVisualStyleBackColor = true;
            this.btnRent.Click += new System.EventHandler(this.btnRent_Click);
            // 
            // txtRentTime
            // 
            this.txtRentTime.Location = new System.Drawing.Point(12, 317);
            this.txtRentTime.Name = "txtRentTime";
            this.txtRentTime.Size = new System.Drawing.Size(188, 26);
            this.txtRentTime.TabIndex = 25;
            // 
            // lblRentTime
            // 
            this.lblRentTime.AutoSize = true;
            this.lblRentTime.BackColor = System.Drawing.Color.Transparent;
            this.lblRentTime.ForeColor = System.Drawing.SystemColors.Control;
            this.lblRentTime.Location = new System.Drawing.Point(62, 276);
            this.lblRentTime.Name = "lblRentTime";
            this.lblRentTime.Size = new System.Drawing.Size(82, 20);
            this.lblRentTime.TabIndex = 32;
            this.lblRentTime.Text = "Rent Time";
            // 
            // cmbUserID
            // 
            this.cmbUserID.FormattingEnabled = true;
            this.cmbUserID.Location = new System.Drawing.Point(12, 408);
            this.cmbUserID.Name = "cmbUserID";
            this.cmbUserID.Size = new System.Drawing.Size(188, 28);
            this.cmbUserID.TabIndex = 33;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(62, 366);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 20);
            this.label4.TabIndex = 34;
            this.label4.Text = "Select UserID";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(135, 173);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(117, 33);
            this.btnCalculate.TabIndex = 35;
            this.btnCalculate.Text = "Confirm";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // Car
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1148, 629);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbUserID);
            this.Controls.Add(this.lblRentTime);
            this.Controls.Add(this.btnRent);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtRentTime);
            this.Controls.Add(this.txtRate);
            this.Controls.Add(this.txtCarModel);
            this.Controls.Add(this.txtCarName);
            this.Controls.Add(this.cmbCarID);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dgvCarRentInfo);
            this.Name = "Car";
            this.Text = "Car";
            this.Load += new System.EventHandler(this.Car_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarRentInfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtRate;
        private System.Windows.Forms.TextBox txtCarModel;
        private System.Windows.Forms.TextBox txtCarName;
        private System.Windows.Forms.ComboBox cmbCarID;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgvCarRentInfo;
        private System.Windows.Forms.Button btnRent;
        private System.Windows.Forms.TextBox txtRentTime;
        private System.Windows.Forms.Label lblRentTime;
        private System.Windows.Forms.ComboBox cmbUserID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnCalculate;
    }
}