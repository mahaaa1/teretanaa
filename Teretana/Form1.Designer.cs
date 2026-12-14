namespace Teretana
{
    partial class Form1
    {
        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblNovi;
        private System.Windows.Forms.Label lblIme;
        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblVrsta;
        private System.Windows.Forms.ComboBox cmbVrsta;
        private System.Windows.Forms.Label lblTrajanje;
        private System.Windows.Forms.ComboBox cmbTrajanje;
        private System.Windows.Forms.Label lblPocetak;
        private System.Windows.Forms.DateTimePicker dtpPocetak;
        private System.Windows.Forms.CheckBox chkSauna;
        private System.Windows.Forms.CheckBox chkTrener;
        private System.Windows.Forms.Label lblUkupno;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.Label lblLista;
        private System.Windows.Forms.ListBox lstClanovi;
        private System.Windows.Forms.Label lblDetalji;
        private System.Windows.Forms.Button btnProvjeri;

        private void InitializeComponent()
        {
            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblNovi = new System.Windows.Forms.Label();
            this.lblIme = new System.Windows.Forms.Label();
            this.txtIme = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblVrsta = new System.Windows.Forms.Label();
            this.cmbVrsta = new System.Windows.Forms.ComboBox();
            this.lblTrajanje = new System.Windows.Forms.Label();
            this.cmbTrajanje = new System.Windows.Forms.ComboBox();
            this.lblPocetak = new System.Windows.Forms.Label();
            this.dtpPocetak = new System.Windows.Forms.DateTimePicker();
            this.chkSauna = new System.Windows.Forms.CheckBox();
            this.chkTrener = new System.Windows.Forms.CheckBox();
            this.lblUkupno = new System.Windows.Forms.Label();
            this.btnDodaj = new System.Windows.Forms.Button();
            this.lblLista = new System.Windows.Forms.Label();
            this.lstClanovi = new System.Windows.Forms.ListBox();
            this.lblDetalji = new System.Windows.Forms.Label();
            this.btnProvjeri = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblNaslov
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Location = new System.Drawing.Point(25, 17);
            this.lblNaslov.Size = new System.Drawing.Size(650, 43);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Text = "Teretana";
            this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            // lblNovi
            this.lblNovi.Name = "lblNovi";
            this.lblNovi.Location = new System.Drawing.Point(28, 75);
            this.lblNovi.Size = new System.Drawing.Size(310, 30);
            this.lblNovi.TabIndex = 1;
            this.lblNovi.Text = "Novi član";
            this.lblNovi.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            // lblIme
            this.lblIme.Name = "lblIme";
            this.lblIme.Location = new System.Drawing.Point(28, 114);
            this.lblIme.Size = new System.Drawing.Size(310, 22);
            this.lblIme.TabIndex = 2;
            this.lblIme.Text = "Ime i prezime";
            // txtIme
            this.txtIme.Name = "txtIme";
            this.txtIme.Location = new System.Drawing.Point(30, 136);
            this.txtIme.Size = new System.Drawing.Size(315, 26);
            this.txtIme.TabIndex = 3;
            // lblTelefon
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Location = new System.Drawing.Point(28, 174);
            this.lblTelefon.Size = new System.Drawing.Size(310, 22);
            this.lblTelefon.TabIndex = 4;
            this.lblTelefon.Text = "Kontakt telefon";
            // txtTelefon
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Location = new System.Drawing.Point(30, 196);
            this.txtTelefon.Size = new System.Drawing.Size(315, 26);
            this.txtTelefon.TabIndex = 5;
            // lblVrsta
            this.lblVrsta.Name = "lblVrsta";
            this.lblVrsta.Location = new System.Drawing.Point(28, 234);
            this.lblVrsta.Size = new System.Drawing.Size(310, 22);
            this.lblVrsta.TabIndex = 6;
            this.lblVrsta.Text = "Vrsta članarine";
            // cmbVrsta
            this.cmbVrsta.Name = "cmbVrsta";
            this.cmbVrsta.Location = new System.Drawing.Point(30, 256);
            this.cmbVrsta.Size = new System.Drawing.Size(315, 26);
            this.cmbVrsta.TabIndex = 7;
            this.cmbVrsta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // lblTrajanje
            this.lblTrajanje.Name = "lblTrajanje";
            this.lblTrajanje.Location = new System.Drawing.Point(28, 294);
            this.lblTrajanje.Size = new System.Drawing.Size(310, 22);
            this.lblTrajanje.TabIndex = 8;
            this.lblTrajanje.Text = "Trajanje članarine";
            // cmbTrajanje
            this.cmbTrajanje.Name = "cmbTrajanje";
            this.cmbTrajanje.Location = new System.Drawing.Point(30, 316);
            this.cmbTrajanje.Size = new System.Drawing.Size(315, 26);
            this.cmbTrajanje.TabIndex = 9;
            this.cmbTrajanje.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // lblPocetak
            this.lblPocetak.Name = "lblPocetak";
            this.lblPocetak.Location = new System.Drawing.Point(28, 354);
            this.lblPocetak.Size = new System.Drawing.Size(310, 22);
            this.lblPocetak.TabIndex = 10;
            this.lblPocetak.Text = "Početak članarine";
            // dtpPocetak
            this.dtpPocetak.Name = "dtpPocetak";
            this.dtpPocetak.Location = new System.Drawing.Point(30, 376);
            this.dtpPocetak.Size = new System.Drawing.Size(315, 26);
            this.dtpPocetak.TabIndex = 11;
            this.dtpPocetak.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPocetak.CustomFormat = "dd.MM.yyyy.";
            // chkSauna
            this.chkSauna.Name = "chkSauna";
            this.chkSauna.Location = new System.Drawing.Point(30, 417);
            this.chkSauna.Size = new System.Drawing.Size(320, 26);
            this.chkSauna.TabIndex = 12;
            // chkTrener
            this.chkTrener.Name = "chkTrener";
            this.chkTrener.Location = new System.Drawing.Point(30, 445);
            this.chkTrener.Size = new System.Drawing.Size(320, 26);
            this.chkTrener.TabIndex = 13;
            // lblUkupno
            this.lblUkupno.Name = "lblUkupno";
            this.lblUkupno.Location = new System.Drawing.Point(28, 485);
            this.lblUkupno.Size = new System.Drawing.Size(325, 32);
            this.lblUkupno.TabIndex = 14;
            this.lblUkupno.Text = "Ukupno";
            this.lblUkupno.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblUkupno.ForeColor = System.Drawing.Color.Teal;
            // btnDodaj
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Location = new System.Drawing.Point(30, 528);
            this.btnDodaj.Size = new System.Drawing.Size(315, 42);
            this.btnDodaj.TabIndex = 15;
            this.btnDodaj.Text = "Dodaj člana";
            this.btnDodaj.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDodaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDodaj.FlatAppearance.BorderSize = 0;
            this.btnDodaj.BackColor = System.Drawing.Color.Teal;
            this.btnDodaj.ForeColor = System.Drawing.Color.White;
            this.btnDodaj.Click += new System.EventHandler(this.btnDodaj_Dogadjaj);
            // lblLista
            this.lblLista.Name = "lblLista";
            this.lblLista.Location = new System.Drawing.Point(388, 75);
            this.lblLista.Size = new System.Drawing.Size(430, 30);
            this.lblLista.TabIndex = 16;
            this.lblLista.Text = "Članovi i datum isteka";
            this.lblLista.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            // lstClanovi
            this.lstClanovi.Name = "lstClanovi";
            this.lstClanovi.Location = new System.Drawing.Point(390, 115);
            this.lstClanovi.Size = new System.Drawing.Size(440, 220);
            this.lstClanovi.TabIndex = 17;
            this.lstClanovi.SelectedIndexChanged += new System.EventHandler(this.lstClanovi_Dogadjaj);
            this.lstClanovi.HorizontalScrollbar = true;
            this.lstClanovi.IntegralHeight = false;
            // lblDetalji
            this.lblDetalji.Name = "lblDetalji";
            this.lblDetalji.Location = new System.Drawing.Point(390, 349);
            this.lblDetalji.Size = new System.Drawing.Size(440, 170);
            this.lblDetalji.TabIndex = 18;
            this.lblDetalji.Text = "Odaberi člana za prikaz podataka.";
            this.lblDetalji.BackColor = System.Drawing.Color.White;
            this.lblDetalji.Padding = new System.Windows.Forms.Padding(10);
            // btnProvjeri
            this.btnProvjeri.Name = "btnProvjeri";
            this.btnProvjeri.Location = new System.Drawing.Point(390, 528);
            this.btnProvjeri.Size = new System.Drawing.Size(440, 42);
            this.btnProvjeri.TabIndex = 19;
            this.btnProvjeri.Text = "Provjeri istek članarine";
            this.btnProvjeri.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnProvjeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProvjeri.FlatAppearance.BorderSize = 0;
            this.btnProvjeri.BackColor = System.Drawing.Color.Teal;
            this.btnProvjeri.ForeColor = System.Drawing.Color.White;
            this.btnProvjeri.Click += new System.EventHandler(this.btnProvjeri_Dogadjaj);

            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(242, 246, 249);
            this.ForeColor = System.Drawing.Color.FromArgb(25, 47, 65);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClientSize = new System.Drawing.Size(860, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "Form1";
            this.Text = "Teretana – Evidencija članova";
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblNovi);
            this.Controls.Add(this.lblIme);
            this.Controls.Add(this.txtIme);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblVrsta);
            this.Controls.Add(this.cmbVrsta);
            this.Controls.Add(this.lblTrajanje);
            this.Controls.Add(this.cmbTrajanje);
            this.Controls.Add(this.lblPocetak);
            this.Controls.Add(this.dtpPocetak);
            this.Controls.Add(this.chkSauna);
            this.Controls.Add(this.chkTrener);
            this.Controls.Add(this.lblUkupno);
            this.Controls.Add(this.btnDodaj);
            this.Controls.Add(this.lblLista);
            this.Controls.Add(this.lstClanovi);
            this.Controls.Add(this.lblDetalji);
            this.Controls.Add(this.btnProvjeri);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
