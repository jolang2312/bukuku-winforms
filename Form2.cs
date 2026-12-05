using System;
using System.Drawing;
using System.Windows.Forms;

namespace bukuku
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;

           
            dataGridView1.Columns.Add("Judul", "Judul");
            dataGridView1.Columns.Add("Penulis", "Penulis");
            dataGridView1.Columns.Add("Bahasa", "Bahasa");
            dataGridView1.Columns.Add("Total", "Total Halaman");
            dataGridView1.Columns.Add("Dibaca", "Halaman Dibaca");
            dataGridView1.Columns.Add("Sisa", "Sisa Halaman");

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;

           
            HitungTotal();
        }

      
        private void button1_Click(object sender, EventArgs e)
        {
            string judul = txtJudul.Text.Trim();
            string penulis = txtPenulis.Text.Trim();
            string bahasa = txtBahasa.Text.Trim();

            int total = (int)numTotalHalaman.Value;
            int dibaca = (int)numLamandibaca.Value;

         
            if (judul == "")
            {
                MessageBox.Show("judul tidak boleh kosong");
                txtJudul.Focus();
                return;
            }

         
            if (penulis == "")
            {
                MessageBox.Show("penulis tidak boleh kosong");
                txtPenulis.Focus();
                return;
            }

            if (bahasa == "")
            {
                MessageBox.Show("bahasa tidak boleh kosong");
                txtBahasa.Focus();
                return;
            }

          
            if (total <= 0)
            {
                MessageBox.Show("total halaman harus lebih dari 0");
                numTotalHalaman.Focus();
                return;
            }
 
           
            if (dibaca > total)
            {
                MessageBox.Show(
                    "halaman dibaca tidak boleh lebih dari total halaman"
                );

                numLamandibaca.Focus();
                return;
            }

          
            int sisa = total - dibaca;

            int baris = dataGridView1.Rows.Add(
                judul,
                penulis,
                bahasa,
                total,
                dibaca,
                sisa
            );

          
            if (sisa == 0)
            {
                dataGridView1.Rows[baris].Cells[5].Value = "Tamat";

                dataGridView1.Rows[baris]
                    .DefaultCellStyle.BackColor = Color.Green;

                dataGridView1.Rows[baris]
                    .DefaultCellStyle.ForeColor = Color.White;
            }

            HitungTotal();
            BersihkanInput();

            MessageBox.Show("buku berhasil ditambahkan");
        }

      
        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "silahkan pilih buku yang ingin dihapus"
                );
                return;
            }

            string judul =
                dataGridView1.CurrentRow.Cells[0].Value?.ToString() ?? "";

            DialogResult hasil = MessageBox.Show(
                "apakah kamu yakin ingin menghapus \"" + judul + "\"?",
                "konfirmasi hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hasil == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(
                    dataGridView1.CurrentRow
                );

                HitungTotal();

                MessageBox.Show("buku berhasil dihapus");
            }
        }

       
        private void HitungTotal()
        {
            int jumlahBuku = 0;
            int totalDibaca = 0;
            int totalBelumDibaca = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                jumlahBuku++;

                int total =
                    Convert.ToInt32(row.Cells[3].Value);

                int dibaca =
                    Convert.ToInt32(row.Cells[4].Value);

                totalDibaca += dibaca;
                totalBelumDibaca += total - dibaca;
            }

            lblTotalBuku.Text =
                "Total Buku: " + jumlahBuku;

            lblTotalDibaca.Text =
                "Total Halaman Yang Pernah Dibaca: " + totalDibaca;

            lblTotalBelumDibaca.Text =
                "Total Halaman Yang Belum Dibaca: " + totalBelumDibaca;
        }

        private void BersihkanInput()
        {
            txtJudul.Clear();
            txtPenulis.Clear();
            txtBahasa.Clear();

            numTotalHalaman.Value = 0;
            numLamandibaca.Value = 0;

            txtJudul.Focus();
        }



        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        private void textBox1_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private void lblPenulis_Click(
            object sender,
            EventArgs e)
        {
        }

        private void txtPenulis_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private void textBox1_TextChanged_1(
            object sender,
            EventArgs e)
        {
        }

        private void numTotalHalaman_ValueChanged(
            object sender,
            EventArgs e)
        {
        }

        private void numLamandibaca_ValueChanged(
            object sender,
            EventArgs e)
        {
        }
    }
}