namespace GovServices
{
    partial class ServiceRequestForm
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
            this.slcServiceREquestHome = new System.Windows.Forms.SplitContainer();
            this.btnClear = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ViewDependencies = new System.Windows.Forms.DataGridViewButtonColumn();
            this.txtServiceID = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.slcServiceREquestHome)).BeginInit();
            this.slcServiceREquestHome.Panel1.SuspendLayout();
            this.slcServiceREquestHome.Panel2.SuspendLayout();
            this.slcServiceREquestHome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // slcServiceREquestHome
            // 
            this.slcServiceREquestHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.slcServiceREquestHome.Location = new System.Drawing.Point(0, 0);
            this.slcServiceREquestHome.Name = "slcServiceREquestHome";
            // 
            // slcServiceREquestHome.Panel1
            // 
            this.slcServiceREquestHome.Panel1.Controls.Add(this.txtServiceID);
            this.slcServiceREquestHome.Panel1.Controls.Add(this.btnClear);
            // 
            // slcServiceREquestHome.Panel2
            // 
            this.slcServiceREquestHome.Panel2.Controls.Add(this.dataGridView1);
            this.slcServiceREquestHome.Size = new System.Drawing.Size(800, 450);
            this.slcServiceREquestHome.SplitterDistance = 266;
            this.slcServiceREquestHome.TabIndex = 0;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(91, 196);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 0;
            this.btnClear.Text = "button1";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ViewDependencies});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(530, 450);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // ViewDependencies
            // 
            this.ViewDependencies.HeaderText = "ViewDependencies";
            this.ViewDependencies.Name = "ViewDependencies";
            // 
            // txtServiceID
            // 
            this.txtServiceID.Location = new System.Drawing.Point(91, 148);
            this.txtServiceID.Name = "txtServiceID";
            this.txtServiceID.Size = new System.Drawing.Size(100, 20);
            this.txtServiceID.TabIndex = 1;
            // 
            // ServiceRequestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.slcServiceREquestHome);
            this.Name = "ServiceRequestForm";
            this.Text = "ServiceRequestForm";
            this.slcServiceREquestHome.Panel1.ResumeLayout(false);
            this.slcServiceREquestHome.Panel1.PerformLayout();
            this.slcServiceREquestHome.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.slcServiceREquestHome)).EndInit();
            this.slcServiceREquestHome.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer slcServiceREquestHome;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridViewButtonColumn ViewDependencies;
        private System.Windows.Forms.TextBox txtServiceID;
    }
}