using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace csokiprogi
{
    public partial class Form1 : Form
    {
        // BindingList for data binding
        private BindingList<Csokolade> csokik = new BindingList<Csokolade>();

        public Form1()
        {
            InitializeComponent();
            // Bind the list to the ListBox
            listBox1.DataSource = csokik;
        }

        private void buttonbeolvas_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV fájlok (*.csv)|*.csv|Minden fájl (*.*)|*.*";
                ofd.Title = "Válaszd ki a csokoládék CSV fájlt!";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    csokik.Clear();

                    try
                    {
                        var lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                        for (int i = 1; i < lines.Length; i++) // skip header
                        {
                            var parts = lines[i].Split(';');
                            if (parts.Length < 7) continue; // skip invalid lines

                            csokik.Add(new Csokolade
                            {
                                Nev = parts[0],
                                Kategoria = parts[1],
                                Iz = parts[2],
                                Tomeg = int.TryParse(parts[3], out int t) ? t : 0,
                                Ar = double.TryParse(parts[4], out double a) ? a : 0,
                                Alkoholos = bool.TryParse(parts[5], out bool alk) && alk,
                                Vegan = bool.TryParse(parts[6], out bool veg) && veg
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hiba a fájl beolvasásakor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        

            
          

        // The rest of your event handlers remain unchanged
    


private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        private void textBoxnev_TextChanged(object sender, EventArgs e)
        {
            buttonmentes.Enabled = !string.IsNullOrWhiteSpace(textBoxnev.Text);
        }

        private void textBoxiz_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDowntomeg_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDownar_ValueChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxalkohol_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxvegan_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxvegan.Checked)
            {
                listBox1.DataSource = new BindingList<Csokolade>(csokik.Where(c => c.Vegan).ToList());
            }
            else
            {
                listBox1.DataSource = csokik;
            }
        }

        private void buttonmentes_Click(object sender, EventArgs e)
        {
            var uj = new Csokolade
            {
                Nev = textBoxnev.Text,
                Kategoria = comboBoxkategoria.Text,
                Iz = textBoxiz.Text,
                Tomeg = (int)numericUpDowntomeg.Value,
                Ar = (double)numericUpDownar.Value,
                Alkoholos = checkBoxalkohol.Checked,
                Vegan = checkBoxvegan.Checked
            };
            csokik.Add(uj);

            // Mezők ürítése
            textBoxnev.Clear();
            textBoxiz.Clear();
            comboBoxkategoria.SelectedIndex = -1;
            numericUpDowntomeg.Value = numericUpDowntomeg.Minimum;
            numericUpDownar.Value = numericUpDownar.Minimum;
            checkBoxalkohol.Checked = false;
            checkBoxvegan.Checked = false;

            UpdateStatistics();
        }
        private void UpdateStatistics()
        {
            labelVeganCount.Text = $"Vegán csokoládék: {csokik.Count(c => c.Vegan)}";
            labelMaxPrice.Text = $"Legdrágább ár: {(csokik.Count > 0 ? csokik.Max(c => c.Ar).ToString("0.00") : "n/a")} EUR";
        }
    }
}
