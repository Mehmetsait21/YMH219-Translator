namespace Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
            btnDegistir = new Button();
            lblHedef = new Label();
            cmbHedef = new ComboBox();
            txtKaynak = new TextBox();
            txtHedef = new TextBox();
            lblKarakter = new Label();
            lblEslesme = new Label();
            btnCevir = new Button();
            btnIptal = new Button();
            btnTemizle = new Button();
            prgYukleniyor = new ProgressBar();
            btnKopyala = new Button();
            grpGecmis = new GroupBox();
            lstGecmis = new ListBox();
            btnGecmisKaydet = new Button();
            btnGecmisTemizle = new Button();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            grpGecmis.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // lblKaynak
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new Point(12, 18);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Text = "Kaynak dil:";
            // cmbKaynak
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.Location = new Point(90, 14);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(200, 23);
            cmbKaynak.TabIndex = 0;
            // btnDegistir
            btnDegistir.Location = new Point(300, 11);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(44, 29);
            btnDegistir.TabIndex = 1;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = true;
            // lblHedef
            lblHedef.AutoSize = true;
            lblHedef.Location = new Point(356, 18);
            lblHedef.Name = "lblHedef";
            lblHedef.Text = "Hedef dil:";
            // cmbHedef
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.Location = new Point(426, 14);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(200, 23);
            cmbHedef.TabIndex = 2;
            // txtKaynak
            txtKaynak.Font = new Font("Segoe UI", 11F);
            txtKaynak.Location = new Point(12, 52);
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.Size = new Size(430, 220);
            txtKaynak.TabIndex = 3;
            // txtHedef
            txtHedef.BackColor = Color.White;
            txtHedef.Font = new Font("Segoe UI", 11F);
            txtHedef.Location = new Point(458, 52);
            txtHedef.Multiline = true;
            txtHedef.Name = "txtHedef";
            txtHedef.ReadOnly = true;
            txtHedef.ScrollBars = ScrollBars.Vertical;
            txtHedef.Size = new Size(430, 220);
            txtHedef.TabIndex = 10;
            // lblKarakter
            lblKarakter.AutoSize = true;
            lblKarakter.ForeColor = Color.DimGray;
            lblKarakter.Location = new Point(12, 278);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Text = "0 / 500";
            // lblEslesme
            lblEslesme.AutoSize = true;
            lblEslesme.ForeColor = Color.DimGray;
            lblEslesme.Location = new Point(458, 278);
            lblEslesme.Name = "lblEslesme";
            lblEslesme.Text = "Eşleşme kalitesi: -";
            // btnCevir
            btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCevir.Location = new Point(12, 305);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(160, 36);
            btnCevir.TabIndex = 4;
            btnCevir.Text = "Çevir (Ctrl+Enter)";
            btnCevir.UseVisualStyleBackColor = true;
            // btnIptal
            btnIptal.Location = new Point(178, 305);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(80, 36);
            btnIptal.TabIndex = 5;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = true;
            // btnTemizle
            btnTemizle.Location = new Point(264, 305);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(80, 36);
            btnTemizle.TabIndex = 6;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // prgYukleniyor
            prgYukleniyor.Location = new Point(352, 313);
            prgYukleniyor.MarqueeAnimationSpeed = 30;
            prgYukleniyor.Name = "prgYukleniyor";
            prgYukleniyor.Size = new Size(90, 20);
            prgYukleniyor.Style = ProgressBarStyle.Marquee;
            prgYukleniyor.Visible = false;
            // btnKopyala
            btnKopyala.Location = new Point(458, 305);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(140, 36);
            btnKopyala.TabIndex = 7;
            btnKopyala.Text = "Çeviriyi Kopyala";
            btnKopyala.UseVisualStyleBackColor = true;
            // grpGecmis
            grpGecmis.Controls.Add(lstGecmis);
            grpGecmis.Controls.Add(btnGecmisKaydet);
            grpGecmis.Controls.Add(btnGecmisTemizle);
            grpGecmis.Location = new Point(12, 352);
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Size = new Size(876, 180);
            grpGecmis.TabIndex = 8;
            grpGecmis.TabStop = false;
            grpGecmis.Text = "Çeviri Geçmişi (çift tıklayınca yeniden yüklenir)";
            // lstGecmis
            lstGecmis.HorizontalScrollbar = true;
            lstGecmis.IntegralHeight = false;
            lstGecmis.Location = new Point(12, 22);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(740, 148);
            lstGecmis.TabIndex = 0;
            // btnGecmisKaydet
            btnGecmisKaydet.Location = new Point(760, 22);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(104, 32);
            btnGecmisKaydet.TabIndex = 1;
            btnGecmisKaydet.Text = "Kaydet (.txt)";
            btnGecmisKaydet.UseVisualStyleBackColor = true;
            // btnGecmisTemizle
            btnGecmisTemizle.Location = new Point(760, 60);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(104, 32);
            btnGecmisTemizle.TabIndex = 2;
            btnGecmisTemizle.Text = "Temizle";
            btnGecmisTemizle.UseVisualStyleBackColor = true;
            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 538);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(900, 22);
            // lblDurum
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Controls.Add(lblKaynak);
            Controls.Add(cmbKaynak);
            Controls.Add(btnDegistir);
            Controls.Add(lblHedef);
            Controls.Add(cmbHedef);
            Controls.Add(txtKaynak);
            Controls.Add(txtHedef);
            Controls.Add(lblKarakter);
            Controls.Add(lblEslesme);
            Controls.Add(btnCevir);
            Controls.Add(btnIptal);
            Controls.Add(btnTemizle);
            Controls.Add(prgYukleniyor);
            Controls.Add(btnKopyala);
            Controls.Add(grpGecmis);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çok Dilli Sözlük ve Çeviri (MyMemory API)";
            grpGecmis.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private Button btnDegistir;
        private Label lblHedef;
        private ComboBox cmbHedef;
        private TextBox txtKaynak;
        private TextBox txtHedef;
        private Label lblKarakter;
        private Label lblEslesme;
        private Button btnCevir;
        private Button btnIptal;
        private Button btnTemizle;
        private ProgressBar prgYukleniyor;
        private Button btnKopyala;
        private GroupBox grpGecmis;
        private ListBox lstGecmis;
        private Button btnGecmisKaydet;
        private Button btnGecmisTemizle;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
    }
}