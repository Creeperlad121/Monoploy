namespace Monoploy
{
    partial class Form2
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
            cmb_number = new ComboBox();
            label1 = new Label();
            grp_tokens = new GroupBox();
            img_Ship = new PictureBox();
            img_Man = new PictureBox();
            img_WheelBurrow = new PictureBox();
            img_Guitar = new PictureBox();
            img_Hat = new PictureBox();
            img_Boot = new PictureBox();
            img_Car = new PictureBox();
            btn_next = new Button();
            grp_tokens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)img_Ship).BeginInit();
            ((System.ComponentModel.ISupportInitialize)img_Man).BeginInit();
            ((System.ComponentModel.ISupportInitialize)img_WheelBurrow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)img_Guitar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)img_Hat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)img_Boot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)img_Car).BeginInit();
            SuspendLayout();
            // 
            // cmb_number
            // 
            cmb_number.FormattingEnabled = true;
            cmb_number.Location = new Point(128, 34);
            cmb_number.Name = "cmb_number";
            cmb_number.Size = new Size(124, 23);
            cmb_number.TabIndex = 0;
            cmb_number.Text = "2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(176, 16);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 1;
            label1.Text = "Number of players";
            // 
            // grp_tokens
            // 
            grp_tokens.Controls.Add(img_Ship);
            grp_tokens.Controls.Add(img_Man);
            grp_tokens.Controls.Add(img_WheelBurrow);
            grp_tokens.Controls.Add(img_Guitar);
            grp_tokens.Controls.Add(img_Hat);
            grp_tokens.Controls.Add(img_Boot);
            grp_tokens.Controls.Add(img_Car);
            grp_tokens.Location = new Point(12, 62);
            grp_tokens.Name = "grp_tokens";
            grp_tokens.Size = new Size(456, 237);
            grp_tokens.TabIndex = 2;
            grp_tokens.TabStop = false;
            grp_tokens.Text = "Tokens";
            grp_tokens.Visible = false;
            // 
            // img_Ship
            // 
            img_Ship.Image = Properties.Resources.Ship;
            img_Ship.Location = new Point(116, 22);
            img_Ship.Name = "img_Ship";
            img_Ship.Size = new Size(104, 97);
            img_Ship.SizeMode = PictureBoxSizeMode.StretchImage;
            img_Ship.TabIndex = 10;
            img_Ship.TabStop = false;
            // 
            // img_Man
            // 
            img_Man.Image = Properties.Resources.Man;
            img_Man.Location = new Point(336, 22);
            img_Man.Name = "img_Man";
            img_Man.Size = new Size(104, 97);
            img_Man.SizeMode = PictureBoxSizeMode.StretchImage;
            img_Man.TabIndex = 9;
            img_Man.TabStop = false;
            // 
            // img_WheelBurrow
            // 
            img_WheelBurrow.Image = Properties.Resources.WheelBurrow;
            img_WheelBurrow.Location = new Point(226, 125);
            img_WheelBurrow.Name = "img_WheelBurrow";
            img_WheelBurrow.Size = new Size(104, 97);
            img_WheelBurrow.SizeMode = PictureBoxSizeMode.StretchImage;
            img_WheelBurrow.TabIndex = 8;
            img_WheelBurrow.TabStop = false;
            // 
            // img_Guitar
            // 
            img_Guitar.Image = Properties.Resources.Guitar;
            img_Guitar.Location = new Point(226, 22);
            img_Guitar.Name = "img_Guitar";
            img_Guitar.Size = new Size(104, 97);
            img_Guitar.SizeMode = PictureBoxSizeMode.StretchImage;
            img_Guitar.TabIndex = 7;
            img_Guitar.TabStop = false;
            // 
            // img_Hat
            // 
            img_Hat.Image = Properties.Resources.Hat;
            img_Hat.Location = new Point(116, 125);
            img_Hat.Name = "img_Hat";
            img_Hat.Size = new Size(104, 97);
            img_Hat.SizeMode = PictureBoxSizeMode.StretchImage;
            img_Hat.TabIndex = 6;
            img_Hat.TabStop = false;
            // 
            // img_Boot
            // 
            img_Boot.Image = Properties.Resources.Boot;
            img_Boot.Location = new Point(6, 125);
            img_Boot.Name = "img_Boot";
            img_Boot.Size = new Size(104, 97);
            img_Boot.SizeMode = PictureBoxSizeMode.StretchImage;
            img_Boot.TabIndex = 5;
            img_Boot.TabStop = false;
            // 
            // img_Car
            // 
            img_Car.Image = Properties.Resources.Car;
            img_Car.Location = new Point(6, 22);
            img_Car.Name = "img_Car";
            img_Car.Size = new Size(104, 97);
            img_Car.SizeMode = PictureBoxSizeMode.StretchImage;
            img_Car.TabIndex = 3;
            img_Car.TabStop = false;
            // 
            // btn_next
            // 
            btn_next.Location = new Point(267, 33);
            btn_next.Name = "btn_next";
            btn_next.Size = new Size(75, 23);
            btn_next.TabIndex = 3;
            btn_next.Text = "Continue";
            btn_next.UseVisualStyleBackColor = true;
            btn_next.Click += NumberofPlayers;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 311);
            Controls.Add(btn_next);
            Controls.Add(label1);
            Controls.Add(cmb_number);
            Controls.Add(grp_tokens);
            MaximumSize = new Size(500, 350);
            MinimumSize = new Size(500, 350);
            Name = "Form2";
            Text = "Form2";
            grp_tokens.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)img_Ship).EndInit();
            ((System.ComponentModel.ISupportInitialize)img_Man).EndInit();
            ((System.ComponentModel.ISupportInitialize)img_WheelBurrow).EndInit();
            ((System.ComponentModel.ISupportInitialize)img_Guitar).EndInit();
            ((System.ComponentModel.ISupportInitialize)img_Hat).EndInit();
            ((System.ComponentModel.ISupportInitialize)img_Boot).EndInit();
            ((System.ComponentModel.ISupportInitialize)img_Car).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmb_number;
        private Label label1;
        private GroupBox grp_tokens;
        private PictureBox img_Car;
        private PictureBox img_Ship;
        private PictureBox img_Man;
        private PictureBox img_WheelBurrow;
        private PictureBox img_Guitar;
        private PictureBox img_Hat;
        private PictureBox img_Boot;
        private Button btn_next;
    }
}