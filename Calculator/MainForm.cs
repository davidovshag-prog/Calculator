namespace Calculator
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private double GetNumber(TextBox box)
        {
            if (double.TryParse(box.Text, out double number))
                return number;
            else
            {
                MessageBox.Show("Будь ласка, введіть число!");
                return 0;
            }
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            double a = GetNumber(txtNum1);
            double b = GetNumber(txtNum2);
            lblResult.Text = "Результат: " + (a + b);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            double a = GetNumber(txtNum1);
            double b = GetNumber(txtNum2);
            lblResult.Text = "Результат: " + (a - b);
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            double a = GetNumber(txtNum1);
            double b = GetNumber(txtNum2);
            lblResult.Text = "Результат: " + (a * b);
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            double a = GetNumber(txtNum1);
            double b = GetNumber(txtNum2);

            if (b == 0)
                MessageBox.Show("На нуль ділити не можна!");
            else
                lblResult.Text = "Результат: " + (a / b);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNum1.Clear();
            txtNum2.Clear();
            lblResult.Text = "Результат:";
        }

        private void txtNum1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
