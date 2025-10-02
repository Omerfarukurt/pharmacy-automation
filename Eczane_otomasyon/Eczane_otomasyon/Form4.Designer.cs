namespace Eczane_otomasyon
{
    partial class Form4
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
            this.label1 = new System.Windows.Forms.Label();
            this.ilaç_txt = new System.Windows.Forms.TextBox();
            this.doz_txt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.adet_txt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.fiyat_txt = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.eczane_1DataSet2 = new Eczane_otomasyon.Eczane_1DataSet2();
            this.ilaçekleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.İlaç_ekleTableAdapter = new Eczane_otomasyon.Eczane_1DataSet2TableAdapters.İlaç_ekleTableAdapter();
            this.ilaçIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ilaçadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ilaçdozDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ilaçadetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ilaçfiyatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczane_1DataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ilaçekleBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(17, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "İlaç ismi:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // ilaç_txt
            // 
            this.ilaç_txt.Location = new System.Drawing.Point(110, 122);
            this.ilaç_txt.Name = "ilaç_txt";
            this.ilaç_txt.Size = new System.Drawing.Size(120, 20);
            this.ilaç_txt.TabIndex = 2;
            // 
            // doz_txt
            // 
            this.doz_txt.Location = new System.Drawing.Point(110, 164);
            this.doz_txt.Name = "doz_txt";
            this.doz_txt.Size = new System.Drawing.Size(120, 20);
            this.doz_txt.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(48, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Doz:";
            // 
            // adet_txt
            // 
            this.adet_txt.Location = new System.Drawing.Point(110, 204);
            this.adet_txt.Name = "adet_txt";
            this.adet_txt.Size = new System.Drawing.Size(120, 20);
            this.adet_txt.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(46, 192);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "Adet:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(17, 296);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "Ekle";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(98, 296);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 8;
            this.button2.Text = "Sil";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(168, 296);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 9;
            this.button3.Text = "Temizle";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(51, 337);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(167, 32);
            this.button4.TabIndex = 10;
            this.button4.Text = "İlaçları listele";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.Crimson;
            this.label4.Location = new System.Drawing.Point(25, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(188, 39);
            this.label4.TabIndex = 11;
            this.label4.Text = "İlaç bilgileri";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FloralWhite;
            this.panel1.Controls.Add(this.fiyat_txt);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(268, 426);
            this.panel1.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(43, 225);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 18);
            this.label5.TabIndex = 12;
            this.label5.Text = "Fiyat:";
            // 
            // fiyat_txt
            // 
            this.fiyat_txt.Location = new System.Drawing.Point(98, 226);
            this.fiyat_txt.Name = "fiyat_txt";
            this.fiyat_txt.Size = new System.Drawing.Size(120, 20);
            this.fiyat_txt.TabIndex = 13;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ilaçIDDataGridViewTextBoxColumn,
            this.ilaçadDataGridViewTextBoxColumn,
            this.ilaçdozDataGridViewTextBoxColumn,
            this.ilaçadetDataGridViewTextBoxColumn,
            this.ilaçfiyatDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.ilaçekleBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(286, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(511, 426);
            this.dataGridView1.TabIndex = 13;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick_1);
            // 
            // eczane_1DataSet2
            // 
            this.eczane_1DataSet2.DataSetName = "Eczane_1DataSet2";
            this.eczane_1DataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ilaçekleBindingSource
            // 
            this.ilaçekleBindingSource.DataMember = "İlaç_ekle";
            this.ilaçekleBindingSource.DataSource = this.eczane_1DataSet2;
            // 
            // İlaç_ekleTableAdapter
            // 
            this.İlaç_ekleTableAdapter.ClearBeforeFill = true;
            // 
            // ilaçIDDataGridViewTextBoxColumn
            // 
            this.ilaçIDDataGridViewTextBoxColumn.DataPropertyName = "İlaç_ID";
            this.ilaçIDDataGridViewTextBoxColumn.HeaderText = "İlaç_ID";
            this.ilaçIDDataGridViewTextBoxColumn.Name = "ilaçIDDataGridViewTextBoxColumn";
            this.ilaçIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // ilaçadDataGridViewTextBoxColumn
            // 
            this.ilaçadDataGridViewTextBoxColumn.DataPropertyName = "İlaç_ad";
            this.ilaçadDataGridViewTextBoxColumn.HeaderText = "İlaç_ad";
            this.ilaçadDataGridViewTextBoxColumn.Name = "ilaçadDataGridViewTextBoxColumn";
            // 
            // ilaçdozDataGridViewTextBoxColumn
            // 
            this.ilaçdozDataGridViewTextBoxColumn.DataPropertyName = "İlaç_doz";
            this.ilaçdozDataGridViewTextBoxColumn.HeaderText = "İlaç_doz";
            this.ilaçdozDataGridViewTextBoxColumn.Name = "ilaçdozDataGridViewTextBoxColumn";
            // 
            // ilaçadetDataGridViewTextBoxColumn
            // 
            this.ilaçadetDataGridViewTextBoxColumn.DataPropertyName = "İlaç_adet";
            this.ilaçadetDataGridViewTextBoxColumn.HeaderText = "İlaç_adet";
            this.ilaçadetDataGridViewTextBoxColumn.Name = "ilaçadetDataGridViewTextBoxColumn";
            // 
            // ilaçfiyatDataGridViewTextBoxColumn
            // 
            this.ilaçfiyatDataGridViewTextBoxColumn.DataPropertyName = "İlaç_fiyat";
            this.ilaçfiyatDataGridViewTextBoxColumn.HeaderText = "İlaç_fiyat";
            this.ilaçfiyatDataGridViewTextBoxColumn.Name = "ilaçfiyatDataGridViewTextBoxColumn";
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.adet_txt);
            this.Controls.Add(this.doz_txt);
            this.Controls.Add(this.ilaç_txt);
            this.Controls.Add(this.panel1);
            this.Name = "Form4";
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczane_1DataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ilaçekleBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox ilaç_txt;
        private System.Windows.Forms.TextBox doz_txt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox adet_txt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox fiyat_txt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView1;
        private Eczane_1DataSet2 eczane_1DataSet2;
        private System.Windows.Forms.BindingSource ilaçekleBindingSource;
        private Eczane_1DataSet2TableAdapters.İlaç_ekleTableAdapter İlaç_ekleTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçdozDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçadetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ilaçfiyatDataGridViewTextBoxColumn;
    }
}