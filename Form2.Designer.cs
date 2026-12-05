namespace bukuku
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnTambah = new Button();
            btnHapus = new Button();
            lblJudul = new Label();
            txtJudul = new TextBox();
            lblPenulis = new Label();
            txtPenulis = new TextBox();
            lblBahasa = new Label();
            txtBahasa = new TextBox();
            numTotalHalaman = new NumericUpDown();
            lblTotalHalaman = new Label();
            lblHalamanDiBAca = new Label();
            numLamandibaca = new NumericUpDown();
            lblTotalBuku = new Label();
            lblTotalDibaca = new Label();
            lblTotalBelumDibaca = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTotalHalaman).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLamandibaca).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(32, 32);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(914, 311);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(32, 362);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(94, 29);
            btnTambah.TabIndex = 1;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += button1_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(32, 407);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(94, 29);
            btnHapus.TabIndex = 2;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Location = new Point(151, 371);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(43, 20);
            lblJudul.TabIndex = 3;
            lblJudul.Text = "Judul";
            // 
            // txtJudul
            // 
            txtJudul.Location = new Point(151, 394);
            txtJudul.Name = "txtJudul";
            txtJudul.Size = new Size(258, 27);
            txtJudul.TabIndex = 4;
            txtJudul.TextChanged += textBox1_TextChanged;
            // 
            // lblPenulis
            // 
            lblPenulis.AutoSize = true;
            lblPenulis.Location = new Point(151, 424);
            lblPenulis.Name = "lblPenulis";
            lblPenulis.Size = new Size(54, 20);
            lblPenulis.TabIndex = 5;
            lblPenulis.Text = "Penulis";
            lblPenulis.Click += lblPenulis_Click;
            // 
            // txtPenulis
            // 
            txtPenulis.Location = new Point(151, 447);
            txtPenulis.Name = "txtPenulis";
            txtPenulis.Size = new Size(258, 27);
            txtPenulis.TabIndex = 6;
            txtPenulis.TextChanged += txtPenulis_TextChanged;
            // 
            // lblBahasa
            // 
            lblBahasa.AutoSize = true;
            lblBahasa.Location = new Point(151, 477);
            lblBahasa.Name = "lblBahasa";
            lblBahasa.Size = new Size(56, 20);
            lblBahasa.TabIndex = 7;
            lblBahasa.Text = "Bahasa";
            // 
            // txtBahasa
            // 
            txtBahasa.Location = new Point(151, 499);
            txtBahasa.Name = "txtBahasa";
            txtBahasa.Size = new Size(258, 27);
            txtBahasa.TabIndex = 8;
            txtBahasa.TextChanged += textBox1_TextChanged_1;
            // 
            // numTotalHalaman
            // 
            numTotalHalaman.Location = new Point(436, 394);
            numTotalHalaman.Name = "numTotalHalaman";
            numTotalHalaman.Size = new Size(258, 27);
            numTotalHalaman.TabIndex = 9;
            numTotalHalaman.ValueChanged += numTotalHalaman_ValueChanged;
            // 
            // lblTotalHalaman
            // 
            lblTotalHalaman.AutoSize = true;
            lblTotalHalaman.Location = new Point(436, 371);
            lblTotalHalaman.Name = "lblTotalHalaman";
            lblTotalHalaman.Size = new Size(106, 20);
            lblTotalHalaman.TabIndex = 10;
            lblTotalHalaman.Text = "Total Halaman";
            // 
            // lblHalamanDiBAca
            // 
            lblHalamanDiBAca.AutoSize = true;
            lblHalamanDiBAca.Location = new Point(436, 424);
            lblHalamanDiBAca.Name = "lblHalamanDiBAca";
            lblHalamanDiBAca.Size = new Size(199, 20);
            lblHalamanDiBAca.TabIndex = 11;
            lblHalamanDiBAca.Text = "Halaman Yang Telah DI Baca";
            // 
            // numLamandibaca
            // 
            numLamandibaca.Location = new Point(436, 447);
            numLamandibaca.Name = "numLamandibaca";
            numLamandibaca.Size = new Size(258, 27);
            numLamandibaca.TabIndex = 12;
            numLamandibaca.ValueChanged += numLamandibaca_ValueChanged;
            // 
            // lblTotalBuku
            // 
            lblTotalBuku.AutoSize = true;
            lblTotalBuku.Location = new Point(711, 401);
            lblTotalBuku.Name = "lblTotalBuku";
            lblTotalBuku.Size = new Size(78, 20);
            lblTotalBuku.TabIndex = 13;
            lblTotalBuku.Text = "Total Buku";
            // 
            // lblTotalDibaca
            // 
            lblTotalDibaca.AutoSize = true;
            lblTotalDibaca.Location = new Point(711, 424);
            lblTotalDibaca.Name = "lblTotalDibaca";
            lblTotalDibaca.Size = new Size(93, 20);
            lblTotalDibaca.TabIndex = 14;
            lblTotalDibaca.Text = "Total Dibaca";
            // 
            // lblTotalBelumDibaca
            // 
            lblTotalBelumDibaca.AutoSize = true;
            lblTotalBelumDibaca.Location = new Point(711, 454);
            lblTotalBelumDibaca.Name = "lblTotalBelumDibaca";
            lblTotalBelumDibaca.Size = new Size(139, 20);
            lblTotalBelumDibaca.TabIndex = 15;
            lblTotalBelumDibaca.Text = "Total Belum Dibaca";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 538);
            Controls.Add(lblTotalBelumDibaca);
            Controls.Add(lblTotalDibaca);
            Controls.Add(lblTotalBuku);
            Controls.Add(numLamandibaca);
            Controls.Add(lblHalamanDiBAca);
            Controls.Add(lblTotalHalaman);
            Controls.Add(numTotalHalaman);
            Controls.Add(txtBahasa);
            Controls.Add(lblBahasa);
            Controls.Add(txtPenulis);
            Controls.Add(lblPenulis);
            Controls.Add(txtJudul);
            Controls.Add(lblJudul);
            Controls.Add(btnHapus);
            Controls.Add(btnTambah);
            Controls.Add(dataGridView1);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTotalHalaman).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLamandibaca).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnTambah;
        private Button btnHapus;
        private Label lblJudul;
        private TextBox txtJudul;
        private Label lblPenulis;
        private TextBox txtPenulis;
        private Label lblBahasa;
        private TextBox txtBahasa;
        private NumericUpDown numTotalHalaman;
        private Label lblTotalHalaman;
        private Label lblHalamanDiBAca;
        private NumericUpDown numLamandibaca;
        private Label lblTotalBuku;
        private Label lblTotalDibaca;
        private Label lblTotalBelumDibaca;
    }
}