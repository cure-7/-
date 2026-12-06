using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace квизуал
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ButtonClick(object sender, EventArgs e)
        {
            var currentButton = sender as Button;
            textBox1.Text += currentButton.Text;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            var d = new DataTable();
            textBox1.Text = d.Compute(textBox1.Text, "").ToString();
        }

        private void button16_Click(object sender, EventArgs e)
        {
        }

        private void ButtonClick1(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(textBox1.Text);
            double b = Convert.ToDouble(textBox1.Text);

            double result = a * b / 100;

            textBox1.Text = result.ToString();
        }
    }
}
