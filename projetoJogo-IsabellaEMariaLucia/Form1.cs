
using System.Numerics;


namespace projetoJogo_IsabellaEMariaLucia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void btn_jogar_Click(object sender, EventArgs e)
        {

            Missão game = new Missão();
            game.Show();
            this.Hide();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
