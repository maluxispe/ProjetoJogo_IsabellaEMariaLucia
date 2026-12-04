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
    public partial class Perdeu : Form
    {
        public Perdeu()
        {
            InitializeComponent();
            var player = new WindowsMediaPlayer();
            player.URL = Path.Combine(Application.StartupPath, "musics", "manchild.mp3");
            player.controls.play();

        }

        private void button1_Click(object sender, EventArgs e)
        { 
            Games jogo = new Games();
            jogo.Show();
            this.Close();
        }
    }
}
