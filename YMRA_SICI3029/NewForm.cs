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
using Microsoft.VisualBasic.FileIO;


namespace YMRA_SICI3029
{
    public partial class NewForm : Form
    {
        public NewForm()
        {
            InitializeComponent();
        }

        private void NewForm_Load(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                return;
            }
            revenueLabel.Text = "Total revenue: ";
            try
            {
                string selectedType = comboBox1.Text;
                decimal total = TotalRevenue(selectedType);

                revenueLabel.Text = selectedType + " revenue: " + total.ToString("C2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read the transactions:\n" + ex.Message);
            }
        }

        private decimal TotalRevenue(string selectedType)
        {
            string path = @"C:\HealthClub\MembershipFeeFile.txt";
            List<decimal> amounts = new List<decimal>();

            using (TextFieldParser reader = new TextFieldParser(path))
            {
                reader.SetDelimiters(",");
                reader.HasFieldsEnclosedInQuotes = true;
                if (!reader.EndOfData)
                {
                    reader.ReadFields();
                }
                while (!reader.EndOfData) 
                {
                    string[] row = reader.ReadFields();
                    if (row == null || row.Length != 10)
                    {
                        throw new InvalidDataException("Expected 10 columns.");
                    }
                    if (row[3].Trim() == selectedType)
                    {
                        decimal amount;
                        if (!decimal.TryParse(row[9],NumberStyles.Number, CultureInfo.InvariantCulture, out amount)){
                            throw new InvalidDataException("Invalid transaction total.");
                        }

                        amounts.Add(amount);
                    }
                }
            }
       
            decimal total = 0m;
            foreach (decimal amount in amounts)
            {
                total += amount;
            }
            return total;
            }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
