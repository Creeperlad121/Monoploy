namespace Monoploy
{
    partial class Form5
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
            list_properties = new ListBox();
            btn_bank = new Button();
            btn_player1 = new Button();
            btn_player2 = new Button();
            btn_player3 = new Button();
            btn_player4 = new Button();
            pic_card = new PictureBox();
            pnl_price = new Panel();
            txt_rent7 = new Label();
            txt_rent5 = new Label();
            txt_rent6 = new Label();
            txt_rent4 = new Label();
            txt_rent3 = new Label();
            txt_rent2 = new Label();
            txt_rent1 = new Label();
            btn_buy = new Button();
            btn_sell = new Button();
            btn_trade = new Button();
            label2 = new Label();
            txt_p4value = new Label();
            txt_p3value = new Label();
            txt_p2value = new Label();
            txt_p1value = new Label();
            txt_p4money = new Label();
            txt_p3money = new Label();
            txt_p2money = new Label();
            txt_p1money = new Label();
            btn_bankrupt = new Button();
            btn_check = new Button();
            btn_close = new Button();
            ((System.ComponentModel.ISupportInitialize)pic_card).BeginInit();
            pnl_price.SuspendLayout();
            SuspendLayout();
            // 
            // list_properties
            // 
            list_properties.FormattingEnabled = true;
            list_properties.ItemHeight = 15;
            list_properties.Location = new Point(12, 44);
            list_properties.Name = "list_properties";
            list_properties.Size = new Size(187, 379);
            list_properties.TabIndex = 0;
            list_properties.SelectedIndexChanged += PropertySelect;
            // 
            // btn_bank
            // 
            btn_bank.Location = new Point(12, 12);
            btn_bank.Name = "btn_bank";
            btn_bank.Size = new Size(75, 23);
            btn_bank.TabIndex = 1;
            btn_bank.Text = "Bank";
            btn_bank.UseVisualStyleBackColor = true;
            btn_bank.Click += ChangePlayer;
            // 
            // btn_player1
            // 
            btn_player1.Location = new Point(93, 12);
            btn_player1.Name = "btn_player1";
            btn_player1.Size = new Size(75, 23);
            btn_player1.TabIndex = 1;
            btn_player1.Text = "Player 1";
            btn_player1.UseVisualStyleBackColor = true;
            btn_player1.Click += ChangePlayer;
            // 
            // btn_player2
            // 
            btn_player2.Location = new Point(174, 12);
            btn_player2.Name = "btn_player2";
            btn_player2.Size = new Size(75, 23);
            btn_player2.TabIndex = 1;
            btn_player2.Text = "Player 2";
            btn_player2.UseVisualStyleBackColor = true;
            btn_player2.Click += ChangePlayer;
            // 
            // btn_player3
            // 
            btn_player3.Location = new Point(255, 12);
            btn_player3.Name = "btn_player3";
            btn_player3.Size = new Size(75, 23);
            btn_player3.TabIndex = 1;
            btn_player3.Text = "Player 3";
            btn_player3.UseVisualStyleBackColor = true;
            btn_player3.Visible = false;
            btn_player3.Click += ChangePlayer;
            // 
            // btn_player4
            // 
            btn_player4.Location = new Point(336, 12);
            btn_player4.Name = "btn_player4";
            btn_player4.Size = new Size(75, 23);
            btn_player4.TabIndex = 1;
            btn_player4.Text = "Player 4";
            btn_player4.UseVisualStyleBackColor = true;
            btn_player4.Visible = false;
            btn_player4.Click += ChangePlayer;
            // 
            // pic_card
            // 
            pic_card.Image = Properties.Resources._0_1;
            pic_card.Location = new Point(205, 41);
            pic_card.Name = "pic_card";
            pic_card.Size = new Size(347, 299);
            pic_card.TabIndex = 2;
            pic_card.TabStop = false;
            // 
            // pnl_price
            // 
            pnl_price.BackColor = Color.White;
            pnl_price.Controls.Add(txt_rent7);
            pnl_price.Controls.Add(txt_rent5);
            pnl_price.Controls.Add(txt_rent6);
            pnl_price.Controls.Add(txt_rent4);
            pnl_price.Controls.Add(txt_rent3);
            pnl_price.Controls.Add(txt_rent2);
            pnl_price.Controls.Add(txt_rent1);
            pnl_price.Location = new Point(339, 117);
            pnl_price.Name = "pnl_price";
            pnl_price.Size = new Size(47, 145);
            pnl_price.TabIndex = 9;
            // 
            // txt_rent7
            // 
            txt_rent7.AutoSize = true;
            txt_rent7.Location = new Point(0, 130);
            txt_rent7.Name = "txt_rent7";
            txt_rent7.Size = new Size(19, 15);
            txt_rent7.TabIndex = 0;
            txt_rent7.Text = "$2";
            // 
            // txt_rent5
            // 
            txt_rent5.AutoSize = true;
            txt_rent5.Location = new Point(0, 85);
            txt_rent5.Name = "txt_rent5";
            txt_rent5.Size = new Size(19, 15);
            txt_rent5.TabIndex = 0;
            txt_rent5.Text = "$2";
            // 
            // txt_rent6
            // 
            txt_rent6.AutoSize = true;
            txt_rent6.Location = new Point(0, 109);
            txt_rent6.Name = "txt_rent6";
            txt_rent6.Size = new Size(19, 15);
            txt_rent6.TabIndex = 0;
            txt_rent6.Text = "$2";
            // 
            // txt_rent4
            // 
            txt_rent4.AutoSize = true;
            txt_rent4.Location = new Point(0, 63);
            txt_rent4.Name = "txt_rent4";
            txt_rent4.Size = new Size(19, 15);
            txt_rent4.TabIndex = 0;
            txt_rent4.Text = "$2";
            // 
            // txt_rent3
            // 
            txt_rent3.AutoSize = true;
            txt_rent3.Location = new Point(0, 43);
            txt_rent3.Name = "txt_rent3";
            txt_rent3.Size = new Size(19, 15);
            txt_rent3.TabIndex = 0;
            txt_rent3.Text = "$2";
            // 
            // txt_rent2
            // 
            txt_rent2.AutoSize = true;
            txt_rent2.Location = new Point(0, 21);
            txt_rent2.Name = "txt_rent2";
            txt_rent2.Size = new Size(19, 15);
            txt_rent2.TabIndex = 0;
            txt_rent2.Text = "$2";
            // 
            // txt_rent1
            // 
            txt_rent1.AutoSize = true;
            txt_rent1.Location = new Point(0, 0);
            txt_rent1.Name = "txt_rent1";
            txt_rent1.Size = new Size(19, 15);
            txt_rent1.TabIndex = 0;
            txt_rent1.Text = "$2";
            // 
            // btn_buy
            // 
            btn_buy.Location = new Point(205, 346);
            btn_buy.Name = "btn_buy";
            btn_buy.Size = new Size(110, 25);
            btn_buy.TabIndex = 10;
            btn_buy.Text = "Buy House";
            btn_buy.UseVisualStyleBackColor = true;
            btn_buy.Visible = false;
            btn_buy.Click += Upgrade;
            // 
            // btn_sell
            // 
            btn_sell.Location = new Point(205, 375);
            btn_sell.Name = "btn_sell";
            btn_sell.Size = new Size(110, 25);
            btn_sell.TabIndex = 10;
            btn_sell.Text = "Auction Property";
            btn_sell.UseVisualStyleBackColor = true;
            btn_sell.Visible = false;
            btn_sell.Click += Downgrade;
            // 
            // btn_trade
            // 
            btn_trade.Location = new Point(205, 405);
            btn_trade.Name = "btn_trade";
            btn_trade.Size = new Size(100, 25);
            btn_trade.TabIndex = 10;
            btn_trade.Text = "Offer Trade";
            btn_trade.UseVisualStyleBackColor = true;
            btn_trade.Visible = false;
            btn_trade.Click += OfferTrade;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(376, 350);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 19;
            label2.Text = "Players Money";
            // 
            // txt_p4value
            // 
            txt_p4value.AutoSize = true;
            txt_p4value.Location = new Point(473, 410);
            txt_p4value.Name = "txt_p4value";
            txt_p4value.Size = new Size(25, 15);
            txt_p4value.TabIndex = 15;
            txt_p4value.Text = "$60";
            txt_p4value.Visible = false;
            // 
            // txt_p3value
            // 
            txt_p3value.AutoSize = true;
            txt_p3value.Location = new Point(473, 380);
            txt_p3value.Name = "txt_p3value";
            txt_p3value.Size = new Size(25, 15);
            txt_p3value.TabIndex = 16;
            txt_p3value.Text = "$60";
            txt_p3value.Visible = false;
            // 
            // txt_p2value
            // 
            txt_p2value.AutoSize = true;
            txt_p2value.Location = new Point(379, 410);
            txt_p2value.Name = "txt_p2value";
            txt_p2value.Size = new Size(25, 15);
            txt_p2value.TabIndex = 17;
            txt_p2value.Text = "$60";
            // 
            // txt_p1value
            // 
            txt_p1value.AutoSize = true;
            txt_p1value.Location = new Point(379, 380);
            txt_p1value.Name = "txt_p1value";
            txt_p1value.Size = new Size(25, 15);
            txt_p1value.TabIndex = 18;
            txt_p1value.Text = "$60";
            // 
            // txt_p4money
            // 
            txt_p4money.AutoSize = true;
            txt_p4money.Location = new Point(470, 395);
            txt_p4money.Name = "txt_p4money";
            txt_p4money.Size = new Size(88, 15);
            txt_p4money.TabIndex = 11;
            txt_p4money.Text = "Player 4 Money";
            txt_p4money.Visible = false;
            // 
            // txt_p3money
            // 
            txt_p3money.AutoSize = true;
            txt_p3money.Location = new Point(470, 365);
            txt_p3money.Name = "txt_p3money";
            txt_p3money.Size = new Size(88, 15);
            txt_p3money.TabIndex = 12;
            txt_p3money.Text = "Player 3 Money";
            txt_p3money.Visible = false;
            // 
            // txt_p2money
            // 
            txt_p2money.AutoSize = true;
            txt_p2money.Location = new Point(376, 395);
            txt_p2money.Name = "txt_p2money";
            txt_p2money.Size = new Size(88, 15);
            txt_p2money.TabIndex = 13;
            txt_p2money.Text = "Player 2 Money";
            // 
            // txt_p1money
            // 
            txt_p1money.AutoSize = true;
            txt_p1money.Location = new Point(376, 365);
            txt_p1money.Name = "txt_p1money";
            txt_p1money.Size = new Size(88, 15);
            txt_p1money.TabIndex = 14;
            txt_p1money.Text = "Player 1 Money";
            // 
            // btn_bankrupt
            // 
            btn_bankrupt.Location = new Point(315, 405);
            btn_bankrupt.Name = "btn_bankrupt";
            btn_bankrupt.Size = new Size(60, 25);
            btn_bankrupt.TabIndex = 20;
            btn_bankrupt.Text = "Bankrupt";
            btn_bankrupt.UseVisualStyleBackColor = true;
            btn_bankrupt.Visible = false;
            btn_bankrupt.Click += Bankrupt;
            // 
            // btn_check
            // 
            btn_check.Location = new Point(315, 375);
            btn_check.Name = "btn_check";
            btn_check.Size = new Size(60, 25);
            btn_check.TabIndex = 20;
            btn_check.Text = "Check";
            btn_check.UseVisualStyleBackColor = true;
            btn_check.Visible = false;
            btn_check.Click += CheckMoney;
            // 
            // btn_close
            // 
            btn_close.Location = new Point(492, 12);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(60, 25);
            btn_close.TabIndex = 20;
            btn_close.Text = "Close";
            btn_close.UseVisualStyleBackColor = true;
            btn_close.Click += Close;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(559, 436);
            Controls.Add(btn_close);
            Controls.Add(btn_check);
            Controls.Add(btn_bankrupt);
            Controls.Add(label2);
            Controls.Add(txt_p4value);
            Controls.Add(txt_p3value);
            Controls.Add(txt_p2value);
            Controls.Add(txt_p1value);
            Controls.Add(txt_p4money);
            Controls.Add(txt_p3money);
            Controls.Add(txt_p2money);
            Controls.Add(txt_p1money);
            Controls.Add(btn_trade);
            Controls.Add(btn_sell);
            Controls.Add(btn_buy);
            Controls.Add(pnl_price);
            Controls.Add(pic_card);
            Controls.Add(btn_player4);
            Controls.Add(btn_player3);
            Controls.Add(btn_player2);
            Controls.Add(btn_player1);
            Controls.Add(btn_bank);
            Controls.Add(list_properties);
            MaximumSize = new Size(575, 475);
            MinimumSize = new Size(575, 475);
            Name = "Form5";
            Text = "Form5";
            Load += LoadForm;
            ((System.ComponentModel.ISupportInitialize)pic_card).EndInit();
            pnl_price.ResumeLayout(false);
            pnl_price.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox list_properties;
        private Button btn_bank;
        private Button btn_player1;
        private Button btn_player2;
        private Button btn_player3;
        private Button btn_player4;
        private PictureBox pic_card;
        private Panel pnl_price;
        private Label txt_rent7;
        private Label txt_rent5;
        private Label txt_rent6;
        private Label txt_rent4;
        private Label txt_rent3;
        private Label txt_rent2;
        private Label txt_rent1;
        private Button btn_buy;
        private Button btn_sell;
        private Button btn_trade;
        private Label label2;
        private Label txt_p4value;
        private Label txt_p3value;
        private Label txt_p2value;
        private Label txt_p1value;
        private Label txt_p4money;
        private Label txt_p3money;
        private Label txt_p2money;
        private Label txt_p1money;
        private Button btn_bankrupt;
        public Button btn_check;
        public Button btn_close;
    }
}