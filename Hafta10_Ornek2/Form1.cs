namespace Hafta10_Ornek2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            listBox1.Items.Add("silgi");
            progressBar1.Value += 1;
            label1.Text = "%" + progressBar1.Value.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
            timer3.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            timer3.Stop();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            timer3.Start();

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            listBox2.Items.Add("Kalem");
            progressBar2.Value += 1;
            if (progressBar2.Value == 100)
                timer3.Stop();


            
            label2.Text = "%"+progressBar2.Value.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            timer1.Start();
            timer3.Start();


        }
    }
}