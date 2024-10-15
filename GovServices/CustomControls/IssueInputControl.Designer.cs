namespace GovServices.CustomControls
{
    partial class IssueInputControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ofdSupDoc = new System.Windows.Forms.OpenFileDialog();
            this.storageHelperBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDexcription = new System.Windows.Forms.RichTextBox();
            this.btnAddDocs = new System.Windows.Forms.Button();
            this.lsbUtrls = new System.Windows.Forms.ListBox();
            this.prgTotalFIll = new System.Windows.Forms.ProgressBar();
            this.urlBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.categoryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.tlpIssue = new System.Windows.Forms.TableLayoutPanel();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.storageHelperBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.urlBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoryBindingSource)).BeginInit();
            this.tlpIssue.SuspendLayout();
            this.SuspendLayout();
            // 
            // ofdSupDoc
            // 
            this.ofdSupDoc.Multiselect = true;
            // 
            // storageHelperBindingSource
            // 
            this.storageHelperBindingSource.DataSource = typeof(GovServices.StorageHelper);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 99);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(3);
            this.label2.Size = new System.Drawing.Size(197, 126);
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
            this.label3.Size = new System.Drawing.Size(197, 32);
            this.label3.TabIndex = 5;
            this.label3.Text = "Supporting Documents";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtDexcription
            // 
            this.txtDexcription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDexcription.Location = new System.Drawing.Point(206, 99);
            this.txtDexcription.Name = "txtDexcription";
            this.txtDexcription.Size = new System.Drawing.Size(469, 126);
            this.txtDexcription.TabIndex = 2;
            this.txtDexcription.Text = "";
            // 
            // btnAddDocs
            // 
            this.btnAddDocs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddDocs.Location = new System.Drawing.Point(206, 231);
            this.btnAddDocs.Name = "btnAddDocs";
            this.btnAddDocs.Size = new System.Drawing.Size(469, 32);
            this.btnAddDocs.TabIndex = 3;
            this.btnAddDocs.Text = "Add Document";
            this.btnAddDocs.UseVisualStyleBackColor = true;
            // 
            // lsbUtrls
            // 
            this.lsbUtrls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsbUtrls.FormattingEnabled = true;
            this.lsbUtrls.Location = new System.Drawing.Point(206, 269);
            this.lsbUtrls.Name = "lsbUtrls";
            this.lsbUtrls.Size = new System.Drawing.Size(469, 57);
            this.lsbUtrls.TabIndex = 10;
            // 
            // prgTotalFIll
            // 
            this.tlpIssue.SetColumnSpan(this.prgTotalFIll, 2);
            this.prgTotalFIll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgTotalFIll.Location = new System.Drawing.Point(3, 332);
            this.prgTotalFIll.Name = "prgTotalFIll";
            this.prgTotalFIll.Size = new System.Drawing.Size(672, 23);
            this.prgTotalFIll.TabIndex = 1;
            // 
            // categoryBindingSource
            // 
            this.categoryBindingSource.DataSource = typeof(GovServices.Models.Category);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 269);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(3);
            this.label1.Size = new System.Drawing.Size(197, 57);
            this.label1.TabIndex = 7;
            this.label1.Text = "Selected Documnets\r\n";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCategory.Location = new System.Drawing.Point(3, 72);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(3);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Padding = new System.Windows.Forms.Padding(3);
            this.lblCategory.Size = new System.Drawing.Size(197, 21);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Select Category";
            this.lblCategory.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // tlpIssue
            // 
            this.tlpIssue.AutoScroll = true;
            this.tlpIssue.AutoSize = true;
            this.tlpIssue.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpIssue.ColumnCount = 2;
            this.tlpIssue.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpIssue.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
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
            this.tlpIssue.RowCount = 8;
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIssue.Size = new System.Drawing.Size(678, 587);
            this.tlpIssue.TabIndex = 1;
            // 
            // txtLocation
            // 
            this.txtLocation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLocation.Location = new System.Drawing.Point(206, 3);
            this.txtLocation.Multiline = true;
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(469, 63);
            this.txtLocation.TabIndex = 0;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLocation.Location = new System.Drawing.Point(3, 3);
            this.lblLocation.Margin = new System.Windows.Forms.Padding(3);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Padding = new System.Windows.Forms.Padding(3);
            this.lblLocation.Size = new System.Drawing.Size(197, 19);
            this.lblLocation.TabIndex = 1;
            this.lblLocation.Text = "Location Of Issue";
            this.lblLocation.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cmbCategory
            // 
            this.cmbCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCategory.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.categoryBindingSource, "Name", true));
            this.cmbCategory.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.categoryBindingSource, "Name", true));
            this.cmbCategory.DataSource = this.categoryBindingSource;
            this.cmbCategory.DisplayMember = "Name";
            this.cmbCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(206, 72);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(469, 21);
            this.cmbCategory.TabIndex = 1;
            // 
            // IssueInputControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tlpIssue);
            this.Name = "IssueInputControl";
            this.Size = new System.Drawing.Size(678, 587);
            ((System.ComponentModel.ISupportInitialize)(this.storageHelperBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.urlBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoryBindingSource)).EndInit();
            this.tlpIssue.ResumeLayout(false);
            this.tlpIssue.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog ofdSupDoc;
        private System.Windows.Forms.BindingSource storageHelperBindingSource;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox txtDexcription;
        private System.Windows.Forms.Button btnAddDocs;
        private System.Windows.Forms.ListBox lsbUtrls;
        private System.Windows.Forms.ProgressBar prgTotalFIll;
        private System.Windows.Forms.TableLayoutPanel tlpIssue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.BindingSource categoryBindingSource;
        private System.Windows.Forms.BindingSource urlBindingSource;
    }
}
