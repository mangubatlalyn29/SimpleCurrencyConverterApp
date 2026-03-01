using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        String curFrom = "";
        String curTo = "";

        object[] currencies = new object[] { "PHP", "USD", "EUR", "CAN" };

        Dictionary<String, Dictionary<String, double>> exchangeRates = new Dictionary<String, Dictionary<String, double>>()
        {
            {"PHP", new Dictionary<string, double>(){
                        {"USD", 0.017},
                        {"EUR", 0.015},
                        {"CAN", 0.024}
              }
            },
            {"USD", new Dictionary<string, double>(){
                        {"PHP", 57.56},
                        {"EUR", 0.85},
                        {"CAN", 1.37}
              }
            },
            {"EUR", new Dictionary<string, double>(){
                        {"PHP", 67.95},
                        {"USD", 1.18},
                        {"CAN", 1.61}
              }
            },
            {"CAN", new Dictionary<string, double>(){
                        {"PHP", 42.11},
                        {"USD", 0.73},
                        {"EUR", 0.62}
              }
            }

        };
        

        public double getRate(String from, String to)
        {
            return exchangeRates[from][to];
        }

        public String getCurrencySymbol(String currency)
        {
            switch (currency)
            {
                case "PHP":
                    return "₱";
                case "USD":
                    return "$";
                case "EUR":
                    return "€";
                case "CAN":
                    return "$";
                default:
                    return "";
            }
        }

        public double convert(String from, String to, double amount)
        {
            double rate = getRate(from, to);
            return amount * rate;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
           curFromInput.SelectedItem = "PHP";
           curToInput.SelectedItem = "USD";
        }


        private void curFromInput_SelectedIndexChanged(object sender, EventArgs e)
        {

            curFrom = curFromInput.SelectedItem.ToString();

            curToInput.Items.Clear();
            curToInput.Items.AddRange(currencies);
            curToInput.Items.Remove(curFrom);

            if (curFrom == curTo)
            {
                curToInput.SelectedIndex = 0;
            }
        }

        private void curToInput_SelectedIndexChanged(object sender, EventArgs e)
        {
            curTo = curToInput.SelectedItem.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            try
            {
                amountDisplay.Text = getCurrencySymbol(curFrom) + amountInput.Text;
                curToDisplay.Text = curTo;
                curFromDisplay.Text = curFrom;
                convertedAmountDisplay.Text = getCurrencySymbol(curTo) + convert(curFrom, curTo, double.Parse(amountInput.Text)).ToString(); }
            catch(Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
        }
    }
}
