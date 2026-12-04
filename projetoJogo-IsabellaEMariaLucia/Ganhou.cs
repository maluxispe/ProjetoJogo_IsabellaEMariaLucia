using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using WMPLib;

namespace projetoJogo_IsabellaEMariaLucia
{
    public partial class Ganhou : Form
    {
        public Ganhou()
        {
            InitializeComponent();
            var player = new WindowsMediaPlayer();
            player.URL = Path.Combine(Application.StartupPath, "musics", "juno.mp3");
            player.controls.play();

        }

        private void Ganhou_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 inicio = new Form1();
            inicio.Show();
            this.Close();
        }
    }
}
