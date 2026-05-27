namespace laba3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            double x, a, y;

          
            if (double.TryParse(textBox1.Text, out a) && double.TryParse(textBox2.Text, out x))
            {
           
                if (checkBox1.Checked)
                {
              
                    if (radioButton1.Checked)
                        y = x * Math.Sin(x + 4);
                    else if (radioButton2.Checked)
                        y = Math.Log(4 * Math.Pow(x, 2) + 1); 
                    else
                        y = Math.Log(Math.Pow(5 + Math.Pow(x, 2), 1.0 / 5.0));
                }
                else
                {
                  
                    if (x <= 0)
                        y = x * Math.Sin(x + 4);
                    else if (x > 0 && x <= a)
                        y = Math.Log(4 * Math.Pow(x, 2) + 1);
                    else
                        y = Math.Log(Math.Pow(5 + Math.Pow(x, 2), 1.0 / 5.0));
                }

             
                textBox3.Text = y.ToString("F4");
            }
            else
            {
             
                MessageBox.Show("Введите корректные числа А и Х", "Ошибка ввода",
                                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
             groupBox1.Enabled = checkBox1.Checked; 
        }
    }
}
