using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms; 
using System.IO;


namespace projetoJogo_IsabellaEMariaLucia
{
    public class Enemy: PictureBox
    {
        public int Velocidade { get; set; } = 30;
        
        public int Vida { get; set; } = 3;

        public Enemy(int x, int y)
        {
            BackColor = Color.Transparent;
            Size = new Size(200, 150);
            SizeMode = PictureBoxSizeMode.StretchImage;
            string caminhoimagem = Path.Combine(
                Application.StartupPath,
                "assets",
                "enemy.png");

            if (File.Exists(caminhoimagem))
            {
                Image= Image.FromFile(caminhoimagem);
            }
            else
            {
                BackColor = Color.Red;
            }

            Left = x;
            Top = y;
        }
        public virtual void Mover()
        {
            Left -= Velocidade;
        }
        public void ReceberDano(int dano = 1)
        {
            Vida -= dano;
        }
        public bool EstaMorto()
        {
            return Vida <= 0;
        }
        public bool SaiuDaTela()
        {
            return Left + Width < 0;
        }
    }
}
