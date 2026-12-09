namespace Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi servis = new CeviriServisi();
        private readonly CeviriGecmisi gecmis = new CeviriGecmisi();
        private CancellationTokenSource? iptalKaynagi;

        public Form1()
        {
            InitializeComponent();

            // Hazır dil listesi
            cmbKaynak.Items.AddRange(Dil.Tumu.Cast<object>().ToArray());
            cmbHedef.Items.AddRange(Dil.Tumu.Cast<object>().ToArray());
            cmbKaynak.SelectedIndex = 1;   // İngilizce
            cmbHedef.SelectedIndex = 0;    // Türkçe
            txtKaynak.MaxLength = CeviriServisi.MaksimumKarakter;

            // Olay bağlantıları
            btnCevir.Click += async (s, e) => await CevirAsync();
            btnIptal.Click += (s, e) => iptalKaynagi?.Cancel();
            btnDegistir.Click += BtnDegistir_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKopyala.Click += BtnKopyala_Click;
            btnGecmisKaydet.Click += BtnGecmisKaydet_Click;
            btnGecmisTemizle.Click += (s, e) => { gecmis.Temizle(); GecmisiYenile(); };
            lstGecmis.DoubleClick += LstGecmis_DoubleClick;
            txtKaynak.TextChanged += (s, e) => KarakterSayisiniGuncelle();
            txtKaynak.KeyDown += async (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await CevirAsync();
                }
            };
            FormClosing += (s, e) => iptalKaynagi?.Cancel();

            MesgulAyarla(false);
            DurumYaz("Hazır. Metni yazıp 'Çevir'e basın.");
        }

        // API'ye asenkron istek atar; istek sürerken arayüz donmaz
        private async Task CevirAsync()
        {
            if (iptalKaynagi != null) return;   // Zaten bir istek sürüyor
            if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef) return;

            iptalKaynagi = new CancellationTokenSource();
            MesgulAyarla(true);
            DurumYaz($"Çevriliyor... ({kaynak.Ad} → {hedef.Ad})");

            try
            {
                var sonuc = await servis.CevirAsync(txtKaynak.Text, kaynak, hedef, iptalKaynagi.Token);

                txtHedef.Text = sonuc.Ceviri;
                lblEslesme.Text = $"Eşleşme kalitesi: %{sonuc.Eslesme * 100:0}";
                gecmis.Ekle(sonuc);
                GecmisiYenile();
                DurumYaz("Çeviri tamamlandı.");
            }
            catch (CeviriHatasi ex)
            {
                DurumYaz("Hata: " + ex.Message);
                MessageBox.Show(ex.Message, "Çeviri yapılamadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OperationCanceledException)
            {
                DurumYaz("Çeviri iptal edildi.");
            }
            finally
            {
                iptalKaynagi.Dispose();
                iptalKaynagi = null;
                MesgulAyarla(false);
            }
        }

        private void MesgulAyarla(bool mesgul)
        {
            btnCevir.Enabled = !mesgul;
            btnIptal.Enabled = mesgul;
            btnDegistir.Enabled = !mesgul;
            cmbKaynak.Enabled = !mesgul;
            cmbHedef.Enabled = !mesgul;
            txtKaynak.ReadOnly = mesgul;
            prgYukleniyor.Visible = mesgul;
        }

        // Kaynak ve hedef dili (varsa metinleri de) yer değiştirir
        private void BtnDegistir_Click(object? sender, EventArgs e)
        {
            int eski = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = eski;

            if (txtHedef.Text != "")
            {
                txtKaynak.Text = txtHedef.Text;
                txtHedef.Clear();
                lblEslesme.Text = "Eşleşme kalitesi: -";
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            txtKaynak.Clear();
            txtHedef.Clear();
            lblEslesme.Text = "Eşleşme kalitesi: -";
            txtKaynak.Focus();
        }

        private void BtnKopyala_Click(object? sender, EventArgs e)
        {
            if (txtHedef.Text == "")
            {
                DurumYaz("Kopyalanacak çeviri yok.");
                return;
            }
            Clipboard.SetText(txtHedef.Text);
            DurumYaz("Çeviri panoya kopyalandı.");
        }

        // Geçmişteki bir kaydı tekrar ekrana getirir
        private void LstGecmis_DoubleClick(object? sender, EventArgs e)
        {
            if (lstGecmis.SelectedItem is not CeviriSonucu kayit) return;
            cmbKaynak.SelectedItem = kayit.Kaynak;
            cmbHedef.SelectedItem = kayit.Hedef;
            txtKaynak.Text = kayit.KaynakMetin;
            txtHedef.Text = kayit.Ceviri;
            lblEslesme.Text = $"Eşleşme kalitesi: %{kayit.Eslesme * 100:0}";
        }

        private void BtnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (gecmis.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                gecmis.DosyayaKaydet(dialog.FileName);
                DurumYaz("Geçmiş kaydedildi: " + dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GecmisiYenile()
        {
            lstGecmis.Items.Clear();
            lstGecmis.Items.AddRange(gecmis.Kayitlar.Cast<object>().ToArray());
            grpGecmis.Text = $"Çeviri Geçmişi ({gecmis.Kayitlar.Count}) — çift tıklayınca yeniden yüklenir";
        }

        private void KarakterSayisiniGuncelle()
        {
            int n = txtKaynak.TextLength;
            lblKarakter.Text = $"{n} / {CeviriServisi.MaksimumKarakter}";
            lblKarakter.ForeColor = n > CeviriServisi.MaksimumKarakter - 50 ? Color.Firebrick : Color.DimGray;
        }

        private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;
    }
}