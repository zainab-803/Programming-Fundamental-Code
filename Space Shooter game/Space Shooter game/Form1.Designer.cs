namespace Space_Shooter_game
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.playerShip = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.playerShip)).BeginInit();
            this.SuspendLayout();
            // 
            // playerShip
            // 
            this.playerShip.BackColor = System.Drawing.Color.Transparent;
            this.playerShip.Image = global::Space_Shooter_game.Properties.Resources.Futuristic_Red_and_Silver_Space_Fighter;
            this.playerShip.Location = new System.Drawing.Point(313, 315);
            this.playerShip.Name = "playerShip";
            this.playerShip.Size = new System.Drawing.Size(144, 123);
            this.playerShip.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.playerShip.TabIndex = 0;
            this.playerShip.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Space_Shooter_game.Properties.Resources.Vibrant_Blue_and_Purple_Cosmic_Battlefield;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.playerShip);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = " ";
            ((System.ComponentModel.ISupportInitialize)(this.playerShip)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox playerShip;
        private System.Windows.Forms.Timer timer1;
    }
}

