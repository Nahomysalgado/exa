using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examendeprogramacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbTiposTour.Items.Add("Tour guiado");
            cmbTiposTour.Items.Add("Tour extremo1");
            cmbTiposTour.Items.Add("Tour educativo");

            cmbTiposTour.SelectedIndex = 0;
        }

        private void cmbTiposTour_SelectedIndexChanged(object sender, EventArgs e)
        {

            switch 
                (cmbTiposTour.SelectedItem.ToString())
            {
                case "Tour guiado":
                    pictureBox1.Image = Properties.Resources.Tour_guiado;
                    break;
                case "Tour extremo1":
                    pictureBox1.Image = Properties.Resources.tour_extremo1;
                    break;
                case "Tour educativo":
                    pictureBox1.Image = Properties.Resources.tour_educativo;
                    break;
            }
        }
            

        

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)   
        {

            string fecha = DtmFecha.Value.ToShortDateString();
            string tipoTour = cmbTiposTour.SelectedItem.ToString();
            
            
            string lineaFecha = $"Fecha: {fecha}";
            string lineaTour = $"Tour: {tipoTour}";

            
            listBox.Items.Clear(); 
            listBox.Items.Add(lineaFecha);
            listBox.Items.Add(lineaTour);

           
            ListBoxTour.Items.Add(lineaFecha);
            ListBoxTour.Items.Add(lineaTour);
        }


        private void listBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ListBoxTour_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    }
    

