namespace projetoJogo_IsabellaEMariaLucia
{
    partial class Games
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Games));
            timer1 = new System.Windows.Forms.Timer(components);
            vidaSabrinaImg = new PictureBox();
            pointsImg = new PictureBox();
            vinideadImg = new PictureBox();
            lbl_vidaSabrina = new Label();
            lbl_points = new Label();
            lbl_vinidead = new Label();
            ((System.ComponentModel.ISupportInitialize)vidaSabrinaImg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pointsImg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)vinideadImg).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // vidaSabrinaImg
            // 
            vidaSabrinaImg.BackColor = Color.Transparent;
            vidaSabrinaImg.Image = (Image)resources.GetObject("vidaSabrinaImg.Image");
            vidaSabrinaImg.Location = new Point(52, 28);
            vidaSabrinaImg.Margin = new Padding(2);
            vidaSabrinaImg.Name = "vidaSabrinaImg";
            vidaSabrinaImg.Size = new Size(105, 45);
            vidaSabrinaImg.SizeMode = PictureBoxSizeMode.Zoom;
            vidaSabrinaImg.TabIndex = 0;
            vidaSabrinaImg.TabStop = false;
            vidaSabrinaImg.Click += pictureBox1_Click;
            // 
            // pointsImg
            // 
            pointsImg.BackColor = Color.Transparent;
            pointsImg.Image = (Image)resources.GetObject("pointsImg.Image");
            pointsImg.Location = new Point(882, 28);
            pointsImg.Margin = new Padding(2);
            pointsImg.Name = "pointsImg";
            pointsImg.Size = new Size(105, 45);
            pointsImg.SizeMode = PictureBoxSizeMode.Zoom;
            pointsImg.TabIndex = 1;
            pointsImg.TabStop = false;
            // 
            // vinideadImg
            // 
            vinideadImg.BackColor = Color.Transparent;
            vinideadImg.Image = (Image)resources.GetObject("vinideadImg.Image");
            vinideadImg.Location = new Point(1108, 28);
            vinideadImg.Margin = new Padding(2);
            vinideadImg.Name = "vinideadImg";
            vinideadImg.Size = new Size(105, 45);
            vinideadImg.SizeMode = PictureBoxSizeMode.Zoom;
            vinideadImg.TabIndex = 2;
            vinideadImg.TabStop = false;
            // 
            // lbl_vidaSabrina
            // 
            lbl_vidaSabrina.AutoSize = true;
            lbl_vidaSabrina.BackColor = Color.Transparent;
            lbl_vidaSabrina.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_vidaSabrina.ForeColor = SystemColors.ActiveCaptionText;
            lbl_vidaSabrina.Location = new Point(153, 36);
            lbl_vidaSabrina.Margin = new Padding(2, 0, 2, 0);
            lbl_vidaSabrina.Name = "lbl_vidaSabrina";
            lbl_vidaSabrina.Size = new Size(44, 31);
            lbl_vidaSabrina.TabIndex = 3;
            lbl_vidaSabrina.Text = "10";
            // 
            // lbl_points
            // 
            lbl_points.AutoSize = true;
            lbl_points.BackColor = Color.Transparent;
            lbl_points.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_points.ForeColor = SystemColors.ActiveCaptionText;
            lbl_points.Location = new Point(991, 36);
            lbl_points.Margin = new Padding(2, 0, 2, 0);
            lbl_points.Name = "lbl_points";
            lbl_points.Size = new Size(29, 31);
            lbl_points.TabIndex = 4;
            lbl_points.Text = "0";
            // 
            // lbl_vinidead
            // 
            lbl_vinidead.AutoSize = true;
            lbl_vinidead.BackColor = Color.Transparent;
            lbl_vinidead.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_vinidead.ForeColor = SystemColors.ActiveCaptionText;
            lbl_vinidead.Location = new Point(1217, 36);
            lbl_vinidead.Margin = new Padding(2, 0, 2, 0);
            lbl_vinidead.Name = "lbl_vinidead";
            lbl_vinidead.Size = new Size(29, 31);
            lbl_vinidead.TabIndex = 5;
            lbl_vinidead.Text = "0";
            // 
            // Games
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 208, 213);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1370, 749);
            Controls.Add(lbl_vinidead);
            Controls.Add(lbl_points);
            Controls.Add(lbl_vidaSabrina);
            Controls.Add(vinideadImg);
            Controls.Add(pointsImg);
            Controls.Add(vidaSabrinaImg);
            Margin = new Padding(2);
            Name = "Games";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Jogo";
            Load += Games_Load;
            KeyDown += Games_KeyDown;
            ((System.ComponentModel.ISupportInitialize)vidaSabrinaImg).EndInit();
            ((System.ComponentModel.ISupportInitialize)pointsImg).EndInit();
            ((System.ComponentModel.ISupportInitialize)vinideadImg).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private PictureBox vidaSabrinaImg;
        private PictureBox pointsImg;
        private PictureBox vinideadImg;
        private Label lbl_vidaSabrina;
        private Label lbl_points;
        private Label lbl_vinidead;
    }
}