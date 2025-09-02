namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private JanKen janKen;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Hello! world");
            janKen = new JanKen();
            textBox1.Text = "‚¶‚á‚ñ‚¯‚ñ‚·‚é‚æ";
            ButtonRock.Text = Hand.Rock.ToString();
            ButtonScissors.Text = Hand.Scissors.ToString();
            buttonPaper.Text = Hand.Paper.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = janKen.RunJanken(Hand.Rock);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = janKen.RunJanken(Hand.Scissors);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = janKen.RunJanken(Hand.Paper);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
