namespace Personel_Kayit_Uygulamasi
{
    partial class FrmAna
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAna));
            this.grpPersonel = new System.Windows.Forms.GroupBox();
            this.txtMaas = new System.Windows.Forms.MaskedTextBox();
            this.lblMeslek = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblMaas = new System.Windows.Forms.Label();
            this.lblSehir = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.rdBekar = new System.Windows.Forms.RadioButton();
            this.rdEvli = new System.Windows.Forms.RadioButton();
            this.cmbSehir = new System.Windows.Forms.ComboBox();
            this.txtMeslek = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.btnGrafikler = new System.Windows.Forms.Button();
            this.btnistatistik = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnGüncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.grpVeriler = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.personelidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.personeladDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.personelsoyadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.personelsehirDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.personelmaasDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.personeldurumDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.personelmeslekDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblPersonelBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.personelVeriTabaniDataSet = new Personel_Kayit_Uygulamasi.PersonelVeriTabaniDataSet();
            this.tbl_PersonelTableAdapter = new Personel_Kayit_Uygulamasi.PersonelVeriTabaniDataSetTableAdapters.Tbl_PersonelTableAdapter();
            this.grpPersonel.SuspendLayout();
            this.grpVeriler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPersonelBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.personelVeriTabaniDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // grpPersonel
            // 
            this.grpPersonel.Controls.Add(this.btnGüncelle);
            this.grpPersonel.Controls.Add(this.txtMaas);
            this.grpPersonel.Controls.Add(this.btnSil);
            this.grpPersonel.Controls.Add(this.lblMeslek);
            this.grpPersonel.Controls.Add(this.btnKaydet);
            this.grpPersonel.Controls.Add(this.btnTemizle);
            this.grpPersonel.Controls.Add(this.lblDurum);
            this.grpPersonel.Controls.Add(this.lblMaas);
            this.grpPersonel.Controls.Add(this.lblSehir);
            this.grpPersonel.Controls.Add(this.lblSoyad);
            this.grpPersonel.Controls.Add(this.lblAd);
            this.grpPersonel.Controls.Add(this.rdBekar);
            this.grpPersonel.Controls.Add(this.rdEvli);
            this.grpPersonel.Controls.Add(this.cmbSehir);
            this.grpPersonel.Controls.Add(this.txtMeslek);
            this.grpPersonel.Controls.Add(this.txtSoyad);
            this.grpPersonel.Controls.Add(this.txtAd);
            this.grpPersonel.Font = new System.Drawing.Font("Microsoft YaHei", 11.78182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpPersonel.Location = new System.Drawing.Point(12, 12);
            this.grpPersonel.Name = "grpPersonel";
            this.grpPersonel.Size = new System.Drawing.Size(995, 306);
            this.grpPersonel.TabIndex = 0;
            this.grpPersonel.TabStop = false;
            this.grpPersonel.Text = "Personel Bilgileri";
            // 
            // txtMaas
            // 
            this.txtMaas.Location = new System.Drawing.Point(212, 156);
            this.txtMaas.Mask = "0000";
            this.txtMaas.Name = "txtMaas";
            this.txtMaas.Size = new System.Drawing.Size(440, 31);
            this.txtMaas.TabIndex = 3;
            this.txtMaas.ValidatingType = typeof(int);
            // 
            // lblMeslek
            // 
            this.lblMeslek.AutoSize = true;
            this.lblMeslek.Location = new System.Drawing.Point(6, 227);
            this.lblMeslek.Name = "lblMeslek";
            this.lblMeslek.Size = new System.Drawing.Size(173, 25);
            this.lblMeslek.TabIndex = 7;
            this.lblMeslek.Text = "Personel Meslek: ";
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(6, 193);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(171, 25);
            this.lblDurum.TabIndex = 7;
            this.lblDurum.Text = "Personel Durum: ";
            // 
            // lblMaas
            // 
            this.lblMaas.AutoSize = true;
            this.lblMaas.Location = new System.Drawing.Point(6, 156);
            this.lblMaas.Name = "lblMaas";
            this.lblMaas.Size = new System.Drawing.Size(152, 25);
            this.lblMaas.TabIndex = 7;
            this.lblMaas.Text = "Personel Maaş:";
            // 
            // lblSehir
            // 
            this.lblSehir.AutoSize = true;
            this.lblSehir.Location = new System.Drawing.Point(6, 118);
            this.lblSehir.Name = "lblSehir";
            this.lblSehir.Size = new System.Drawing.Size(154, 25);
            this.lblSehir.TabIndex = 7;
            this.lblSehir.Text = "Personel Şehir: ";
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(6, 81);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(164, 25);
            this.lblSoyad.TabIndex = 7;
            this.lblSoyad.Text = "Personel Soyad: ";
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(6, 44);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(133, 25);
            this.lblAd.TabIndex = 7;
            this.lblAd.Text = "Personel Ad: ";
            // 
            // rdBekar
            // 
            this.rdBekar.AutoSize = true;
            this.rdBekar.Location = new System.Drawing.Point(275, 193);
            this.rdBekar.Name = "rdBekar";
            this.rdBekar.Size = new System.Drawing.Size(81, 29);
            this.rdBekar.TabIndex = 5;
            this.rdBekar.TabStop = true;
            this.rdBekar.Text = "Bekar";
            this.rdBekar.UseVisualStyleBackColor = true;
            // 
            // rdEvli
            // 
            this.rdEvli.AutoSize = true;
            this.rdEvli.Location = new System.Drawing.Point(212, 193);
            this.rdEvli.Name = "rdEvli";
            this.rdEvli.Size = new System.Drawing.Size(60, 29);
            this.rdEvli.TabIndex = 4;
            this.rdEvli.TabStop = true;
            this.rdEvli.Text = "Evli";
            this.rdEvli.UseVisualStyleBackColor = true;
            // 
            // cmbSehir
            // 
            this.cmbSehir.FormattingEnabled = true;
            this.cmbSehir.Location = new System.Drawing.Point(212, 118);
            this.cmbSehir.Name = "cmbSehir";
            this.cmbSehir.Size = new System.Drawing.Size(440, 32);
            this.cmbSehir.TabIndex = 2;
            // 
            // txtMeslek
            // 
            this.txtMeslek.Location = new System.Drawing.Point(212, 227);
            this.txtMeslek.Name = "txtMeslek";
            this.txtMeslek.Size = new System.Drawing.Size(440, 31);
            this.txtMeslek.TabIndex = 6;
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(212, 81);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(440, 31);
            this.txtSoyad.TabIndex = 1;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(212, 44);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(440, 31);
            this.txtAd.TabIndex = 0;
            // 
            // btnGrafikler
            // 
            this.btnGrafikler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrafikler.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.818182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGrafikler.Location = new System.Drawing.Point(644, 26);
            this.btnGrafikler.Name = "btnGrafikler";
            this.btnGrafikler.Size = new System.Drawing.Size(117, 33);
            this.btnGrafikler.TabIndex = 6;
            this.btnGrafikler.Text = "Grafikler";
            this.btnGrafikler.UseVisualStyleBackColor = true;
            this.btnGrafikler.Click += new System.EventHandler(this.btnGrafikler_Click);
            // 
            // btnistatistik
            // 
            this.btnistatistik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnistatistik.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.818182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnistatistik.Location = new System.Drawing.Point(767, 26);
            this.btnistatistik.Name = "btnistatistik";
            this.btnistatistik.Size = new System.Drawing.Size(121, 33);
            this.btnistatistik.TabIndex = 5;
            this.btnistatistik.Text = " İstatistik";
            this.btnistatistik.UseVisualStyleBackColor = true;
            this.btnistatistik.Click += new System.EventHandler(this.btnistatistik_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.818182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTemizle.Location = new System.Drawing.Point(841, 138);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(107, 35);
            this.btnTemizle.TabIndex = 1;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnGüncelle
            // 
            this.btnGüncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGüncelle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.818182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGüncelle.Location = new System.Drawing.Point(740, 140);
            this.btnGüncelle.Name = "btnGüncelle";
            this.btnGüncelle.Size = new System.Drawing.Size(95, 33);
            this.btnGüncelle.TabIndex = 4;
            this.btnGüncelle.Text = "Güncelle";
            this.btnGüncelle.UseVisualStyleBackColor = true;
            this.btnGüncelle.Click += new System.EventHandler(this.btnGüncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.818182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(841, 101);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(107, 33);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.818182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(740, 101);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(95, 33);
            this.btnKaydet.TabIndex = 2;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnListele
            // 
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnListele.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.818182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnListele.Location = new System.Drawing.Point(894, 26);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(95, 33);
            this.btnListele.TabIndex = 0;
            this.btnListele.Text = "Yenile";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // grpVeriler
            // 
            this.grpVeriler.Controls.Add(this.btnGrafikler);
            this.grpVeriler.Controls.Add(this.dataGridView1);
            this.grpVeriler.Controls.Add(this.btnistatistik);
            this.grpVeriler.Controls.Add(this.btnListele);
            this.grpVeriler.Font = new System.Drawing.Font("Microsoft YaHei", 9.818182F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpVeriler.Location = new System.Drawing.Point(12, 324);
            this.grpVeriler.Name = "grpVeriler";
            this.grpVeriler.Size = new System.Drawing.Size(995, 337);
            this.grpVeriler.TabIndex = 2;
            this.grpVeriler.TabStop = false;
            this.grpVeriler.Text = "Veriler";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.personelidDataGridViewTextBoxColumn,
            this.personeladDataGridViewTextBoxColumn,
            this.personelsoyadDataGridViewTextBoxColumn,
            this.personelsehirDataGridViewTextBoxColumn,
            this.personelmaasDataGridViewTextBoxColumn,
            this.personeldurumDataGridViewCheckBoxColumn,
            this.personelmeslekDataGridViewTextBoxColumn});
            this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.dataGridView1.DataSource = this.tblPersonelBindingSource;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.ControlDarkDark;
            this.dataGridView1.Location = new System.Drawing.Point(3, 65);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 47;
            this.dataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(986, 269);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // personelidDataGridViewTextBoxColumn
            // 
            this.personelidDataGridViewTextBoxColumn.DataPropertyName = "personel_id";
            this.personelidDataGridViewTextBoxColumn.HeaderText = "personel_id";
            this.personelidDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.personelidDataGridViewTextBoxColumn.Name = "personelidDataGridViewTextBoxColumn";
            this.personelidDataGridViewTextBoxColumn.ReadOnly = true;
            this.personelidDataGridViewTextBoxColumn.Width = 123;
            // 
            // personeladDataGridViewTextBoxColumn
            // 
            this.personeladDataGridViewTextBoxColumn.DataPropertyName = "personel_ad";
            this.personeladDataGridViewTextBoxColumn.HeaderText = "personel_ad";
            this.personeladDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.personeladDataGridViewTextBoxColumn.Name = "personeladDataGridViewTextBoxColumn";
            this.personeladDataGridViewTextBoxColumn.ReadOnly = true;
            this.personeladDataGridViewTextBoxColumn.Width = 127;
            // 
            // personelsoyadDataGridViewTextBoxColumn
            // 
            this.personelsoyadDataGridViewTextBoxColumn.DataPropertyName = "personel_soyad";
            this.personelsoyadDataGridViewTextBoxColumn.HeaderText = "personel_soyad";
            this.personelsoyadDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.personelsoyadDataGridViewTextBoxColumn.Name = "personelsoyadDataGridViewTextBoxColumn";
            this.personelsoyadDataGridViewTextBoxColumn.ReadOnly = true;
            this.personelsoyadDataGridViewTextBoxColumn.Width = 152;
            // 
            // personelsehirDataGridViewTextBoxColumn
            // 
            this.personelsehirDataGridViewTextBoxColumn.DataPropertyName = "personel_sehir";
            this.personelsehirDataGridViewTextBoxColumn.HeaderText = "personel_sehir";
            this.personelsehirDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.personelsehirDataGridViewTextBoxColumn.Name = "personelsehirDataGridViewTextBoxColumn";
            this.personelsehirDataGridViewTextBoxColumn.ReadOnly = true;
            this.personelsehirDataGridViewTextBoxColumn.Width = 144;
            // 
            // personelmaasDataGridViewTextBoxColumn
            // 
            this.personelmaasDataGridViewTextBoxColumn.DataPropertyName = "personel_maas";
            this.personelmaasDataGridViewTextBoxColumn.HeaderText = "personel_maas";
            this.personelmaasDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.personelmaasDataGridViewTextBoxColumn.Name = "personelmaasDataGridViewTextBoxColumn";
            this.personelmaasDataGridViewTextBoxColumn.ReadOnly = true;
            this.personelmaasDataGridViewTextBoxColumn.Width = 146;
            // 
            // personeldurumDataGridViewCheckBoxColumn
            // 
            this.personeldurumDataGridViewCheckBoxColumn.DataPropertyName = "personel_durum";
            this.personeldurumDataGridViewCheckBoxColumn.HeaderText = "personel_durum";
            this.personeldurumDataGridViewCheckBoxColumn.MinimumWidth = 6;
            this.personeldurumDataGridViewCheckBoxColumn.Name = "personeldurumDataGridViewCheckBoxColumn";
            this.personeldurumDataGridViewCheckBoxColumn.ReadOnly = true;
            this.personeldurumDataGridViewCheckBoxColumn.Width = 134;
            // 
            // personelmeslekDataGridViewTextBoxColumn
            // 
            this.personelmeslekDataGridViewTextBoxColumn.DataPropertyName = "personel_meslek";
            this.personelmeslekDataGridViewTextBoxColumn.HeaderText = "personel_meslek";
            this.personelmeslekDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.personelmeslekDataGridViewTextBoxColumn.Name = "personelmeslekDataGridViewTextBoxColumn";
            this.personelmeslekDataGridViewTextBoxColumn.ReadOnly = true;
            this.personelmeslekDataGridViewTextBoxColumn.Width = 160;
            // 
            // tblPersonelBindingSource
            // 
            this.tblPersonelBindingSource.DataMember = "Tbl_Personel";
            this.tblPersonelBindingSource.DataSource = this.personelVeriTabaniDataSet;
            // 
            // personelVeriTabaniDataSet
            // 
            this.personelVeriTabaniDataSet.DataSetName = "PersonelVeriTabaniDataSet";
            this.personelVeriTabaniDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tbl_PersonelTableAdapter
            // 
            this.tbl_PersonelTableAdapter.ClearBeforeFill = true;
            // 
            // FrmAna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1019, 673);
            this.Controls.Add(this.grpVeriler);
            this.Controls.Add(this.grpPersonel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FrmAna";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Personel Kayıt Sistemi";
            this.grpPersonel.ResumeLayout(false);
            this.grpPersonel.PerformLayout();
            this.grpVeriler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPersonelBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.personelVeriTabaniDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPersonel;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.RadioButton rdBekar;
        private System.Windows.Forms.RadioButton rdEvli;
        private System.Windows.Forms.ComboBox cmbSehir;
        private System.Windows.Forms.TextBox txtMeslek;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblMeslek;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblSehir;
        private System.Windows.Forms.Button btnGrafikler;
        private System.Windows.Forms.Button btnistatistik;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnGüncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.GroupBox grpVeriler;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.MaskedTextBox txtMaas;
        private System.Windows.Forms.Label lblMaas;
        private PersonelVeriTabaniDataSet personelVeriTabaniDataSet;
        private System.Windows.Forms.BindingSource tblPersonelBindingSource;
        private PersonelVeriTabaniDataSetTableAdapters.Tbl_PersonelTableAdapter tbl_PersonelTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn personelidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn personeladDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn personelsoyadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn personelsehirDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn personelmaasDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn personeldurumDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn personelmeslekDataGridViewTextBoxColumn;
    }
}

