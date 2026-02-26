using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI_zavrsna
{
    public partial class Form2 : Form
    {

        BindingList<Knjiga> knjige = new BindingList<Knjiga>();
        public Form2()
        {
            InitializeComponent();
            lstKnjige.DataSource = knjige;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text) ||
             string.IsNullOrWhiteSpace(txtAutor.Text) ||
             string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("Popunite sva polja!");
                return;
            }

            knjige.Add(new Knjiga
            {
                Naziv = txtNaziv.Text,
                Autor = txtAutor.Text,
                ISBN = txtISBN.Text,
                Kolicina = (int)numKolicina.Value
            });

            OcistiPolja();
        }


        private void OcistiPolja()
        {
            txtNaziv.Clear();
            txtAutor.Clear();
            txtISBN.Clear();
            numKolicina.Value = 0;
        }
    }

    public class Knjiga
    {
        public string Naziv { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public int Kolicina { get; set; }
    }
}
    


