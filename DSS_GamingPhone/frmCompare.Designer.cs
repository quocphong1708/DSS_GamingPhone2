namespace DSS_GamingPhone
{
    partial class frmCompare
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
            this.cbPhone1 = new System.Windows.Forms.ComboBox();
            this.cbPhone2 = new System.Windows.Forms.ComboBox();
            this.btnCompare = new System.Windows.Forms.Button();
            this.dgvCompare = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompare)).BeginInit();
            this.SuspendLayout();
            // 
            // cbPhone1
            // 
            this.cbPhone1.FormattingEnabled = true;
            this.cbPhone1.Location = new System.Drawing.Point(112, 67);
            this.cbPhone1.Name = "cbPhone1";
            this.cbPhone1.Size = new System.Drawing.Size(121, 28);
            this.cbPhone1.TabIndex = 0;
            // 
            // cbPhone2
            // 
            this.cbPhone2.FormattingEnabled = true;
            this.cbPhone2.Location = new System.Drawing.Point(609, 66);
            this.cbPhone2.Name = "cbPhone2";
            this.cbPhone2.Size = new System.Drawing.Size(121, 28);
            this.cbPhone2.TabIndex = 1;
            // 
            // btnCompare
            // 
            this.btnCompare.Location = new System.Drawing.Point(395, 184);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Size = new System.Drawing.Size(161, 36);
            this.btnCompare.TabIndex = 2;
            this.btnCompare.Text = "So sánh";
            this.btnCompare.UseVisualStyleBackColor = true;
            this.btnCompare.Click += new System.EventHandler(this.btnCompare_Click);
            // 
            // dgvCompare
            // 
            this.dgvCompare.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompare.Location = new System.Drawing.Point(205, 306);
            this.dgvCompare.Name = "dgvCompare";
            this.dgvCompare.RowHeadersWidth = 62;
            this.dgvCompare.RowTemplate.Height = 28;
            this.dgvCompare.Size = new System.Drawing.Size(585, 282);
            this.dgvCompare.TabIndex = 3;
            // 
            // frmCompare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 791);
            this.Controls.Add(this.dgvCompare);
            this.Controls.Add(this.btnCompare);
            this.Controls.Add(this.cbPhone2);
            this.Controls.Add(this.cbPhone1);
            this.Name = "frmCompare";
            this.Text = "frmCompare";
            this.Load += new System.EventHandler(this.frmCompare_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompare)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbPhone1;
        private System.Windows.Forms.ComboBox cbPhone2;
        private System.Windows.Forms.Button btnCompare;
        private System.Windows.Forms.DataGridView dgvCompare;
    }
}