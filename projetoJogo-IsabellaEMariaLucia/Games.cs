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
    public partial class Games : Form
    {
        private Player jogador;
        private List<Enemy> inimigos = new List<Enemy>();
        private Random random = new Random();
        private int contadorSpawn = 0;
        private int points = 0;
        private int vinidead = 0;

        public Games()
        {
            InitializeComponent();
            IniciarJogo();
        }
        private void IniciarJogo()
        {
            //instalar um objeto player
            jogador = new Player();
            //Definir uma posição para o jogador
            jogador.Location = new Point(50, 340);//primeiro largura e depois altura
            //adicionar o Player no formulário
            Controls.Add(jogador);

            //ativa a verificação de teclas pressionadas
            KeyPreview = true;
            //quando a tecla for pressionada, executa o método key_Donw
            KeyDown += Games_KeyDown;

        }

        private void Games_KeyDown(object sender, KeyEventArgs e)
        {
            //executa o método mover e passa a tecla pressionada
            jogador.Mover(e.KeyCode, ClientSize.Width, ClientSize.Height);
            if (e.KeyCode == Keys.Space)
            {
                Bullet disparo = jogador.Atirar();
                Controls.Add(disparo);
            }
        }

        private void CriarInimigo()
        {
            int x = ClientSize.Width;
            int y = random.Next(0, ClientSize.Height - 100);

            Enemy inimigo;
            

            if (random.Next(0, 100) < 30)
            {
                inimigo = new EnemyRapido(x, y);
         
            }
            else
            {
                inimigo = new Enemy(x, y);
            }

            inimigos.Add(inimigo);
            Controls.Add(inimigo);
        }

        private void RemoverInimigo(Enemy inimigo)
        {
            Controls.Remove(inimigo);
            inimigos.Remove(inimigo);
            inimigo.Dispose();
        }

        private void RemoverBala(Bullet bala)
        {
            Controls.Remove(bala);
            jogador.Balas.Remove(bala);
            bala.Dispose();
        }


        private void Games_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            for (int i = jogador.Balas.Count - 1; i >= 0; i--)
            {
                Bullet disparo = jogador.Balas[i];
                disparo.Mover();

                if (disparo.SaiuDaTela())
                {
                    RemoverBala(disparo);
                }
            }

            contadorSpawn++;
            if (contadorSpawn >= 50)
            {
                CriarInimigo();
                contadorSpawn = 0;
            }

            for (int i = inimigos.Count - 1; i >= 0; i--)
            {
                Enemy inimigo = inimigos[i];
                inimigo.Mover();

                if (inimigo.SaiuDaTela())
                {
                    RemoverInimigo(inimigo);
                    continue;
                }
                for (int j = jogador.Balas.Count - 1; j >= 0; j--)
                {
                    Bullet disparo = jogador.Balas[j];
                    if (disparo.Bounds.IntersectsWith(inimigo.Bounds))
                    {
                        inimigo.ReceberDano();
                        RemoverBala(disparo);
                        break;
                    }
                    
                }
                if (inimigo.EstaMorto())
                {
                    RemoverInimigo(inimigo);

                    if (inimigo is EnemyRapido)
                    {
                        points += 100;
                        vinidead += 1;
                        lbl_points.Text = points.ToString();
                        lbl_vinidead.Text = vinidead.ToString();
                    }
                    else{
                        points += 50;
                        vinidead += 1;
                        lbl_points.Text = points.ToString();
                        lbl_vinidead.Text = vinidead.ToString();
                    }
                    continue;
                }

                if (inimigo.Bounds.IntersectsWith(jogador.Bounds))
                {
                    jogador.Vida--;
                    RemoverInimigo(inimigo);
                    lbl_vidaSabrina.Text = jogador.Vida.ToString();

                    if (jogador.Vida <= 0)
                    {
                        timer1.Stop();
                        Perdeu perdeu = new Perdeu();
                        perdeu.Show();
                        this.Close();

                    }
                }
                if (points >= 500)
                {
                    timer1.Stop();
                    Ganhou ganhou = new Ganhou();
                    ganhou.Show();
                    this.Close();
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
