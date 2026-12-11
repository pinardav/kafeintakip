using System.Drawing.Text;

namespace KafeinTakip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            GrupBagla(secimcayrengiacik, secimcayrengiorta, secimcayrengikoyu);
            GrupBagla(secimcayturusiyah, secimcayturubeyaz, secimcayturuyesil, secimcayturumatcha);
            GrupBagla(secimcekirdekturuarabica, secimcekirdekturuharman, secimcekirdektururobusta);
            GrupBagla(secimdemturucoldbrew, secimdemturufiltrekahve, secimdemturufrenchpress, secimdemturuinstantkahve);
            GrupBagla(secimespressosingleshot, secimespressodoubleshot, secimespressoristretto, secimespressolungo);
            GrupBagla(secimturkkahvesifincan, secimturkkahvesikupa);
        }
        private void GrupBagla(params CheckBox[] grup)
        {
            foreach (CheckBox kutu in grup)
            {
                kutu.CheckedChanged += (s, e) => TekSecimYap(kutu, grup);
            }
        }
        private void TekSecimYap(CheckBox secilen, params CheckBox[] grup)
        {
            if (!secilen.Checked) return;
            foreach (CheckBox kutu in grup)
            {
                if (kutu != secilen)
                    kutu.Checked = false;
            }
        }
        private Veritabani db = new Veritabani();
        private void Form1_Load(object sender, EventArgs e)
        {
            db.VeritabaniHazirla();
            db.EskiKayitlariSil();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void uykusaatigirdi_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void secimcayturuyazisi_Click(object sender, EventArgs e)
        {

        }

        private void secimcayturuyesil_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged_2(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void secimkutusu_Enter(object sender, EventArgs e)
        {

        }

        private void secimdemlemeturuyazisi_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged_3(object sender, EventArgs e)
        {

        }

        private void secimdemturucoldbrew_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void kahvedemturumlyazisi_Click(object sender, EventArgs e)
        {

        }

        private void secimkahvebaslik_Click(object sender, EventArgs e)
        {

        }

        private void secimespressoristrotto_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged_4(object sender, EventArgs e)
        {

        }

        private void secimmiktaryazisi_Click(object sender, EventArgs e)
        {

        }

        private void secimbitteryuzdesiyazisi_Click(object sender, EventArgs e)
        {

        }

        private void secimtuketimkaydet_Click(object sender, EventArgs e)
        {


        }

        private void girdituketimsaatisimdi_Click(object sender, EventArgs e)
        {
            secimtuketimsaatigirdi.Text = DateTime.Now.ToString("HH:mm");
        }

        private void secimkutusutemizle_Click(object sender, EventArgs e)
        {
            foreach (Control kontrol in secimkutusu.Controls)
            {
                if (kontrol is CheckBox cb) cb.Checked = false;
                else if (kontrol is NumericUpDown nud) nud.Value = 0;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
