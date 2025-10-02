namespace Eczane_otomasyon
{
    partial class Form5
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
            this.ilaçadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ilaçdozDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ilaçadetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ilaçfiyatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ilaçekleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.eczane_1DataSet2 = new Eczane_otomasyon.Eczane_1DataSet2();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.hastatc_txt = new System.Windows.Forms.TextBox();
            this.ilaç_txt = new System.Windows.Forms.TextBox();
            this.doz_txt = new System.Windows.Forms.TextBox();
            this.fiyat_txt = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.İlaç_ekleTableAdapter = new Eczane_otomasyon.Eczane_1DataSet2TableAdapters.İlaç_ekleTableAdapter();
            this.adet_txt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.İlaçToplam_txt = new System.Windows.Forms.ListBox();
            this.fiyatToplam_txt = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ilaçekleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczane_1DataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ilaçadDataGridViewTextBoxColumn,
            this.ilaçdozDataGridViewTextBoxColumn,
            this.ilaçadetDataGridViewTextBoxColumn,
            this.ilaçfiyatDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.ilaçekleBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(347, 63);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(441, 375);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // ilaçadDataGridViewTextBoxColumn
            // 
            this.ilaçadDataGridViewTextBoxColumn.DataPropertyName = "İlaç_ad";
            this.ilaçadDataGridViewTextBoxColumn.HeaderText = "iLAÇ ADI";
            this.ilaçadDataGridViewTextBoxColumn.Name = "ilaçadDataGridViewTextBoxColumn";
            // 
            // ilaçdozDataGridViewTextBoxColumn
            // 
            this.ilaçdozDataGridViewTextBoxColumn.DataPropertyName = "İlaç_doz";
            this.ilaçdozDataGridViewTextBoxColumn.HeaderText = "DOZ";
            this.ilaçdozDataGridViewTextBoxColumn.Name = "ilaçdozDataGridViewTextBoxColumn";
            // 
            // ilaçadetDataGridViewTextBoxColumn
            // 
            this.ilaçadetDataGridViewTextBoxColumn.DataPropertyName = "İlaç_adet";
            this.ilaçadetDataGridViewTextBoxColumn.HeaderText = "ADET";
            this.ilaçadetDataGridViewTextBoxColumn.Name = "ilaçadetDataGridViewTextBoxColumn";
            // 
            // ilaçfiyatDataGridViewTextBoxColumn
            // 
            this.ilaçfiyatDataGridViewTextBoxColumn.DataPropertyName = "İlaç_fiyat";
            this.ilaçfiyatDataGridViewTextBoxColumn.HeaderText = "FİYAT";
            this.ilaçfiyatDataGridViewTextBoxColumn.Name = "ilaçfiyatDataGridViewTextBoxColumn";
            // 
            // ilaçekleBindingSource
            // 
            this.ilaçekleBindingSource.DataMember = "İlaç_ekle";
            this.ilaçekleBindingSource.DataSource = this.eczane_1DataSet2;
            // 
            // eczane_1DataSet2
            // 
            this.eczane_1DataSet2.DataSetName = "Eczane_1DataSet2";
            this.eczane_1DataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(53, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Hasta T.C no:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(123, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "İlaç:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(120, 169);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "Doz:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(113, 224);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 17);
            this.label4.TabIndex = 4;
            this.label4.Text = "Fiyat:";
            // 
            // hastatc_txt
            // 
            this.hastatc_txt.Location = new System.Drawing.Point(167, 101);
            this.hastatc_txt.Name = "hastatc_txt";
            this.hastatc_txt.Size = new System.Drawing.Size(100, 20);
            this.hastatc_txt.TabIndex = 5;
            this.hastatc_txt.TextChanged += new System.EventHandler(this.hastatc_txt_TextChanged);
            // 
            // ilaç_txt
            // 
            this.ilaç_txt.Location = new System.Drawing.Point(167, 136);
            this.ilaç_txt.Name = "ilaç_txt";
            this.ilaç_txt.Size = new System.Drawing.Size(100, 20);
            this.ilaç_txt.TabIndex = 6;
            // 
            // doz_txt
            // 
            this.doz_txt.Location = new System.Drawing.Point(167, 169);
            this.doz_txt.Name = "doz_txt";
            this.doz_txt.Size = new System.Drawing.Size(100, 20);
            this.doz_txt.TabIndex = 7;
            // 
            // fiyat_txt
            // 
            this.fiyat_txt.Location = new System.Drawing.Point(167, 224);
            this.fiyat_txt.Name = "fiyat_txt";
            this.fiyat_txt.Size = new System.Drawing.Size(100, 20);
            this.fiyat_txt.TabIndex = 8;
            this.fiyat_txt.TextChanged += new System.EventHandler(this.fiyat_txt_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(190, 250);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(77, 27);
            this.button1.TabIndex = 9;
            this.button1.Text = "Kaydet";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(344, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 17);
            this.label5.TabIndex = 10;
            this.label5.Text = "İlaç ara:";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(417, 31);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(100, 20);
            this.textBox5.TabIndex = 11;
            this.textBox5.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // İlaç_ekleTableAdapter
            // 
            this.İlaç_ekleTableAdapter.ClearBeforeFill = true;
            // 
            // adet_txt
            // 
            this.adet_txt.Location = new System.Drawing.Point(167, 195);
            this.adet_txt.Name = "adet_txt";
            this.adet_txt.Size = new System.Drawing.Size(100, 20);
            this.adet_txt.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(113, 195);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 17);
            this.label6.TabIndex = 12;
            this.label6.Text = "Adet:";
            // 
            // İlaçToplam_txt
            // 
            this.İlaçToplam_txt.FormattingEnabled = true;
            this.İlaçToplam_txt.Items.AddRange(new object[] {
            "İlaç:"});
            this.İlaçToplam_txt.Location = new System.Drawing.Point(12, 343);
            this.İlaçToplam_txt.Name = "İlaçToplam_txt";
            this.İlaçToplam_txt.Size = new System.Drawing.Size(91, 95);
            this.İlaçToplam_txt.TabIndex = 14;
            // 
            // fiyatToplam_txt
            // 
            this.fiyatToplam_txt.FormattingEnabled = true;
            this.fiyatToplam_txt.Items.AddRange(new object[] {
            "Fİyat:"});
            this.fiyatToplam_txt.Location = new System.Drawing.Point(109, 343);
            this.fiyatToplam_txt.Name = "fiyatToplam_txt";
            this.fiyatToplam_txt.Size = new System.Drawing.Size(43, 95);
            this.fiyatToplam_txt.TabIndex = 15;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.fiyatToplam_txt);
            this.Controls.Add(this.İlaçToplam_txt);
            this.Controls.Add(this.adet_txt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.fiyat_txt);
            this.Controls.Add(this.doz_txt);
            this.Controls.Add(this.ilaç_txt);
            this.Controls.Add(this.hastatc_txt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form5";
            this.Text = "Form5";
            this.Load += new System.EventHandler(this.Form5_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ilaçekleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczane_1DataSet2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox hastatc_txt;
        private System.Windows.Forms.TextBox ilaç_txt;
        private System.Windows.Forms.TextBox doz_txt;
        private System.Windows.Forms.TextBox fiyat_txt;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox5;
        private Eczane_1DataSet2 eczane_1DataSet2;
        private System.Windows.Forms.BindingSource ilaçekleBindingSource;
        private Eczane_1DataSet2TableAdapters.İlaç_ekleTableAdapter İlaç_ekleTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçdozDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçadetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçfiyatDataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox adet_txt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ListBox İlaçToplam_txt;
        private System.Windows.Forms.ListBox fiyatToplam_txt;
    }
}