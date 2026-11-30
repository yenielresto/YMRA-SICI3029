using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace YMRA_SICI3029
{
    public partial class CalculatorForm : Form
    {
        private int months;
        private int monthlyFee;
        private int totalCost;
        private string membershipType;

        private const string transactionFolder = @"C:\HealthClub";
        private const string transactionFile = @"C:\HealthClub\MembershipFeeFile.txt";


        public CalculatorForm()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void MonthlyFeeLabel_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (CalculateFees())
            {
                Output(monthlyFee, totalCost);
            }

        }
        private bool CalculateFees()
        {
            //int saMonthlyFee = 40;
            //int childMonthlyFee = 20;
            //int studentMonthlyFee = 25;
            //int seniorMonthlyFee = 30;

            //int pilatesMonthlyFee = 30;
            //int karateMonthlyFee = 10;
            //int personalTrainingMonthlyFee = 50;


            monthlyLabel.Text = string.Empty;
            resultLabel.Text = string.Empty;


            if (FirstNameTB.Text == "" || LastNameTB.Text == "")
            {
                MessageBox.Show("Please enter your first and last name.");
                return false;
            }

            if (!int.TryParse(MonthsTextbox.Text, out months) || months < 1 || months > 24)
            {
                MessageBox.Show("Please enter a valid number of months (1-24).");
                return false;
            }


            {
                if (StudentRadioButton.Checked)
                {
                    membershipType = "Student";
                    monthlyFee = 25;
                }
                else if (SeniorRadioButton.Checked)
                {
                    membershipType = "Senior";
                    monthlyFee = 30;
                }
                else if (ChildRadioButton.Checked)
                {

                    membershipType = "Child";
                    monthlyFee = 20;
                }
                else if (saRadioButton.Checked)
                {
                    membershipType = "Adult";
                    monthlyFee = 40;
                }
                else
                {
                    MessageBox.Show("Please select a membership type.");
                    return false;

                }
                //Optional

                if (PilatesCheckBox.Checked)
                {
                    monthlyFee += 30;
                }
                if (KarateCheckBox.Checked)
                {
                    monthlyFee += 10;
                }
                if (PersonalTrainingCheckBox.Checked)
                {
                    monthlyFee += 50;
                }

                totalCost = monthlyFee * months;
                return true;


            }

        }



        private void Output(int monthlyFee, int totalCost)
        {
            monthlyLabel.Text = monthlyFee.ToString("C2");
            resultLabel.Text = totalCost.ToString("C2");

        }



        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            Clear();

        }
        private void Clear()
        {
            this.MonthsTextbox.Clear();
            this.FirstNameTB.Clear();
            this.LastNameTB.Clear();
            this.monthlyLabel.Text = "";
            this.resultLabel.Text = "";
            saRadioButton.Checked = false;
            StudentRadioButton.Checked = false;
            SeniorRadioButton.Checked = false;
            ChildRadioButton.Checked = false;
            PilatesCheckBox.Checked = false;
            KarateCheckBox.Checked = false;
            PersonalTrainingCheckBox.Checked = false;
            FirstNameTB.Focus();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Saved");
            SaveTransaction();
        }
        private void SaveTransaction()
        {
            if (!CalculateFees())
            {
                return;

            }
            Output(monthlyFee, totalCost);

            string date = DateTime.Now.ToString("dd/MM/yyyy");
            string line = date + "," +
                CsvName(FirstNameTB.Text) + "," +
                CsvName(LastNameTB.Text) + "," +
                membershipType + "," +
                PilatesCheckBox.Checked + "," +
                KarateCheckBox.Checked + "," +
                PersonalTrainingCheckBox.Checked + "," +
                months + "," +
                monthlyFee + "," +
                totalCost;
            try
            {
                Directory.CreateDirectory(transactionFolder);
                if (!File.Exists(transactionFile))
                {
                    using (StreamWriter writer = File.CreateText(transactionFile))
                    {
                        writer.WriteLine("DATE,FIRSTNAME,LASTNAME,TYPE,PILATES,KARATE,TRAINER,MONTHS,MFEE,TOTAL");
                        writer.WriteLine(line);
                    }
                }
                else
                {
                    using (StreamWriter writer = File.AppendText(transactionFile))
                    {
                        writer.WriteLine(line);
                    }
                }
                MessageBox.Show("Transaction saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string CsvName(string name)
        {
            return "\"" + name.Trim().Replace("\"", "\"\"") + "\"";
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

        }


        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            string selectedFile = openFileDialog1.FileName;
            MessageBox.Show("Openning Excel with:\n" + selectedFile);
            try
            {
                Type excelType = Type.GetTypeFromProgID("Excel.Application");
                if (excelType == null)
                {
                    MessageBox.Show("Excel not found");
                    return;
                }
                dynamic excel = Activator.CreateInstance(excelType);
                excel.Visible = true;
                excel.Workbooks.OpenText(selectedFile,
                    Origin: 65001, DataType: 1, Comma: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Can't be opened" + ex.Message);
            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}