namespace DSS_GamingPhone
{
    partial class frmExplain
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvExplainWeight = new System.Windows.Forms.DataGridView();
            this.lstExplain = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExplainWeight)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(360, 26);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(169, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "GIẢI THÍCH KẾT QUẢ";
            // 
            // dgvExplainWeight
            // 
            this.dgvExplainWeight.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExplainWeight.Location = new System.Drawing.Point(95, 117);
            this.dgvExplainWeight.Name = "dgvExplainWeight";
            this.dgvExplainWeight.RowHeadersWidth = 62;
            this.dgvExplainWeight.RowTemplate.Height = 28;
            this.dgvExplainWeight.Size = new System.Drawing.Size(275, 328);
            this.dgvExplainWeight.TabIndex = 1;
            // 
            // lstExplain
            // 
            this.lstExplain.FormattingEnabled = true;
            this.lstExplain.ItemHeight = 20;
            this.lstExplain.Location = new System.Drawing.Point(557, 117);
            this.lstExplain.Name = "lstExplain";
            this.lstExplain.Size = new System.Drawing.Size(391, 324);
            this.lstExplain.TabIndex = 2;
            // 
            // frmExplain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1126, 683);
            this.Controls.Add(this.lstExplain);
            this.Controls.Add(this.dgvExplainWeight);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmExplain";
            this.Text = "frmExplain";
            this.Load += new System.EventHandler(this.frmExplain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExplainWeight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvExplainWeight;
        private System.Windows.Forms.ListBox lstExplain;
    }
}