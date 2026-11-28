namespace FlappyBird
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picBird = new PictureBox();
            picPipeTop1 = new PictureBox();
            picPipeBottom1 = new PictureBox();
            picPipeBottom2 = new PictureBox();
            picPipeTop2 = new PictureBox();
            picGround = new PictureBox();
            lblScore = new Label();
            ((System.ComponentModel.ISupportInitialize)picBird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPipeTop1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPipeBottom1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPipeBottom2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPipeTop2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picGround).BeginInit();
            SuspendLayout();
            // 
            // picBird
            // 
            picBird.BackColor = Color.Gold;
            picBird.Location = new Point(80, 250);
            picBird.Name = "picBird";
            picBird.Size = new Size(40, 30);
            picBird.TabIndex = 0;
            picBird.TabStop = false;
            // 
            // picPipeTop1
            // 
            picPipeTop1.BackColor = Color.Green;
            picPipeTop1.Location = new Point(300, 0);
            picPipeTop1.Name = "picPipeTop1";
            picPipeTop1.Size = new Size(70, 200);
            picPipeTop1.TabIndex = 1;
            picPipeTop1.TabStop = false;
            // 
            // picPipeBottom1
            // 
            picPipeBottom1.BackColor = Color.Green;
            picPipeBottom1.Location = new Point(300, 350);
            picPipeBottom1.Name = "picPipeBottom1";
            picPipeBottom1.Size = new Size(70, 200);
            picPipeBottom1.TabIndex = 2;
            picPipeBottom1.TabStop = false;
            // 
            // picPipeBottom2
            // 
            picPipeBottom2.BackColor = Color.Green;
            picPipeBottom2.Location = new Point(550, 350);
            picPipeBottom2.Name = "picPipeBottom2";
            picPipeBottom2.Size = new Size(70, 200);
            picPipeBottom2.TabIndex = 3;
            picPipeBottom2.TabStop = false;
            // 
            // picPipeTop2
            // 
            picPipeTop2.BackColor = Color.Green;
            picPipeTop2.Location = new Point(550, 0);
            picPipeTop2.Name = "picPipeTop2";
            picPipeTop2.Size = new Size(70, 150);
            picPipeTop2.TabIndex = 4;
            picPipeTop2.TabStop = false;
            picPipeTop2.Click += pictureBox3_Click;
            // 
            // picGround
            // 
            picGround.BackColor = Color.SaddleBrown;
            picGround.Dock = DockStyle.Bottom;
            picGround.Location = new Point(0, 550);
            picGround.Name = "picGround";
            picGround.Size = new Size(500, 50);
            picGround.TabIndex = 5;
            picGround.TabStop = false;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblScore.Location = new Point(10, 10);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(76, 25);
            lblScore.TabIndex = 6;
            lblScore.Text = "Skor: 0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(500, 600);
            Controls.Add(lblScore);
            Controls.Add(picGround);
            Controls.Add(picPipeTop2);
            Controls.Add(picPipeBottom2);
            Controls.Add(picPipeBottom1);
            Controls.Add(picPipeTop1);
            Controls.Add(picBird);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Flappy Bird";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picBird).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPipeTop1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPipeBottom1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPipeBottom2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPipeTop2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picGround).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picBird;
        private PictureBox picPipeTop1;
        private PictureBox picPipeBottom1;
        private PictureBox picPipeBottom2;
        private PictureBox picPipeTop2;
        private PictureBox picGround;
        private Label lblScore;
    }
}
