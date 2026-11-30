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

namespace TheHealthClubApplication
{
    public partial class formRevenue : Form
    {
        public formRevenue()
        {
            InitializeComponent();
        }

        private void membershipTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (membershipTypeComboBox.SelectedItem != null)
            {
                string tipo = membershipTypeComboBox.SelectedItem.ToString();
                decimal total = TotalRevenue(tipo);
                resultsLable.Text = "Total Ingresos para " + tipo + ": " + total.ToString("C2");
            }
        }

        private void returnButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void formRevenue_Load(object sender, EventArgs e)
        {

        }
        // Value Return Method
        private decimal TotalRevenue(string tipoSeleccionado)
        {
            string filePath = @"C:\HealthClub\MembershipFeeFile.txt";
            decimal totalSuma = 0;

            // Validar que el archivo exista
            if (!File.Exists(filePath))
            {
                MessageBox.Show("No hay archivo de transacciones aún. Guarde una membresía primero.", "Archivo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }

            try
            {
                // Leer todas las líneas del archivo
                string[] lineas = File.ReadAllLines(filePath);

                // Usar lista para procesar las transacciones 
                List<string> listaTransacciones = new List<string>();

                for (int i = 1; i < lineas.Length; i++)
                {
                    listaTransacciones.Add(lineas[i]);
                }

                // Recorrer la lista y sumar si coincide el tipo
                foreach (string linea in listaTransacciones)
                {
                    string[] datos = linea.Split(',');

                    // datos[3] es el TYPE, datos[9] es el TOTAL
                    if (datos.Length >= 10)
                    {
                        if (datos[3].Trim().ToUpper() == tipoSeleccionado.ToUpper())
                        {
                            decimal totalFila;
                            if (decimal.TryParse(datos[9], out totalFila))
                            {
                                totalSuma += totalFila;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error leyendo el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return totalSuma;
        }

        private void resultsLable_Click(object sender, EventArgs e)
        {

        }
    }
}

