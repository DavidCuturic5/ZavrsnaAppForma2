using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace UI_zavrsna
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


 

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text))
            {
                MessageBox.Show("Unesite ime!");
                txtIme.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrezime.Text))
            {
                MessageBox.Show("Unesite prezime!");
                txtPrezime.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Unesite email!");
                txtEmail.Focus();
                return;
            }


            // Dodavanje reda u DataGridView
            lblPrikaz.Rows.Add(
                txtIme.Text,
                txtPrezime.Text,
                txtEmail.Text
            );

            MessageBox.Show("Podaci su uspješno dodani!");

            // Čišćenje polja
            txtIme.Clear();
            txtPrezime.Clear();
            txtEmail.Clear();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

            lblPrikaz.ColumnCount = 3;

            lblPrikaz.Columns[0].Name = "Ime";
            lblPrikaz.Columns[1].Name = "Prezime";
            lblPrikaz.Columns[2].Name = "Email";

            lblPrikaz.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 novaForma = new Form2();
            novaForma.Show();
            this.Hide();
        }
    }
}
