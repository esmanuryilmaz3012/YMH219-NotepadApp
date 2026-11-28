using System;
using System.IO;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private NotDeposu deposu;
        private readonly string dosyaYolu = Path.Combine(Application.StartupPath, "notlar.json");

        public Form1()
        {
            InitializeComponent();
            deposu = new NotDeposu(dosyaYolu);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                deposu.Yukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar yüklenemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ListeyiYenile();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            deposu.Kaydet();
        }

        private void ListeyiYenile()
        {
            lstNotlar.DataSource = null;
            lstNotlar.DataSource = deposu.Notlar;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Başlık boş olamaz.");
                return;
            }
            deposu.Ekle(txtBaslik.Text, txtIcerik.Text);
            deposu.Kaydet();
            ListeyiYenile();
            txtBaslik.Clear();
            txtIcerik.Clear();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secili)
            {
                deposu.Sil(secili);
                deposu.Kaydet();
                ListeyiYenile();
            }
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secili)
            {
                txtBaslik.Text = secili.Baslik;
                txtIcerik.Text = secili.Icerik;
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secili)
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text))
                {
                    MessageBox.Show("Başlık boş olamaz.");
                    return;
                }

                int indeks = lstNotlar.SelectedIndex;
                deposu.Guncelle(secili, txtBaslik.Text, txtIcerik.Text);
                deposu.Kaydet();
                ListeyiYenile();
                lstNotlar.SelectedIndex = indeks;
            }
            else
            {
                MessageBox.Show("Lütfen güncellenecek bir not seçin.");
            }
        }

        private void btnTxtAktar_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secili)
            {
                using var dialog = new SaveFileDialog
                {
                    Filter = "Metin dosyası (*.txt)|*.txt",
                    FileName = secili.Baslik + ".txt"
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    deposu.TxtDisaAktar(secili, dialog.FileName);
                    MessageBox.Show("Not dışa aktarıldı.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen dışa aktarılacak bir not seçin.");
            }
        }
    }
}