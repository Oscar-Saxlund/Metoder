namespace Metoder
{
    public partial class Form1 : Form
    {
        int tal = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }



        private void strat()
        {
            if (pictureBox1.Visible == true)
            {
                pictureBox1.Visible = false;
            }
            else
            {
                pictureBox1.Visible = true;
            }
            tal = tal + 1;
            label1.Text = tal.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            strat();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            strat();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            strat();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            strat();
        }
    }
}
