namespace KalpRiskAI
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnVeriYukle = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label14 = new System.Windows.Forms.Label();
            this.cmbEKG = new System.Windows.Forms.ComboBox();
            this.chkAclikSekeri = new System.Windows.Forms.CheckBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbEforEgimi = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbTalyum = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbDamarSayisi = new System.Windows.Forms.ComboBox();
            this.chkAlkol = new System.Windows.Forms.CheckBox();
            this.txtEKGCokmesi = new System.Windows.Forms.TextBox();
            this.chkSigara = new System.Windows.Forms.CheckBox();
            this.chkEgzersizAgri = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbAgriTipi = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbCinsiyet = new System.Windows.Forms.ComboBox();
            this.txtNabiz = new System.Windows.Forms.TextBox();
            this.txtKolesterol = new System.Windows.Forms.TextBox();
            this.txtTansiyon = new System.Windows.Forms.TextBox();
            this.txtYas = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEgitVeAnaliz = new System.Windows.Forms.Button();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnEgitim = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            this.lblRiskYuzde = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtRapor = new System.Windows.Forms.RichTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtOneriler = new System.Windows.Forms.RichTextBox();
            this.prgRisk = new System.Windows.Forms.ProgressBar();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.tmrAnimasyon = new System.Windows.Forms.Timer(this.components);
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnVeriYukle
            // 
            this.btnVeriYukle.BackColor = System.Drawing.Color.LightBlue;
            this.btnVeriYukle.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnVeriYukle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnVeriYukle.Location = new System.Drawing.Point(0, 0);
            this.btnVeriYukle.Name = "btnVeriYukle";
            this.btnVeriYukle.Size = new System.Drawing.Size(300, 57);
            this.btnVeriYukle.TabIndex = 1;
            this.btnVeriYukle.Text = "Veri Setini Yükle (.csv)";
            this.btnVeriYukle.UseVisualStyleBackColor = false;
            this.btnVeriYukle.Click += new System.EventHandler(this.btnVeriYukle_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.cmbEKG);
            this.groupBox1.Controls.Add(this.chkAclikSekeri);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.cmbEforEgimi);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.cmbTalyum);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.cmbDamarSayisi);
            this.groupBox1.Controls.Add(this.chkAlkol);
            this.groupBox1.Controls.Add(this.txtEKGCokmesi);
            this.groupBox1.Controls.Add(this.chkSigara);
            this.groupBox1.Controls.Add(this.chkEgzersizAgri);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cmbAgriTipi);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cmbCinsiyet);
            this.groupBox1.Controls.Add(this.txtNabiz);
            this.groupBox1.Controls.Add(this.txtKolesterol);
            this.groupBox1.Controls.Add(this.txtTansiyon);
            this.groupBox1.Controls.Add(this.txtYas);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBox1.Location = new System.Drawing.Point(331, 74);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(283, 526);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hasta Bilgileri";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(12, 396);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(106, 20);
            this.label14.TabIndex = 25;
            this.label14.Text = "Dinlenme EKG:";
            // 
            // cmbEKG
            // 
            this.cmbEKG.FormattingEnabled = true;
            this.cmbEKG.Items.AddRange(new object[] {
            "1. Normal",
            "2. ST-T Dalga Anomalisi",
            "3. Sol Ventrikül Hipertrofisi"});
            this.cmbEKG.Location = new System.Drawing.Point(154, 388);
            this.cmbEKG.Name = "cmbEKG";
            this.cmbEKG.Size = new System.Drawing.Size(121, 28);
            this.cmbEKG.TabIndex = 10;
            // 
            // chkAclikSekeri
            // 
            this.chkAclikSekeri.AutoSize = true;
            this.chkAclikSekeri.Location = new System.Drawing.Point(15, 502);
            this.chkAclikSekeri.Name = "chkAclikSekeri";
            this.chkAclikSekeri.Size = new System.Drawing.Size(222, 24);
            this.chkAclikSekeri.TabIndex = 14;
            this.chkAclikSekeri.Text = "Açlık Şekeri > 120 mg/dl mi?";
            this.chkAclikSekeri.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(12, 358);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(81, 20);
            this.label13.TabIndex = 22;
            this.label13.Text = "Efor Eğimi:";
            // 
            // cmbEforEgimi
            // 
            this.cmbEforEgimi.FormattingEnabled = true;
            this.cmbEforEgimi.Items.AddRange(new object[] {
            "1. Yokuş Yukarı",
            "2. Düz",
            "3. Yokuş Aşağı"});
            this.cmbEforEgimi.Location = new System.Drawing.Point(153, 350);
            this.cmbEforEgimi.Name = "cmbEforEgimi";
            this.cmbEforEgimi.Size = new System.Drawing.Size(121, 28);
            this.cmbEforEgimi.TabIndex = 9;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(11, 313);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(134, 20);
            this.label12.TabIndex = 20;
            this.label12.Text = "Talyum Testi (Thal):";
            // 
            // cmbTalyum
            // 
            this.cmbTalyum.FormattingEnabled = true;
            this.cmbTalyum.Items.AddRange(new object[] {
            "1. Bilinmiyor/Yok",
            "2. Sabit Kusur",
            "3. Normal",
            "4. Tersine Çevrilebilir Kusur"});
            this.cmbTalyum.Location = new System.Drawing.Point(152, 305);
            this.cmbTalyum.Name = "cmbTalyum";
            this.cmbTalyum.Size = new System.Drawing.Size(121, 28);
            this.cmbTalyum.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(11, 273);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(137, 20);
            this.label11.TabIndex = 18;
            this.label11.Text = "Tıkalı Damar Sayısı:";
            // 
            // cmbDamarSayisi
            // 
            this.cmbDamarSayisi.FormattingEnabled = true;
            this.cmbDamarSayisi.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4"});
            this.cmbDamarSayisi.Location = new System.Drawing.Point(152, 265);
            this.cmbDamarSayisi.Name = "cmbDamarSayisi";
            this.cmbDamarSayisi.Size = new System.Drawing.Size(121, 28);
            this.cmbDamarSayisi.TabIndex = 7;
            // 
            // chkAlkol
            // 
            this.chkAlkol.AutoSize = true;
            this.chkAlkol.Location = new System.Drawing.Point(15, 472);
            this.chkAlkol.Name = "chkAlkol";
            this.chkAlkol.Size = new System.Drawing.Size(204, 24);
            this.chkAlkol.TabIndex = 13;
            this.chkAlkol.Text = "Alkol Kullanıyor musunuz?";
            this.chkAlkol.UseVisualStyleBackColor = true;
            // 
            // txtEKGCokmesi
            // 
            this.txtEKGCokmesi.Location = new System.Drawing.Point(152, 152);
            this.txtEKGCokmesi.Name = "txtEKGCokmesi";
            this.txtEKGCokmesi.Size = new System.Drawing.Size(100, 27);
            this.txtEKGCokmesi.TabIndex = 4;
            // 
            // chkSigara
            // 
            this.chkSigara.AutoSize = true;
            this.chkSigara.Location = new System.Drawing.Point(15, 449);
            this.chkSigara.Name = "chkSigara";
            this.chkSigara.Size = new System.Drawing.Size(212, 24);
            this.chkSigara.TabIndex = 12;
            this.chkSigara.Text = "Sigara Kullanıyor musunuz?";
            this.chkSigara.UseVisualStyleBackColor = true;
            // 
            // chkEgzersizAgri
            // 
            this.chkEgzersizAgri.AutoSize = true;
            this.chkEgzersizAgri.Location = new System.Drawing.Point(15, 419);
            this.chkEgzersizAgri.Name = "chkEgzersizAgri";
            this.chkEgzersizAgri.Size = new System.Drawing.Size(252, 24);
            this.chkEgzersizAgri.TabIndex = 11;
            this.chkEgzersizAgri.Text = "Egzersiz Yapınca Ağrı Oluyor mu?";
            this.chkEgzersizAgri.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(13, 162);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 17);
            this.label7.TabIndex = 12;
            this.label7.Text = "EKG Çökmesi";
            // 
            // cmbAgriTipi
            // 
            this.cmbAgriTipi.FormattingEnabled = true;
            this.cmbAgriTipi.Items.AddRange(new object[] {
            "1. Tipik Anjina",
            "2. Atipik Anjina",
            "3. Anjinal Olmayan Ağrı",
            "4. Asemptomatik"});
            this.cmbAgriTipi.Location = new System.Drawing.Point(152, 225);
            this.cmbAgriTipi.Name = "cmbAgriTipi";
            this.cmbAgriTipi.Size = new System.Drawing.Size(120, 28);
            this.cmbAgriTipi.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(14, 236);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 17);
            this.label6.TabIndex = 10;
            this.label6.Text = "Ağrı Tipi:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(12, 200);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 17);
            this.label5.TabIndex = 9;
            this.label5.Text = "Cinsiyet:";
            // 
            // cmbCinsiyet
            // 
            this.cmbCinsiyet.FormattingEnabled = true;
            this.cmbCinsiyet.Items.AddRange(new object[] {
            "Kadın",
            "Erkek"});
            this.cmbCinsiyet.Location = new System.Drawing.Point(152, 189);
            this.cmbCinsiyet.Name = "cmbCinsiyet";
            this.cmbCinsiyet.Size = new System.Drawing.Size(120, 28);
            this.cmbCinsiyet.TabIndex = 5;
            // 
            // txtNabiz
            // 
            this.txtNabiz.Location = new System.Drawing.Point(154, 119);
            this.txtNabiz.Name = "txtNabiz";
            this.txtNabiz.Size = new System.Drawing.Size(100, 27);
            this.txtNabiz.TabIndex = 3;
            // 
            // txtKolesterol
            // 
            this.txtKolesterol.Location = new System.Drawing.Point(153, 86);
            this.txtKolesterol.Name = "txtKolesterol";
            this.txtKolesterol.Size = new System.Drawing.Size(100, 27);
            this.txtKolesterol.TabIndex = 2;
            // 
            // txtTansiyon
            // 
            this.txtTansiyon.Location = new System.Drawing.Point(153, 53);
            this.txtTansiyon.Name = "txtTansiyon";
            this.txtTansiyon.Size = new System.Drawing.Size(100, 27);
            this.txtTansiyon.TabIndex = 1;
            // 
            // txtYas
            // 
            this.txtYas.Location = new System.Drawing.Point(154, 18);
            this.txtYas.Name = "txtYas";
            this.txtYas.Size = new System.Drawing.Size(100, 27);
            this.txtYas.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(12, 129);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Nabız:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(12, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Kolesterol:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(13, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tansiyon:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(13, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Yaş:";
            // 
            // btnEgitVeAnaliz
            // 
            this.btnEgitVeAnaliz.BackColor = System.Drawing.Color.DarkBlue;
            this.btnEgitVeAnaliz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEgitVeAnaliz.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEgitVeAnaliz.ForeColor = System.Drawing.Color.White;
            this.btnEgitVeAnaliz.Location = new System.Drawing.Point(320, 602);
            this.btnEgitVeAnaliz.Name = "btnEgitVeAnaliz";
            this.btnEgitVeAnaliz.Size = new System.Drawing.Size(280, 50);
            this.btnEgitVeAnaliz.TabIndex = 3;
            this.btnEgitVeAnaliz.Text = "⚡ RİSK ANALİZİ BAŞLAT";
            this.btnEgitVeAnaliz.UseVisualStyleBackColor = false;
            this.btnEgitVeAnaliz.Click += new System.EventHandler(this.btnRiskAnalizi_Click);
            // 
            // lblSonuc
            // 
            this.lblSonuc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSonuc.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSonuc.Location = new System.Drawing.Point(632, 97);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new System.Drawing.Size(450, 44);
            this.lblSonuc.TabIndex = 5;
            this.lblSonuc.Text = "Sonuç Bekleniyor...";
            this.lblSonuc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.label8);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1082, 68);
            this.panel1.TabIndex = 6;
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(0, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(1082, 68);
            this.label8.TabIndex = 0;
            this.label8.Text = "KALP RİSK ANALİZ VE KARAR DESTEK SİSTEMİ";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.btnEgitim);
            this.panel2.Controls.Add(this.btnVeriYukle);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 68);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(300, 664);
            this.panel2.TabIndex = 7;
            // 
            // btnEgitim
            // 
            this.btnEgitim.BackColor = System.Drawing.Color.Gold;
            this.btnEgitim.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.btnEgitim.Location = new System.Drawing.Point(3, 59);
            this.btnEgitim.Name = "btnEgitim";
            this.btnEgitim.Size = new System.Drawing.Size(300, 57);
            this.btnEgitim.TabIndex = 3;
            this.btnEgitim.Text = "MODELİ EĞİT";
            this.btnEgitim.UseVisualStyleBackColor = false;
            this.btnEgitim.Click += new System.EventHandler(this.btnModelEgit_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 115);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(300, 546);
            this.dataGridView1.TabIndex = 2;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.formsPlot1);
            this.panel3.Controls.Add(this.lblRiskYuzde);
            this.panel3.Controls.Add(this.tableLayoutPanel1);
            this.panel3.Controls.Add(this.prgRisk);
            this.panel3.Controls.Add(this.btnKaydet);
            this.panel3.Controls.Add(this.btnTemizle);
            this.panel3.Controls.Add(this.btnEgitVeAnaliz);
            this.panel3.Controls.Add(this.groupBox1);
            this.panel3.Controls.Add(this.lblSonuc);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1082, 732);
            this.panel3.TabIndex = 8;
            // 
            // formsPlot1
            // 
            this.formsPlot1.DisplayScale = 0F;
            this.formsPlot1.Location = new System.Drawing.Point(626, 144);
            this.formsPlot1.Name = "formsPlot1";
            this.formsPlot1.Size = new System.Drawing.Size(452, 310);
            this.formsPlot1.TabIndex = 15;
            // 
            // lblRiskYuzde
            // 
            this.lblRiskYuzde.AutoSize = true;
            this.lblRiskYuzde.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.lblRiskYuzde.Location = new System.Drawing.Point(823, 74);
            this.lblRiskYuzde.Name = "lblRiskYuzde";
            this.lblRiskYuzde.Size = new System.Drawing.Size(47, 31);
            this.lblRiskYuzde.TabIndex = 14;
            this.lblRiskYuzde.Text = "%0";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.txtRapor, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label9, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label10, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtOneriler, 1, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(626, 546);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(444, 165);
            this.tableLayoutPanel1.TabIndex = 13;
            // 
            // txtRapor
            // 
            this.txtRapor.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRapor.Location = new System.Drawing.Point(3, 19);
            this.txtRapor.Name = "txtRapor";
            this.txtRapor.ReadOnly = true;
            this.txtRapor.Size = new System.Drawing.Size(216, 143);
            this.txtRapor.TabIndex = 9;
            this.txtRapor.Text = "";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(3, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(189, 16);
            this.label9.TabIndex = 11;
            this.label9.Text = "📝 DETAYLI ANALİZ RAPORU";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.Location = new System.Drawing.Point(225, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(137, 16);
            this.label10.TabIndex = 12;
            this.label10.Text = "💡 KLİNİK ÖNERİLER";
            // 
            // txtOneriler
            // 
            this.txtOneriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOneriler.Location = new System.Drawing.Point(225, 19);
            this.txtOneriler.Name = "txtOneriler";
            this.txtOneriler.Size = new System.Drawing.Size(216, 143);
            this.txtOneriler.TabIndex = 13;
            this.txtOneriler.Text = "";
            // 
            // prgRisk
            // 
            this.prgRisk.Location = new System.Drawing.Point(626, 144);
            this.prgRisk.Name = "prgRisk";
            this.prgRisk.Size = new System.Drawing.Size(452, 310);
            this.prgRisk.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgRisk.TabIndex = 8;
            this.prgRisk.Visible = false;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKaydet.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(958, 460);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(124, 57);
            this.btnKaydet.TabIndex = 7;
            this.btnKaydet.Text = " 💾 GRAFİĞİ KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.Red;
            this.btnTemizle.Location = new System.Drawing.Point(320, 661);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(280, 50);
            this.btnTemizle.TabIndex = 6;
            this.btnTemizle.Text = "✖ TEMİZLE";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // tmrAnimasyon
            // 
            this.tmrAnimasyon.Interval = 50;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1082, 732);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kalp Risk Analiz Sistemi";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnVeriYukle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtNabiz;
        private System.Windows.Forms.TextBox txtKolesterol;
        private System.Windows.Forms.TextBox txtTansiyon;
        private System.Windows.Forms.TextBox txtYas;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEgitVeAnaliz;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbCinsiyet;
        private System.Windows.Forms.ComboBox cmbAgriTipi;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtEKGCokmesi;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox chkEgzersizAgri;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.ProgressBar prgRisk;
        private System.Windows.Forms.Timer tmrAnimasyon;
        private System.Windows.Forms.RichTextBox txtRapor;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnEgitim;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox chkAlkol;
        private System.Windows.Forms.CheckBox chkSigara;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbDamarSayisi;
        private System.Windows.Forms.ComboBox cmbTalyum;
        private System.Windows.Forms.CheckBox chkAclikSekeri;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbEforEgimi;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cmbEKG;
        private System.Windows.Forms.Label lblRiskYuzde;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private System.Windows.Forms.RichTextBox txtOneriler;
    }
}

