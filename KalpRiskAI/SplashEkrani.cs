using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KalpRiskAI
{
    public partial class SplashEkrani : Form
    {
        public SplashEkrani()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            {
                // Çubuğu ilerlet
                progressBar1.Increment(2); // Hızı buradan artırıp azaltabilirsin

                // Çubuk doldu mu?
                if (progressBar1.Value >= 100)
                {
                    timer1.Stop(); // Sayacı durdur

                    this.Hide();   // Splash ekranını gizle

                    Form1 anaEkran = new Form1(); // Ana ekranı hazırla
                    anaEkran.ShowDialog(); // Ana ekranı aç (ShowDialog önemli!)

                    this.Close(); // Ana ekran kapanınca programı tamamen kapat
                }
            }
        }
    }
}
