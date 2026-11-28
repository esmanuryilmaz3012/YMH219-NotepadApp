namespace YMH219_NotepadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnEkle = new Button();
            txtBaslik = new TextBox();
            txtIcerik = new RichTextBox();
            lstNotlar = new ListBox();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTxtAktar = new Button();
            SuspendLayout();
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(211, 415);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(107, 23);
            btnEkle.TabIndex = 0;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(119, 0);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(683, 23);
            txtBaslik.TabIndex = 1;
            // 
            // txtIcerik
            // 
            txtIcerik.Location = new Point(119, 29);
            txtIcerik.Name = "txtIcerik";
            txtIcerik.Size = new Size(683, 365);
            txtIcerik.TabIndex = 2;
            txtIcerik.Text = "";
            // 
            // lstNotlar
            // 
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(-1, 0);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(120, 394);
            lstNotlar.TabIndex = 3;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(442, 415);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(107, 23);
            btnGuncelle.TabIndex = 4;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(658, 415);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(107, 23);
            btnSil.TabIndex = 5;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTxtAktar
            // 
            btnTxtAktar.Location = new Point(12, 415);
            btnTxtAktar.Name = "btnTxtAktar";
            btnTxtAktar.Size = new Size(107, 23);
            btnTxtAktar.TabIndex = 6;
            btnTxtAktar.Text = "Metin Aktar";
            btnTxtAktar.UseVisualStyleBackColor = true;
            btnTxtAktar.Click += btnTxtAktar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(lstNotlar);
            Controls.Add(txtIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(btnEkle);
            Controls.Add(btnTxtAktar);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEkle;
        private TextBox txtBaslik;
        private RichTextBox txtIcerik;
        private ListBox lstNotlar;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTxtAktar;
    }
}
