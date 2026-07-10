namespace SevFunctions
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClickCounter_Click(object sender, EventArgs e)
        {
            FormClickC click = new FormClickC();
            click.Show();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            FormCalculator calc = new FormCalculator();
            calc.Show();
        }

        private void btnTimer_Click(object sender, EventArgs e)
        {
            FormTimer timer = new FormTimer();
            timer.Show();
        }
    }
}
