using ScottPlot;
using ScottPlot.Colormaps;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace KalpRiskAI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            formsPlot1.Plot.Axes.Frameless();
            formsPlot1.Plot.HideGrid();
            formsPlot1.Refresh();
        }

        // 1. VERİ SETİNİ YÜKLE BUTONU
        private void btnVeriYukle_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "CSV Dosyası | *.csv";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string[] lines = File.ReadAllLines(ofd.FileName);
                    DataTable dt = new DataTable();
                    string[] headers = lines[0].Split(',');
                    foreach (var header in headers) dt.Columns.Add(header.Trim());

                    for (int i = 1; i < lines.Length; i++)
                    {
                        dt.Rows.Add(lines[i].Split(','));
                    }

                    dataGridView1.DataSource = dt;
                    MessageBox.Show("Veri Seti Başarıyla Yüklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yükleme hatası: " + ex.Message);
            }
        }

        // 2. MODELİ EĞİT VE KIYASLA BUTONU
        private void btnModelEgit_Click(object sender, EventArgs e)
        {
            txtRapor.Text = "Model eğitimi ve algoritma kıyaslaması başlatıldı...\n";

            string pythonPath = @"C:\Users\hp\AppData\Local\Programs\Python\Python314\python.exe";
            string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "egit_ve_kiyasla.py");

            ProcessStartInfo start = new ProcessStartInfo();
            start.FileName = pythonPath;
            start.Arguments = $"\"{scriptPath}\"";
            start.UseShellExecute = false;
            start.RedirectStandardOutput = true;
            start.RedirectStandardError = true;
            start.CreateNoWindow = true;

            try
            {
                using (Process process = Process.Start(start))
                {
                    string errors = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(errors))
                    {
                        MessageBox.Show("Python Gerçek Hatası:\n" + errors);
                    }
                    ModelSonuclariniYukleVeGoster();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem Hatası: " + ex.Message);
            }
        }

        private void ModelSonuclariniYukleVeGoster()
        {
            string jsonPath = Path.Combine(Application.StartupPath, "model_sonuclari.json");

            if (File.Exists(jsonPath))
            {
                try
                {
                    string jsonVerisi = File.ReadAllText(jsonPath);
                    txtRapor.Clear();
                    txtRapor.AppendText("--- ALGORİTMA KIYASLAMA SONUÇLARI ---\r\n");
                    txtRapor.AppendText(jsonVerisi + "\r\n");
                    txtRapor.AppendText("------------------------------------\r\n");
                    txtRapor.AppendText("En iyi model başarıyla seçildi ve kaydedildi.\r\n");
                    MessageBox.Show("Eğitim ve Kıyaslama Tamamlandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    txtRapor.AppendText("Dosya okuma hatası: " + ex.Message);
                }
            }
        }

        // 3. RİSK ANALİZİ BAŞLAT BUTONU
        private void btnRiskAnalizi_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. ZORUNLU ALAN KONTROLÜ
                if (string.IsNullOrWhiteSpace(txtYas.Text) || string.IsNullOrWhiteSpace(txtTansiyon.Text))
                {
                    MessageBox.Show("Lütfen yaş ve tansiyon bilgilerini giriniz.");
                    return;
                }

                //  VERİ HAZIRLAMA 
                string sex = cmbCinsiyet.Text.Contains("Erkek") ? "1" : "0";

                string cp = "1"; // Varsayılan Riskli
                if (cmbAgriTipi.Text.Contains("Tipik")) cp = "0";      // EN RİSKLİ
                else if (cmbAgriTipi.Text.Contains("Atipik")) cp = "1";
                else if (cmbAgriTipi.Text.Contains("Olmayan")) cp = "2";
                else cp = "3"; // Asemptomatik

                string thal = "2"; // Varsayılan İyi
                if (cmbTalyum.Text.Contains("Normal")) thal = "2";     // SAĞLIKLI 
                else if (cmbTalyum.Text.Contains("Tersine")) thal = "3"; // RİSKLİ 
                else if (cmbTalyum.Text.Contains("Sabit")) thal = "1";
                else thal = "0";

                string slope = "1";
                if (cmbEforEgimi.Text.Contains("Yukarı")) slope = "2"; // SAĞLIKLI
                else slope = "1"; // Düz veya Aşağı İkisi de riskli

                string ca = cmbDamarSayisi.SelectedIndex.ToString();
                string age = txtYas.Text;
                string trestbps = txtTansiyon.Text;
                string chol = txtKolesterol.Text;
                string fbs = chkAclikSekeri.Checked ? "1" : "0";
                string thalach = txtNabiz.Text;
                string exang = chkEgzersizAgri.Checked ? "1" : "0";
                string oldpeak = txtEKGCokmesi.Text.Replace(",", ".");
                string restecg = cmbEKG.Text.Contains("Normal") ? "0" : "1";

                // PYTHON BAĞLANTISI
                string pythonPath = @"C:\Users\hp\AppData\Local\Programs\Python\Python314\python.exe";
                string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tahmin_et.py");

                string args = string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    "\"{0}\" {1} {2} {3} {4} {5} {6} {7} {8} {9} {10} {11} {12} {13}",
                    scriptPath, age, sex, cp, trestbps, chol, fbs, restecg, thalach, exang, oldpeak, slope, ca, thal);

                ProcessStartInfo start = new ProcessStartInfo
                {
                    FileName = pythonPath,
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true, // HATA OKUMA AKTİF
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(start))
                {
                    // Hem çıktıyı hem hatayı oku
                    string output = process.StandardOutput.ReadToEnd().Trim();
                    string error = process.StandardError.ReadToEnd().Trim();

                    process.WaitForExit();

                    // EĞER PYTHON HATA VERDİYSE GÖSTER
                    if (!string.IsNullOrEmpty(error))
                    {
                        MessageBox.Show("PYTHON HATASI:\n" + error);
                        return;
                    }

                    if (double.TryParse(output, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double riskDegeri))
                    {
                        lblRiskYuzde.Text = "%" + riskDegeri.ToString("F1");

                        formsPlot1.Plot.Clear();
                        double guvenliOran = 100.0 - riskDegeri;
                        var slices = new List<ScottPlot.PieSlice> {
                    new ScottPlot.PieSlice { Value = riskDegeri, FillColor = riskDegeri > 50 ? ScottPlot.Colors.Red : ScottPlot.Colors.Green, Label = "Risk" },
                    new ScottPlot.PieSlice { Value = guvenliOran, FillColor = ScottPlot.Colors.LightGray, Label = "Güvenli" }
                };
                        formsPlot1.Plot.Add.Pie(slices).DonutFraction = 0.6;
                        formsPlot1.Plot.Axes.Frameless();
                        formsPlot1.Plot.HideGrid();
                        formsPlot1.Plot.Axes.AutoScale();
                        formsPlot1.Refresh();

                        // 1. DETAYLI ANALİZ RAPORU OLUŞTURMA 
                        string rapor = $"HESAPLANAN RİSK ORANI: %{riskDegeri:F1}\r\n";
                        rapor += "--------------------------------\r\n";
                        rapor += "TESPİT EDİLEN RİSK FAKTÖRLERİ:\r\n";

                        int riskFaktoruSayisi = 0;

                        // Tansiyon Analizi
                        if (double.TryParse(txtTansiyon.Text, out double tansiyon) && tansiyon > 140)
                        {
                            rapor += "⚠️ Yüksek Tansiyon (Hipertansiyon) damar yapısını zorluyor.\r\n";
                            riskFaktoruSayisi++;
                        }

                        // Kolesterol Analizi
                        if (double.TryParse(txtKolesterol.Text, out double kolesterol) && kolesterol > 240)
                        {
                            rapor += "⚠️ Yüksek Kolesterol seviyesi damar tıkanıklığı riskini artırıyor.\r\n";
                            riskFaktoruSayisi++;
                        }

                        // Yaş Analizi
                        if (double.TryParse(txtYas.Text, out double yas) && yas > 55)
                        {
                            rapor += "⚠️ İleri yaş, doğal bir kardiyovasküler risk faktörüdür.\r\n";
                            riskFaktoruSayisi++;
                        }

                        // EKG Çökmesi Analizi
                        if (double.TryParse(txtEKGCokmesi.Text.Replace(".", ","), out double ekgCokme) && ekgCokme > 1.0)
                        {
                            rapor += "⚠️ Egzersiz testinde ST segment çökmesi (İskemi şüphesi) izlendi.\r\n";
                            riskFaktoruSayisi++;
                        }

                        // Damar Tıkanıklığı
                        if (cmbDamarSayisi.SelectedIndex > 0)
                        {
                            rapor += $"⚠️ {cmbDamarSayisi.Text} adet damarda daralma/tıkanıklık sinyali.\r\n";
                            riskFaktoruSayisi++;
                        }

                        // Ağrı Tipi
                        if (cmbAgriTipi.Text.Contains("Tipik"))
                        {
                            rapor += "⚠️ Tipik Anjina (Göğüs Ağrısı) en güçlü risk belirtisidir.\r\n";
                            riskFaktoruSayisi++;
                        }

                        if (riskFaktoruSayisi == 0)
                        {
                            rapor += "✅ Belirgin bir majör risk faktörü tespit edilmemiştir.\r\n";
                        }

                        txtRapor.Text = rapor; // Sol taraftaki kutuya yazdır


                        //  2. KLİNİK ÖNERİLER
                        string oneri = "KLİNİK TAVSİYELER:\r\n";
                        oneri += "-------------------\r\n";

                        if (riskDegeri < 30)
                        {
                            oneri += "✅ RİSK DÜŞÜK SEVİYEDE\r\n";
                            oneri += "1. Mevcut sağlıklı yaşam tarzınızı koruyun.\r\n";
                            oneri += "2. Düzenli egzersiz ve dengeli beslenmeye devam edin.\r\n";
                            oneri += "3. Yılda bir kez rutin kardiyoloji kontrolü yeterlidir.\r\n";
                        }
                        else if (riskDegeri < 70)
                        {
                            oneri += "⚠️ ORTA SEVİYE RİSK\r\n";
                            oneri += "1. Bir Kardiyoloji uzmanına muayene olmanız önerilir.\r\n";
                            oneri += "2. Efor testi ve detaylı kan tahlili yaptırınız.\r\n";
                            if (tansiyon > 140) oneri += "3. Tansiyon takibi yapın ve tuzu azaltın.\r\n";
                            if (kolesterol > 240) oneri += "4. Kolesterol düşürücü diyet uygulayın.\r\n";
                        }
                        else
                        {
                            oneri += "🚨 YÜKSEK RİSK - ACİLİYET İÇEREBİLİR\r\n";
                            oneri += "1. En kısa sürede tam teşekküllü bir hastaneye başvurun.\r\n";
                            oneri += "2. Anjiyografi veya ileri görüntüleme gerekebilir.\r\n";
                            oneri += "3. Göğüs ağrısı durumunda 112'yi arayın.\r\n";
                            oneri += "4. Sigara ve stresten kesinlikle uzak durun.\r\n";
                        }

                     
                        txtOneriler.Text = oneri;
                       

                  
                    }
                    else
                    {
                        MessageBox.Show("Python boş veya geçersiz değer döndürdü: '" + output + "'");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("C# Hatası: " + ex.Message); }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            // 1. Yazı Kutularını Temizle
            txtYas.Clear();
            txtTansiyon.Clear();
            txtKolesterol.Clear();
            txtNabiz.Clear();
            txtEKGCokmesi.Clear();

            // 2. Comboboxları Sıfırla
            cmbCinsiyet.SelectedIndex = -1;
            cmbAgriTipi.SelectedIndex = -1;
            cmbDamarSayisi.SelectedIndex = -1;
            cmbTalyum.SelectedIndex = -1;
            cmbEforEgimi.SelectedIndex = -1;
            cmbEKG.SelectedIndex = -1;

            // 3. Checkboxları Kaldır
            chkAclikSekeri.Checked = false;
            chkEgzersizAgri.Checked = false;
            


            // 4. Sonuç Ekranını ve Raporları Sıfırla
            lblRiskYuzde.Text = "%0";
            txtRapor.Clear();
            

            // 5. Grafiği Temizle
            formsPlot1.Plot.Clear();
            formsPlot1.Plot.Axes.Frameless();
            formsPlot1.Plot.HideGrid();     
            formsPlot1.Refresh();

        // İmleci yaşa getir
            txtYas.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Kaydetme penceresini aç
                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "PNG Resim Dosyası (*.png)|*.png|JPEG Resim Dosyası (*.jpg)|*.jpg";
                saveFile.FileName = "Hasta_Risk_Analizi_" + DateTime.Now.ToString("yyyyMMdd_HHmm"); // Otomatik isim

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    // ScottPlot kütüphanesinin kaydetme komutu
                    // Genişlik: 600, Yükseklik: 400 
                    formsPlot1.Plot.SavePng(saveFile.FileName, 600, 400);

                    MessageBox.Show("Grafik başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydederken hata oluştu: " + ex.Message);
            }
        }
    }
        }
        
