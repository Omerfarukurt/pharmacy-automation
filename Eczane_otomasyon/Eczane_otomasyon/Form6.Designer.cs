namespace Eczane_otomasyon
{
    partial class Form6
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
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tCDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adsoyadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ilaçAdıDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eklenmeTarihiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hastaBilgileriBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.eczane_1DataSet7 = new Eczane_otomasyon.Eczane_1DataSet7();
            this.hastaBilgileriTableAdapter = new Eczane_otomasyon.Eczane_1DataSet7TableAdapters.HastaBilgileriTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hastaBilgileriBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczane_1DataSet7)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tCDataGridViewTextBoxColumn,
            this.adsoyadDataGridViewTextBoxColumn,
            this.ilaçAdıDataGridViewTextBoxColumn,
            this.eklenmeTarihiDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.hastaBilgileriBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(182, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(444, 426);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // tCDataGridViewTextBoxColumn
            // 
            this.tCDataGridViewTextBoxColumn.DataPropertyName = "TC";
            this.tCDataGridViewTextBoxColumn.HeaderText = "TC";
            this.tCDataGridViewTextBoxColumn.Name = "tCDataGridViewTextBoxColumn";
            // 
            // adsoyadDataGridViewTextBoxColumn
            // 
            this.adsoyadDataGridViewTextBoxColumn.DataPropertyName = "adsoyad";
            this.adsoyadDataGridViewTextBoxColumn.HeaderText = "adsoyad";
            this.adsoyadDataGridViewTextBoxColumn.Name = "adsoyadDataGridViewTextBoxColumn";
            // 
            // ilaçAdıDataGridViewTextBoxColumn
            // 
            this.ilaçAdıDataGridViewTextBoxColumn.DataPropertyName = "ilaçAdı";
            this.ilaçAdıDataGridViewTextBoxColumn.HeaderText = "ilaçAdı";
            this.ilaçAdıDataGridViewTextBoxColumn.Name = "ilaçAdıDataGridViewTextBoxColumn";
            // 
            // eklenmeTarihiDataGridViewTextBoxColumn
            // 
            this.eklenmeTarihiDataGridViewTextBoxColumn.DataPropertyName = "eklenmeTarihi";
            this.eklenmeTarihiDataGridViewTextBoxColumn.HeaderText = "eklenmeTarihi";
            this.eklenmeTarihiDataGridViewTextBoxColumn.Name = "eklenmeTarihiDataGridViewTextBoxColumn";
            // 
            // hastaBilgileriBindingSource
            // 
            this.hastaBilgileriBindingSource.DataMember = "HastaBilgileri";
            this.hastaBilgileriBindingSource.DataSource = this.eczane_1DataSet7;
            // 
            // eczane_1DataSet7
            // 
            this.eczane_1DataSet7.DataSetName = "Eczane_1DataSet7";
            this.eczane_1DataSet7.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // hastaBilgileriTableAdapter
            // 
            this.hastaBilgileriTableAdapter.ClearBeforeFill = true;
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form6";
            this.Text = "Form6";
            this.Load += new System.EventHandler(this.Form6_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hastaBilgileriBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczane_1DataSet7)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private Eczane_1DataSet7 eczane_1DataSet7;
        private System.Windows.Forms.BindingSource hastaBilgileriBindingSource;
        private Eczane_1DataSet7TableAdapters.HastaBilgileriTableAdapter hastaBilgileriTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn tCDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn adsoyadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçAdıDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn eklenmeTarihiDataGridViewTextBoxColumn;
    }
}