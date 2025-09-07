using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3OLIDTS_SergioSolis_04c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNombres.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //Obtener los datos de los textbox
            string nombres = tbNombres.Text;
            string apellidos = tbApellidos.Text;
            string tel = tbTelefono.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string genero = "";
            if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            string datos = $"Nombre : {nombres}\n\rApellidos : {apellidos}\r\n" +
                $"Telefono : {tel}\r\nEstatura : {estatura}\r\n" +
                $"Edad : {edad}\r\nGenero : {genero}\r\n";

            //string ruta "C:\Users\Sergio Solis\Downloads\3OLIDTS2025.txt"
            //string ruta = @"C:\Users\Sergio Solis\Downloads\3OLIDTS2025.txt";
            string ruta = @"C:\Users\troy_\Downloads\3OLIDTS2025";
            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                if(archivoExiste)
                {
                    writer.WriteLine();
                }
                writer.WriteLine(datos);

            }
            MessageBox.Show(datos, "Valores ingresados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
