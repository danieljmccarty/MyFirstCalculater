using System.Data;
namespace MyFirstCalculater
{
    public partial class Form1 : Form
    {
        public string currentCalculation = "";
        private string txtOutput;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_load(object sender, EventArgs e)
        {

        }


        // CLEAR
        private void button17_Click(object sender, EventArgs e)
        {
            currentCalculation = "";
            textBox2.Text = currentCalculation;
        }

        // EQUALS
        private void button14_Click(object sender, EventArgs e)
        {
            try
            {
                object resultCalc = new DataTable().Compute(currentCalculation, null);
                double value = Convert.ToDouble(resultCalc);
                currentCalculation = value.ToString();
                textBox2.Text = currentCalculation;
            }
            catch
            {
                txtOutput = "ERROR";
                currentCalculation = "ERROR";
                textBox2.Text = currentCalculation;
            }
        }

        // CLEAR ALL
        private void button18_Click(object sender, EventArgs e)
        {
            //1+1
            currentCalculation = "";
            textBox2.Text = currentCalculation;
        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            currentCalculation += "1";
            textBox2.Text = currentCalculation;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            currentCalculation += "2";
            textBox2.Text = currentCalculation;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            currentCalculation += "3";
            textBox2.Text = currentCalculation;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            currentCalculation += "4";
            textBox2.Text = currentCalculation;
        }
        private void button5_Click(object sender, EventArgs e)
        {
            currentCalculation += "5";
            textBox2.Text = currentCalculation;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            currentCalculation += "6";
            textBox2.Text = currentCalculation;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            currentCalculation += "7";
            textBox2.Text = currentCalculation;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            currentCalculation += "8";
            textBox2.Text = currentCalculation;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            currentCalculation += "9";
            textBox2.Text = currentCalculation;
        }

        private void button19_Click(object sender, EventArgs e)
        {
            currentCalculation = "0";
            textBox2.Text = currentCalculation;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            currentCalculation += ".";
            textBox2.Text = currentCalculation;
        }

        private void button20_Click(object sender, EventArgs e)
        {
            currentCalculation += "/";
            textBox2.Text = currentCalculation;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            currentCalculation += "-";
            textBox2.Text = currentCalculation;
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            currentCalculation += "+";
            textBox2.Text = currentCalculation;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            currentCalculation += "*";
            textBox2.Text = currentCalculation;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            currentCalculation += "%";
            textBox2.Text = currentCalculation;
        }
    }
}