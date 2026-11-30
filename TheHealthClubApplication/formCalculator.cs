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
using System.Diagnostics;

namespace TheHealthClubApplication
/* 
* Curso: SICI 3029 - 050
* Miembros del grupo: Roger Aponte y Luis Rivera
* Proyecto: The Health Club Application
* URL de GitHub: https://github.com/Nebimaro/HealthClub_RA_LR
*/
{
    public partial class formCalculator : Form
    {
        public formCalculator()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void MembershipTypeGoupBox_Enter(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            // Set the status strip to a neutral state when they click calculate
            statusLabel.ForeColor = Color.Black;
            statusLabel.Text = "Calculating...";

            // VALIDATE FIRST NAME
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text))
            {
                statusLabel.ForeColor = Color.Red;
                statusLabel.Text = "Error: Please enter the client's First Name.";
                firstNameTextBox.Focus();
                return;
            }
            // Prevent numbers in the First Name
            else if (int.TryParse(firstNameTextBox.Text, out _))
            {
                statusLabel.ForeColor = Color.Red;
                statusLabel.Text = "Error: First Name cannot be a number.";
                firstNameTextBox.Focus();
                return;
            }
            //  VALIDATE LAST NAME
            if (string.IsNullOrWhiteSpace(lastNameTextBox.Text))
            {
                statusLabel.ForeColor = Color.Red;
                statusLabel.Text = "Error: Please enter the client's Last Name.";
                lastNameTextBox.Focus();
                return;
            }
            // Prevent numbers in the Last Name
            else if (int.TryParse(lastNameTextBox.Text, out _))
            {
                statusLabel.ForeColor = Color.Red;
                statusLabel.Text = "Error: Last Name cannot be a number.";
                lastNameTextBox.Focus();
                return;
            }

            //  VALIDATE MEMBERSHIP TYPE
            if (!standardRadioButton.Checked && !childRadioButton.Checked && !studentRadioButton.Checked && !seniorRadioButton.Checked)
            {
                statusLabel.ForeColor = Color.Red;
                statusLabel.Text = "Error: Please select a Membership Type.";
                return;
            }

            //  VALIDATE MONTHS
            int months;
            if (!int.TryParse(monthsTextBox.Text, out months))
            {
                statusLabel.ForeColor = Color.Red;
                statusLabel.Text = "Error: Please enter a numeric value for the number of months.";
                monthsTextBox.Focus();
                return;
            }

            // Business Rule: Minimum 1 month, Maximum 24 months
            if (months < 1 || months > 24)
            {
                statusLabel.ForeColor = Color.Red;
                statusLabel.Text = "Error: The number of months must be between 1 and 24.";
                monthsTextBox.Focus();
                return;
            }

            //  CALCULATIONS 
            decimal monthlyFee = 0;

            if (standardRadioButton.Checked) monthlyFee += 40;
            else if (childRadioButton.Checked) monthlyFee += 20;
            else if (studentRadioButton.Checked) monthlyFee += 25;
            else if (seniorRadioButton.Checked) monthlyFee += 30;

            if (karateCheckBox.Checked) monthlyFee += 10;
            if (yogaCheckBox.Checked) monthlyFee += 30;
            if (personalTrainerCheckBox.Checked) monthlyFee += 50;

            decimal totalFee = monthlyFee * months;

            //  DISPLAY RESULTS 
            Output(monthlyFee, totalFee);

            //  SUCCESS MESSAGE
            statusLabel.ForeColor = Color.Green;
            statusLabel.Text = "Calculation successful.";
        }

        private void receiptButton_Click(object sender, EventArgs e)
        {
            // Validar que se haya calculado primero
            if (string.IsNullOrWhiteSpace(totalFeeLabel.Text))
            {
                MessageBox.Show("Please calculate the transaction first.");
                return;
            }

            receiptForm frmReceipt = new receiptForm();

            frmReceipt.miRichTextBox.Font = new Font("Lucida Console", 12, FontStyle.Bold);
            frmReceipt.miRichTextBox.SelectionIndent = 10;
            frmReceipt.miRichTextBox.AppendText("\r\n");
            frmReceipt.miRichTextBox.AppendText("TRANSACTION RECEIPT - THE HEALTH CLUB" + "\r\n");
            frmReceipt.miRichTextBox.AppendText("--------------------------------------" + "\r\n");
            frmReceipt.miRichTextBox.AppendText("DATE: " + DateTime.Now.ToString("dd/MM/yyyy") + "\r\n");
            frmReceipt.miRichTextBox.AppendText("CLIENT: " + firstNameTextBox.Text + " " + lastNameTextBox.Text + "\r\n");
            frmReceipt.miRichTextBox.AppendText("TYPE: " + ObtenerTipoMembresia() + "\r\n");
            frmReceipt.miRichTextBox.AppendText("MONTHS: " + monthsTextBox.Text + "\r\n");
            frmReceipt.miRichTextBox.AppendText("MONTHLY FEE: " + monthlyFeeLabel.Text + "\r\n");
            frmReceipt.miRichTextBox.AppendText("TOTAL FEE: " + totalFeeLabel.Text + "\r\n");
            frmReceipt.miRichTextBox.AppendText("--------------------------------------" + "\r\n");
            frmReceipt.miRichTextBox.AppendText("THANK YOU FOR JOINING US!" + "\r\n");
            frmReceipt.miRichTextBox.ReadOnly = true;

            frmReceipt.ShowDialog();
        }
        private void clearButton_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void firstNameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveTransaction();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = @"C:\HealthClub\";
            openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FileName = "MembershipFeeFile.txt";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Process.Start("excel.exe", "\"" + openFileDialog.FileName + "\"");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Make sure excel is installed.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        //Metodos Tarea Parte 2
        private void Clear()
        {
            // Clear all text boxes
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            monthsTextBox.Clear();
            // Uncheck all radio buttons
            standardRadioButton.Checked = false;
            childRadioButton.Checked = false;
            studentRadioButton.Checked = false;
            seniorRadioButton.Checked = false;
            // Uncheck all checkboxes
            karateCheckBox.Checked = false;
            yogaCheckBox.Checked = false;
            personalTrainerCheckBox.Checked = false;
            // Clear the result labels
            monthlyFeeLabel.Text = string.Empty;
            totalFeeLabel.Text = string.Empty;
            // Reset the status label
            statusLabel.ForeColor = Color.Black;
            statusLabel.Text = "Ready";
        }
        private void Output(decimal monthly, decimal total)
        {
            monthlyFeeLabel.Text = monthly.ToString("C");
            totalFeeLabel.Text = total.ToString("C");
        }

        private string ObtenerTipoMembresia()
        {
            if (standardRadioButton.Checked) return "Adult";
            if (childRadioButton.Checked) return "Child";
            if (studentRadioButton.Checked) return "Student";
            if (seniorRadioButton.Checked) return "Senior";
            return "";
        }

        private void SaveTransaction()
        {
            string folderPath = @"C:\HealthClub\";
            string filePath = folderPath + "MembershipFeeFile.txt";

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(totalFeeLabel.Text))
            {
                MessageBox.Show("No se puede guardar. Asegúrese de que el Nombre, Apellido y el Total estén calculados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                bool fileExists = File.Exists(filePath);

                using (StreamWriter sw = new StreamWriter(filePath, true))
                {
                    if (!fileExists)
                    {
                        sw.WriteLine("DATE,FIRSTNAME,LASTNAME,TYPE,PILATES,KARATE,TRAINER,MONTHS,MFEE,TOTAL");
                    }

                    string fecha = DateTime.Now.ToString("dd/MM/yyyy");
                    string tipo = ObtenerTipoMembresia();
                    bool yoga = yogaCheckBox.Checked;
                    bool karate = karateCheckBox.Checked;
                    bool trainer = personalTrainerCheckBox.Checked;
                    string meses = monthsTextBox.Text;

                    decimal mfee = decimal.Parse(monthlyFeeLabel.Text.Replace("$", ""));
                    decimal total = decimal.Parse(totalFeeLabel.Text.Replace("$", ""));

                    sw.WriteLine($"{fecha},{firstNameTextBox.Text},{lastNameTextBox.Text},{tipo},{yoga},{karate},{trainer},{meses},{mfee},{total}");
                }

                MessageBox.Show("Transacción guardada exitosamente en:\n" + filePath, "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void formCalculator_Load(object sender, EventArgs e)
        {

        }
    }
}

