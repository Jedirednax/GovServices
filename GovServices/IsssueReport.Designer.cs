namespace GovServices
{
    partial class IsssueReport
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
            if(disposing && (components != null))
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
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.RepotBinding = new System.Windows.Forms.BindingSource(this.components);
            this.tlpIssue = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.categoryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDexcription = new System.Windows.Forms.RichTextBox();
            this.btnAddDocs = new System.Windows.Forms.Button();
            this.lsbUtrls = new System.Windows.Forms.ListBox();
            this.prgTotalFIll = new System.Windows.Forms.ProgressBar();
            this.urlBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ofdSupDoc = new System.Windows.Forms.OpenFileDialog();
            this.programBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.reportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.RepotBinding)).BeginInit();
            this.tlpIssue.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.categoryBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.urlBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.programBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reportBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // txtLocation
            // 
            this.txtLocation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLocation.Location = new System.Drawing.Point(118, 3);
            this.txtLocation.Multiline = true;
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(263, 63);
            this.txtLocation.TabIndex = 0;
            this.txtLocation.TextChanged += new System.EventHandler(this.txtLocation_TextChanged);
            // 
            // RepotBinding
            // 
            this.RepotBinding.DataSource = typeof(GovServices.Report);
            // 
            // tlpIssue
            // 
            this.tlpIssue.AutoScroll = true;
            this.tlpIssue.AutoSize = true;
            this.tlpIssue.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpIssue.ColumnCount = 2;
            this.tlpIssue.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpIssue.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tlpIssue.Controls.Add(this.tableLayoutPanel2, 0, 6);
            this.tlpIssue.Controls.Add(this.label1, 0, 4);
            this.tlpIssue.Controls.Add(this.txtLocation, 1, 0);
            this.tlpIssue.Controls.Add(this.lblLocation, 0, 0);
            this.tlpIssue.Controls.Add(this.lblCategory, 0, 1);
            this.tlpIssue.Controls.Add(this.cmbCategory, 1, 1);
            this.tlpIssue.Controls.Add(this.label2, 0, 2);
            this.tlpIssue.Controls.Add(this.label3, 0, 3);
            this.tlpIssue.Controls.Add(this.txtDexcription, 1, 2);
            this.tlpIssue.Controls.Add(this.btnAddDocs, 1, 3);
            this.tlpIssue.Controls.Add(this.lsbUtrls, 1, 4);
            this.tlpIssue.Controls.Add(this.prgTotalFIll, 1, 5);
            this.tlpIssue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpIssue.Location = new System.Drawing.Point(0, 0);
            this.tlpIssue.Name = "tlpIssue";
            this.tlpIssue.RowCount = 7;
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpIssue.Size = new System.Drawing.Size(384, 411);
            this.tlpIssue.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoSize = true;
            this.tableLayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tlpIssue.SetColumnSpan(this.tableLayoutPanel2, 2);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnCancel, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnSubmit, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 361);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(378, 47);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.AutoSize = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Location = new System.Drawing.Point(3, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(183, 41);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.AutoSize = true;
            this.btnSubmit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSubmit.Location = new System.Drawing.Point(192, 3);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(183, 41);
            this.btnSubmit.TabIndex = 5;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 269);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(3);
            this.label1.Size = new System.Drawing.Size(109, 57);
            this.label1.TabIndex = 7;
            this.label1.Text = "Selected Documnets\r\n";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLocation.Location = new System.Drawing.Point(3, 3);
            this.lblLocation.Margin = new System.Windows.Forms.Padding(3);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Padding = new System.Windows.Forms.Padding(3);
            this.lblLocation.Size = new System.Drawing.Size(109, 19);
            this.lblLocation.TabIndex = 1;
            this.lblLocation.Text = "Location Of Issue";
            this.lblLocation.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCategory.Location = new System.Drawing.Point(3, 72);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(3);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Padding = new System.Windows.Forms.Padding(3);
            this.lblCategory.Size = new System.Drawing.Size(109, 21);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Select Category";
            this.lblCategory.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cmbCategory
            // 
            this.cmbCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCategory.DataSource = this.categoryBindingSource;
            this.cmbCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(118, 72);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(263, 21);
            this.cmbCategory.TabIndex = 1;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // categoryBindingSource
            // 
            this.categoryBindingSource.DataSource = typeof(GovServices.IsssueReport.Category);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 99);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(3);
            this.label2.Size = new System.Drawing.Size(109, 126);
            this.label2.TabIndex = 4;
            this.label2.Text = "Description of Issue";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 231);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(3);
            this.label3.Size = new System.Drawing.Size(109, 32);
            this.label3.TabIndex = 5;
            this.label3.Text = "Supporting Documents";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtDexcription
            // 
            this.txtDexcription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDexcription.Location = new System.Drawing.Point(118, 99);
            this.txtDexcription.Name = "txtDexcription";
            this.txtDexcription.Size = new System.Drawing.Size(263, 126);
            this.txtDexcription.TabIndex = 2;
            this.txtDexcription.Text = "";
            this.txtDexcription.TextChanged += new System.EventHandler(this.txtDexcription_TextChanged);
            // 
            // btnAddDocs
            // 
            this.btnAddDocs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddDocs.Location = new System.Drawing.Point(118, 231);
            this.btnAddDocs.Name = "btnAddDocs";
            this.btnAddDocs.Size = new System.Drawing.Size(263, 32);
            this.btnAddDocs.TabIndex = 3;
            this.btnAddDocs.Text = "Add Document";
            this.btnAddDocs.UseVisualStyleBackColor = true;
            this.btnAddDocs.Click += new System.EventHandler(this.btnAddDocs_Click);
            // 
            // lsbUtrls
            // 
            this.lsbUtrls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsbUtrls.FormattingEnabled = true;
            this.lsbUtrls.Location = new System.Drawing.Point(118, 269);
            this.lsbUtrls.Name = "lsbUtrls";
            this.lsbUtrls.Size = new System.Drawing.Size(263, 57);
            this.lsbUtrls.TabIndex = 10;
            // 
            // prgTotalFIll
            // 
            this.tlpIssue.SetColumnSpan(this.prgTotalFIll, 2);
            this.prgTotalFIll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgTotalFIll.Location = new System.Drawing.Point(3, 332);
            this.prgTotalFIll.Name = "prgTotalFIll";
            this.prgTotalFIll.Size = new System.Drawing.Size(378, 23);
            this.prgTotalFIll.TabIndex = 1;
            // 
            // urlBindingSource
            // 
            this.urlBindingSource.DataMember = "Url";
            this.urlBindingSource.DataSource = this.RepotBinding;
            // 
            // ofdSupDoc
            // 
            this.ofdSupDoc.Multiselect = true;
            // 
            // programBindingSource
            // 
            this.programBindingSource.DataSource = typeof(GovServices.Program);
            // 
            // reportBindingSource
            // 
            this.reportBindingSource.DataSource = typeof(GovServices.Report);
            // 
            // IsssueReport
            // 
            this.AcceptButton = this.btnSubmit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(384, 411);
            this.Controls.Add(this.tlpIssue);
            this.MinimumSize = new System.Drawing.Size(400, 450);
            this.Name = "IsssueReport";
            this.Text = "ReportIssues";
            ((System.ComponentModel.ISupportInitialize)(this.RepotBinding)).EndInit();
            this.tlpIssue.ResumeLayout(false);
            this.tlpIssue.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.categoryBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.urlBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.programBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reportBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource RepotBinding;
        private System.Windows.Forms.TableLayoutPanel tlpIssue;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.BindingSource categoryBindingSource;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox txtDexcription;
        private System.Windows.Forms.Button btnAddDocs;
        private System.Windows.Forms.ProgressBar prgTotalFIll;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.OpenFileDialog ofdSupDoc;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.ListBox lsbUtrls;
        private System.Windows.Forms.BindingSource urlBindingSource;
        private System.Windows.Forms.BindingSource programBindingSource;
        private System.Windows.Forms.BindingSource reportBindingSource;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnCancel;
    }
}

