namespace bproje
{
    public partial class Form1 : Form
    {
        string dosya = "sonuclar.txt";

        public Form1()
        {
            InitializeComponent();
            SonuclariGuncelle();
        }

        private void btnOyVer_Click(object sender, EventArgs e)
        {
            string secim = "";

            if (radioA.Checked) secim = "A";
            else if (radioB.Checked) secim = "B";
            else if (radioC.Checked) secim = "C";

            if (secim == "")
            {
                MessageBox.Show("Lütfen bir seçenek seç");
                return;
            }

            File.AppendAllText(dosya, secim + Environment.NewLine);
            SonuclariGuncelle();
        }

        void SonuclariGuncelle()
        {
            if (!File.Exists(dosya)) return;

            var oylar = File.ReadAllLines(dosya);

            int a = oylar.Count(x => x == "A");
            int b = oylar.Count(x => x == "B");
            int c = oylar.Count(x => x == "C");

            int toplam = a + b + c;
            if (toplam == 0) return;

            progressA.Value = a * 100 / toplam;
            progressB.Value = b * 100 / toplam;
            progressC.Value = c * 100 / toplam;
        }
    }

}
