namespace Monoploy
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
            Dice1 = new PictureBox();
            Dice2 = new PictureBox();
            player1 = new PictureBox();
            player3 = new PictureBox();
            player2 = new PictureBox();
            player4 = new PictureBox();
            txt_player = new Label();
            label1 = new Label();
            txt_money = new Label();
            btn_tester = new Button();
            btn_properties = new Button();
            btn_payjail = new Button();
            btn_cardjail = new Button();
            txt_jail = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)Dice1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Dice2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)player1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)player3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)player2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)player4).BeginInit();
            SuspendLayout();
            // 
            // Dice1
            // 
            Dice1.BackgroundImageLayout = ImageLayout.Stretch;
            Dice1.Image = Properties.Resources.Dice1;
            Dice1.Location = new Point(122, 549);
            Dice1.Name = "Dice1";
            Dice1.Size = new Size(50, 50);
            Dice1.SizeMode = PictureBoxSizeMode.StretchImage;
            Dice1.TabIndex = 0;
            Dice1.TabStop = false;
            Dice1.Click += RollDice;
            // 
            // Dice2
            // 
            Dice2.BackgroundImageLayout = ImageLayout.Stretch;
            Dice2.Image = Properties.Resources.Dice1;
            Dice2.Location = new Point(178, 549);
            Dice2.Name = "Dice2";
            Dice2.Size = new Size(50, 50);
            Dice2.SizeMode = PictureBoxSizeMode.StretchImage;
            Dice2.TabIndex = 1;
            Dice2.TabStop = false;
            Dice2.Click += RollDice;
            // 
            // player1
            // 
            player1.BackColor = Color.Red;
            player1.Location = new Point(800, 650);
            player1.Name = "player1";
            player1.Size = new Size(20, 20);
            player1.SizeMode = PictureBoxSizeMode.StretchImage;
            player1.TabIndex = 2;
            player1.TabStop = false;
            player1.Visible = false;
            // 
            // player3
            // 
            player3.BackColor = Color.Lime;
            player3.Location = new Point(800, 676);
            player3.Name = "player3";
            player3.Size = new Size(20, 20);
            player3.SizeMode = PictureBoxSizeMode.StretchImage;
            player3.TabIndex = 3;
            player3.TabStop = false;
            player3.Visible = false;
            // 
            // player2
            // 
            player2.BackColor = Color.Blue;
            player2.Location = new Point(827, 650);
            player2.Name = "player2";
            player2.Size = new Size(20, 20);
            player2.SizeMode = PictureBoxSizeMode.StretchImage;
            player2.TabIndex = 4;
            player2.TabStop = false;
            player2.Visible = false;
            // 
            // player4
            // 
            player4.BackColor = Color.Yellow;
            player4.Location = new Point(827, 676);
            player4.Name = "player4";
            player4.Size = new Size(20, 20);
            player4.SizeMode = PictureBoxSizeMode.StretchImage;
            player4.TabIndex = 5;
            player4.TabStop = false;
            player4.Visible = false;
            // 
            // txt_player
            // 
            txt_player.AutoSize = true;
            txt_player.BackColor = Color.Transparent;
            txt_player.Location = new Point(390, 110);
            txt_player.Name = "txt_player";
            txt_player.RightToLeft = RightToLeft.Yes;
            txt_player.Size = new Size(48, 15);
            txt_player.TabIndex = 6;
            txt_player.Text = "Player 1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(390, 134);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 7;
            label1.Text = "Money:";
            // 
            // txt_money
            // 
            txt_money.AutoSize = true;
            txt_money.BackColor = Color.Transparent;
            txt_money.Location = new Point(443, 134);
            txt_money.Name = "txt_money";
            txt_money.Size = new Size(37, 15);
            txt_money.TabIndex = 8;
            txt_money.Text = "$1500";
            // 
            // btn_tester
            // 
            btn_tester.Location = new Point(510, 372);
            btn_tester.Name = "btn_tester";
            btn_tester.Size = new Size(86, 23);
            btn_tester.TabIndex = 9;
            btn_tester.Text = "Test Jail";
            btn_tester.UseVisualStyleBackColor = true;
            btn_tester.Visible = false;
            btn_tester.Click += Test;
            // 
            // btn_properties
            // 
            btn_properties.Location = new Point(390, 152);
            btn_properties.Name = "btn_properties";
            btn_properties.Size = new Size(112, 23);
            btn_properties.TabIndex = 9;
            btn_properties.Text = "Owned Properties";
            btn_properties.UseVisualStyleBackColor = true;
            btn_properties.Click += PropertyList;
            // 
            // btn_payjail
            // 
            btn_payjail.Location = new Point(234, 552);
            btn_payjail.Name = "btn_payjail";
            btn_payjail.Size = new Size(75, 23);
            btn_payjail.TabIndex = 10;
            btn_payjail.Text = "Pay Free";
            btn_payjail.UseVisualStyleBackColor = true;
            btn_payjail.Visible = false;
            btn_payjail.Click += JailPay;
            // 
            // btn_cardjail
            // 
            btn_cardjail.Location = new Point(234, 576);
            btn_cardjail.Name = "btn_cardjail";
            btn_cardjail.Size = new Size(75, 23);
            btn_cardjail.TabIndex = 10;
            btn_cardjail.Text = "Card Free";
            btn_cardjail.UseVisualStyleBackColor = true;
            btn_cardjail.Visible = false;
            btn_cardjail.Click += JailCard;
            // 
            // txt_jail
            // 
            txt_jail.AutoSize = true;
            txt_jail.BackColor = Color.Transparent;
            txt_jail.Location = new Point(178, 531);
            txt_jail.Name = "txt_jail";
            txt_jail.RightToLeft = RightToLeft.Yes;
            txt_jail.Size = new Size(91, 15);
            txt_jail.TabIndex = 6;
            txt_jail.Text = "Jail Turns Left: 3";
            txt_jail.Visible = false;
            // 
            // button1
            // 
            button1.Location = new Point(510, 401);
            button1.Name = "button1";
            button1.Size = new Size(86, 23);
            button1.TabIndex = 9;
            button1.Text = "Test chance";
            button1.UseVisualStyleBackColor = true;
            button1.Visible = false;
            button1.Click += TestChance;
            // 
            // button2
            // 
            button2.Location = new Point(510, 430);
            button2.Name = "button2";
            button2.Size = new Size(86, 23);
            button2.TabIndex = 9;
            button2.Text = "Test Sets";
            button2.UseVisualStyleBackColor = true;
            button2.Visible = false;
            button2.Click += TestSets;
            // 
            // button3
            // 
            button3.Location = new Point(418, 430);
            button3.Name = "button3";
            button3.Size = new Size(86, 23);
            button3.TabIndex = 9;
            button3.Text = "Test Trades";
            button3.UseVisualStyleBackColor = true;
            button3.Visible = false;
            button3.Click += TestTrades;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Board;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(859, 711);
            Controls.Add(btn_cardjail);
            Controls.Add(btn_payjail);
            Controls.Add(btn_properties);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btn_tester);
            Controls.Add(txt_money);
            Controls.Add(label1);
            Controls.Add(txt_jail);
            Controls.Add(txt_player);
            Controls.Add(player4);
            Controls.Add(player2);
            Controls.Add(player3);
            Controls.Add(player1);
            Controls.Add(Dice2);
            Controls.Add(Dice1);
            MaximumSize = new Size(875, 750);
            MinimumSize = new Size(875, 750);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)Dice1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Dice2).EndInit();
            ((System.ComponentModel.ISupportInitialize)player1).EndInit();
            ((System.ComponentModel.ISupportInitialize)player3).EndInit();
            ((System.ComponentModel.ISupportInitialize)player2).EndInit();
            ((System.ComponentModel.ISupportInitialize)player4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public PictureBox Dice1;
        public PictureBox Dice2;
        private PictureBox player1;
        private PictureBox player3;
        private PictureBox player2;
        private PictureBox player4;
        private Label txt_player;
        private Label label1;
        private Label txt_money;
        private Button btn_tester;
        private Button btn_properties;
        private Button btn_payjail;
        private Button btn_cardjail;
        private Label txt_jail;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}
