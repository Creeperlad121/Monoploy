namespace Monoploy
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            pic_deed = new PictureBox();
            btn_buy = new Button();
            btn_auction = new Button();
            btn_pay = new Button();
            txt_valuelabel = new Label();
            txt_value = new Label();
            label2 = new Label();
            txt_p1money = new Label();
            txt_p1value = new Label();
            txt_p2money = new Label();
            txt_p2value = new Label();
            txt_p3money = new Label();
            txt_p3value = new Label();
            txt_p4money = new Label();
            txt_p4value = new Label();
            btn_bid1 = new Button();
            btn_bid10 = new Button();
            btn_bid100 = new Button();
            txt_bittittle = new Label();
            txt_bidvalue = new Label();
            txt_currentbidder = new Label();
            txt_bidderplayer = new Label();
            btn_surrender = new Button();
            txt_rent1 = new Label();
            txt_rent2 = new Label();
            txt_rent3 = new Label();
            txt_rent4 = new Label();
            txt_rent6 = new Label();
            txt_rent5 = new Label();
            txt_rent7 = new Label();
            pnl_price = new Panel();
            ((System.ComponentModel.ISupportInitialize)pic_deed).BeginInit();
            pnl_price.SuspendLayout();
            SuspendLayout();
            // 
            // pic_deed
            // 
            pic_deed.Image = (Image)resources.GetObject("pic_deed.Image");
            pic_deed.Location = new Point(0, 0);
            pic_deed.Margin = new Padding(3, 2, 3, 2);
            pic_deed.Name = "pic_deed";
            pic_deed.Size = new Size(161, 221);
            pic_deed.SizeMode = PictureBoxSizeMode.StretchImage;
            pic_deed.TabIndex = 0;
            pic_deed.TabStop = false;
            // 
            // btn_buy
            // 
            btn_buy.Location = new Point(178, 182);
            btn_buy.Margin = new Padding(3, 2, 3, 2);
            btn_buy.Name = "btn_buy";
            btn_buy.Size = new Size(47, 22);
            btn_buy.TabIndex = 1;
            btn_buy.Text = "Buy";
            btn_buy.UseVisualStyleBackColor = true;
            btn_buy.Visible = false;
            btn_buy.Click += BuyProperty;
            // 
            // btn_auction
            // 
            btn_auction.Location = new Point(232, 182);
            btn_auction.Margin = new Padding(3, 2, 3, 2);
            btn_auction.Name = "btn_auction";
            btn_auction.Size = new Size(63, 22);
            btn_auction.TabIndex = 1;
            btn_auction.Text = "Auction";
            btn_auction.UseVisualStyleBackColor = true;
            btn_auction.Visible = false;
            btn_auction.Click += StartAuction;
            // 
            // btn_pay
            // 
            btn_pay.Location = new Point(301, 182);
            btn_pay.Margin = new Padding(3, 2, 3, 2);
            btn_pay.Name = "btn_pay";
            btn_pay.Size = new Size(47, 22);
            btn_pay.TabIndex = 1;
            btn_pay.Text = "Pay";
            btn_pay.UseVisualStyleBackColor = true;
            btn_pay.Visible = false;
            btn_pay.Click += PayRent;
            // 
            // txt_valuelabel
            // 
            txt_valuelabel.AutoSize = true;
            txt_valuelabel.Location = new Point(178, 7);
            txt_valuelabel.Name = "txt_valuelabel";
            txt_valuelabel.Size = new Size(83, 15);
            txt_valuelabel.TabIndex = 2;
            txt_valuelabel.Text = "Property Value";
            // 
            // txt_value
            // 
            txt_value.AutoSize = true;
            txt_value.Location = new Point(182, 22);
            txt_value.Name = "txt_value";
            txt_value.Size = new Size(25, 15);
            txt_value.TabIndex = 3;
            txt_value.Text = "$60";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(288, 39);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 4;
            label2.Text = "Players Money";
            // 
            // txt_p1money
            // 
            txt_p1money.AutoSize = true;
            txt_p1money.Location = new Point(288, 54);
            txt_p1money.Name = "txt_p1money";
            txt_p1money.Size = new Size(88, 15);
            txt_p1money.TabIndex = 2;
            txt_p1money.Text = "Player 1 Money";
            // 
            // txt_p1value
            // 
            txt_p1value.AutoSize = true;
            txt_p1value.Location = new Point(291, 69);
            txt_p1value.Name = "txt_p1value";
            txt_p1value.Size = new Size(25, 15);
            txt_p1value.TabIndex = 3;
            txt_p1value.Text = "$60";
            // 
            // txt_p2money
            // 
            txt_p2money.AutoSize = true;
            txt_p2money.Location = new Point(288, 84);
            txt_p2money.Name = "txt_p2money";
            txt_p2money.Size = new Size(88, 15);
            txt_p2money.TabIndex = 2;
            txt_p2money.Text = "Player 2 Money";
            // 
            // txt_p2value
            // 
            txt_p2value.AutoSize = true;
            txt_p2value.Location = new Point(291, 99);
            txt_p2value.Name = "txt_p2value";
            txt_p2value.Size = new Size(25, 15);
            txt_p2value.TabIndex = 3;
            txt_p2value.Text = "$60";
            // 
            // txt_p3money
            // 
            txt_p3money.AutoSize = true;
            txt_p3money.Location = new Point(288, 114);
            txt_p3money.Name = "txt_p3money";
            txt_p3money.Size = new Size(88, 15);
            txt_p3money.TabIndex = 2;
            txt_p3money.Text = "Player 3 Money";
            txt_p3money.Visible = false;
            // 
            // txt_p3value
            // 
            txt_p3value.AutoSize = true;
            txt_p3value.Location = new Point(291, 129);
            txt_p3value.Name = "txt_p3value";
            txt_p3value.Size = new Size(25, 15);
            txt_p3value.TabIndex = 3;
            txt_p3value.Text = "$60";
            txt_p3value.Visible = false;
            // 
            // txt_p4money
            // 
            txt_p4money.AutoSize = true;
            txt_p4money.Location = new Point(288, 144);
            txt_p4money.Name = "txt_p4money";
            txt_p4money.Size = new Size(88, 15);
            txt_p4money.TabIndex = 2;
            txt_p4money.Text = "Player 4 Money";
            txt_p4money.Visible = false;
            // 
            // txt_p4value
            // 
            txt_p4value.AutoSize = true;
            txt_p4value.Location = new Point(291, 159);
            txt_p4value.Name = "txt_p4value";
            txt_p4value.Size = new Size(25, 15);
            txt_p4value.TabIndex = 3;
            txt_p4value.Text = "$60";
            txt_p4value.Visible = false;
            // 
            // btn_bid1
            // 
            btn_bid1.Location = new Point(178, 77);
            btn_bid1.Margin = new Padding(3, 2, 3, 2);
            btn_bid1.Name = "btn_bid1";
            btn_bid1.Size = new Size(82, 22);
            btn_bid1.TabIndex = 5;
            btn_bid1.Text = "Bid $1";
            btn_bid1.UseVisualStyleBackColor = true;
            btn_bid1.Visible = false;
            btn_bid1.Click += Bid1;
            // 
            // btn_bid10
            // 
            btn_bid10.Location = new Point(178, 104);
            btn_bid10.Margin = new Padding(3, 2, 3, 2);
            btn_bid10.Name = "btn_bid10";
            btn_bid10.Size = new Size(82, 22);
            btn_bid10.TabIndex = 5;
            btn_bid10.Text = "Bid $10";
            btn_bid10.UseVisualStyleBackColor = true;
            btn_bid10.Visible = false;
            btn_bid10.Click += Bid10;
            // 
            // btn_bid100
            // 
            btn_bid100.Location = new Point(178, 130);
            btn_bid100.Margin = new Padding(3, 2, 3, 2);
            btn_bid100.Name = "btn_bid100";
            btn_bid100.Size = new Size(82, 22);
            btn_bid100.TabIndex = 5;
            btn_bid100.Text = "Bid $100";
            btn_bid100.UseVisualStyleBackColor = true;
            btn_bid100.Visible = false;
            btn_bid100.Click += Bid100;
            // 
            // txt_bittittle
            // 
            txt_bittittle.AutoSize = true;
            txt_bittittle.Location = new Point(182, 39);
            txt_bittittle.Name = "txt_bittittle";
            txt_bittittle.Size = new Size(67, 15);
            txt_bittittle.TabIndex = 6;
            txt_bittittle.Text = "Current Bid";
            txt_bittittle.Visible = false;
            // 
            // txt_bidvalue
            // 
            txt_bidvalue.AutoSize = true;
            txt_bidvalue.Location = new Point(182, 54);
            txt_bidvalue.Name = "txt_bidvalue";
            txt_bidvalue.Size = new Size(19, 15);
            txt_bidvalue.TabIndex = 7;
            txt_bidvalue.Text = "$0";
            txt_bidvalue.Visible = false;
            // 
            // txt_currentbidder
            // 
            txt_currentbidder.AutoSize = true;
            txt_currentbidder.Location = new Point(288, 7);
            txt_currentbidder.Name = "txt_currentbidder";
            txt_currentbidder.Size = new Size(84, 15);
            txt_currentbidder.TabIndex = 2;
            txt_currentbidder.Text = "Current Bidder";
            txt_currentbidder.Visible = false;
            // 
            // txt_bidderplayer
            // 
            txt_bidderplayer.AutoSize = true;
            txt_bidderplayer.Location = new Point(288, 22);
            txt_bidderplayer.Name = "txt_bidderplayer";
            txt_bidderplayer.Size = new Size(39, 15);
            txt_bidderplayer.TabIndex = 2;
            txt_bidderplayer.Text = "Player";
            txt_bidderplayer.Visible = false;
            // 
            // btn_surrender
            // 
            btn_surrender.Location = new Point(179, 155);
            btn_surrender.Margin = new Padding(3, 2, 3, 2);
            btn_surrender.Name = "btn_surrender";
            btn_surrender.Size = new Size(82, 22);
            btn_surrender.TabIndex = 5;
            btn_surrender.Text = "Surrender";
            btn_surrender.UseVisualStyleBackColor = true;
            btn_surrender.Visible = false;
            btn_surrender.Click += Surrender;
            // 
            // txt_rent1
            // 
            txt_rent1.AutoSize = true;
            txt_rent1.Location = new Point(3, 0);
            txt_rent1.Name = "txt_rent1";
            txt_rent1.Size = new Size(19, 15);
            txt_rent1.TabIndex = 0;
            txt_rent1.Text = "$2";
            // 
            // txt_rent2
            // 
            txt_rent2.AutoSize = true;
            txt_rent2.Location = new Point(3, 14);
            txt_rent2.Name = "txt_rent2";
            txt_rent2.Size = new Size(19, 15);
            txt_rent2.TabIndex = 0;
            txt_rent2.Text = "$2";
            // 
            // txt_rent3
            // 
            txt_rent3.AutoSize = true;
            txt_rent3.Location = new Point(3, 29);
            txt_rent3.Name = "txt_rent3";
            txt_rent3.Size = new Size(19, 15);
            txt_rent3.TabIndex = 0;
            txt_rent3.Text = "$2";
            // 
            // txt_rent4
            // 
            txt_rent4.AutoSize = true;
            txt_rent4.Location = new Point(3, 44);
            txt_rent4.Name = "txt_rent4";
            txt_rent4.Size = new Size(19, 15);
            txt_rent4.TabIndex = 0;
            txt_rent4.Text = "$2";
            // 
            // txt_rent6
            // 
            txt_rent6.AutoSize = true;
            txt_rent6.Location = new Point(3, 75);
            txt_rent6.Name = "txt_rent6";
            txt_rent6.Size = new Size(19, 15);
            txt_rent6.TabIndex = 0;
            txt_rent6.Text = "$2";
            // 
            // txt_rent5
            // 
            txt_rent5.AutoSize = true;
            txt_rent5.Location = new Point(3, 60);
            txt_rent5.Name = "txt_rent5";
            txt_rent5.Size = new Size(19, 15);
            txt_rent5.TabIndex = 0;
            txt_rent5.Text = "$2";
            // 
            // txt_rent7
            // 
            txt_rent7.AutoSize = true;
            txt_rent7.Location = new Point(3, 94);
            txt_rent7.Name = "txt_rent7";
            txt_rent7.Size = new Size(19, 15);
            txt_rent7.TabIndex = 0;
            txt_rent7.Text = "$2";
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
            pnl_price.Location = new Point(110, 55);
            pnl_price.Name = "pnl_price";
            pnl_price.Size = new Size(47, 109);
            pnl_price.TabIndex = 8;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 221);
            Controls.Add(pnl_price);
            Controls.Add(txt_bidvalue);
            Controls.Add(txt_bittittle);
            Controls.Add(btn_surrender);
            Controls.Add(btn_bid100);
            Controls.Add(btn_bid10);
            Controls.Add(btn_bid1);
            Controls.Add(label2);
            Controls.Add(txt_p4value);
            Controls.Add(txt_p3value);
            Controls.Add(txt_p2value);
            Controls.Add(txt_p1value);
            Controls.Add(txt_value);
            Controls.Add(txt_bidderplayer);
            Controls.Add(txt_currentbidder);
            Controls.Add(txt_p4money);
            Controls.Add(txt_p3money);
            Controls.Add(txt_p2money);
            Controls.Add(txt_p1money);
            Controls.Add(txt_valuelabel);
            Controls.Add(btn_auction);
            Controls.Add(btn_pay);
            Controls.Add(btn_buy);
            Controls.Add(pic_deed);
            Margin = new Padding(3, 2, 3, 2);
            MaximumSize = new Size(400, 260);
            MinimumSize = new Size(400, 260);
            Name = "Form4";
            Text = "Form4";
            Load += LoadForm;
            ((System.ComponentModel.ISupportInitialize)pic_deed).EndInit();
            pnl_price.ResumeLayout(false);
            pnl_price.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pic_deed;
        private Button btn_buy;
        private Button btn_auction;
        private Button btn_pay;
        private Label txt_valuelabel;
        private Label txt_value;
        private Label label2;
        private Label txt_p1money;
        private Label txt_p1value;
        private Label txt_p2money;
        private Label txt_p2value;
        private Label txt_p3money;
        private Label txt_p3value;
        private Label txt_p4money;
        private Label txt_p4value;
        private Button btn_bid1;
        private Button btn_bid10;
        private Button btn_bid100;
        private Label txt_bittittle;
        private Label txt_bidvalue;
        private Label txt_currentbidder;
        private Label txt_bidderplayer;
        private Button btn_surrender;
        private Label txt_rent1;
        private Label txt_rent2;
        private Label txt_rent3;
        private Label txt_rent4;
        private Label txt_rent6;
        private Label txt_rent5;
        private Label txt_rent7;
        private Panel pnl_price;
    }
}