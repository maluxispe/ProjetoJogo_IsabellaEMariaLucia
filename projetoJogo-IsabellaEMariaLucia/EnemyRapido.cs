using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;


namespace projetoJogo_IsabellaEMariaLucia
{
    public class EnemyRapido: Enemy
    {
        private int direcaoVertical = 1;
        public EnemyRapido(int x, int y): base(x,y)
        {
            Velocidade = 50;
            Vida = 1;
            Size = new Size(100,75);
        }
        public override void Mover()
        {
            base.Mover();

            Top += direcaoVertical * 3;
            if(Top <= 0 || Top + Height >= Parent.ClientSize.Height)
            {
                direcaoVertical *= -1;
            }
        }
    }
}
