namespace ContractViewerApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox comboCategory;
        private System.Windows.Forms.TextBox txtAgreementNo;
        private System.Windows.Forms.Button btnFetch;
        private System.Windows.Forms.DataGridView dataGridContract;
        private System.Windows.Forms.TextBox txtProgress;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblAgreementNo;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.Button btnExportXlsx;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.comboCategory = new System.Windows.Forms.ComboBox();
            this.comboCategory.SelectedIndexChanged += new System.EventHandler(this.comboCategory_SelectedIndexChanged);
            this.txtAgreementNo = new System.Windows.Forms.TextBox();
            this.btnFetch = new System.Windows.Forms.Button();
            this.dataGridContract = new System.Windows.Forms.DataGridView();
            this.txtProgress = new System.Windows.Forms.TextBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblAgreementNo = new System.Windows.Forms.Label();
            this.lblProgress = new System.Windows.Forms.Label();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.btnExportXlsx = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridContract)).BeginInit();
            this.SuspendLayout();

            // lblCategory
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(12, 15);
            this.lblCategory.Text = "Category:";

            // comboCategory
            this.comboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCategory.DropDownWidth = 400;
            this.comboCategory.Width = 400;

            this.comboCategory.Location = new System.Drawing.Point(100, 12);
            this.comboCategory.Size = new System.Drawing.Size(280, 21);

            // lblAgreementNo
            this.lblAgreementNo.AutoSize = true;
            this.lblAgreementNo.Location = new System.Drawing.Point(12, 45);
            this.lblAgreementNo.Text = "Agreement No:";

            // txtAgreementNo
            this.txtAgreementNo.Location = new System.Drawing.Point(100, 42);
            this.txtAgreementNo.Size = new System.Drawing.Size(280, 20);

            // btnFetch
            this.btnFetch.Location = new System.Drawing.Point(390, 40);
            this.btnFetch.Size = new System.Drawing.Size(75, 23);
            this.btnFetch.Text = "Fetch";
            this.btnFetch.Click += new System.EventHandler(this.btnFetch_Click);

            // dataGridContract
            this.dataGridContract.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridContract.Location = new System.Drawing.Point(12, 80);
            this.dataGridContract.Size = new System.Drawing.Size(560, 180);

            // lblProgress
            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new System.Drawing.Point(12, 270);
            this.lblProgress.Text = "Physical Progress:";

            // txtProgress
            this.txtProgress.Location = new System.Drawing.Point(130, 267);
            this.txtProgress.Size = new System.Drawing.Size(280, 20);

            // lblRemarks
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Location = new System.Drawing.Point(12, 300);
            this.lblRemarks.Text = "Remarks:";

            // txtRemarks
            this.txtRemarks.Location = new System.Drawing.Point(130, 297);
            this.txtRemarks.Size = new System.Drawing.Size(280, 20);

            // btnUpdate
            this.btnUpdate.Location = new System.Drawing.Point(420, 285);
            this.btnUpdate.Size = new System.Drawing.Size(75, 30);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // MainForm
            this.ClientSize = new System.Drawing.Size(584, 341);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.comboCategory);
            this.Controls.Add(this.lblAgreementNo);
            this.Controls.Add(this.txtAgreementNo);
            this.Controls.Add(this.btnFetch);
            this.Controls.Add(this.dataGridContract);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.txtProgress);
            this.Controls.Add(this.lblRemarks);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnExportXlsx);
            this.Text = "Contract Viewer";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridContract)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

            // 
            // btnExportXlsx
            // 
            this.btnExportXlsx.Location = new System.Drawing.Point(470, 40);
            this.btnExportXlsx.Name = "btnExportXlsx";
            this.btnExportXlsx.Size = new System.Drawing.Size(100, 23);
            this.btnExportXlsx.Text = "Export Excel";
            this.btnExportXlsx.UseVisualStyleBackColor = true;
            this.btnExportXlsx.Click += new System.EventHandler(this.btnExportXlsx_Click);

            
        }
    }
}


//connectionString="server=192.168.1.10;user=dotnet_user;password=your_password;database=your_database;"