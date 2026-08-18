namespace Monoploy
{
    partial class Form6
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
            pnl_price = new Panel();
            txt_rent7 = new Label();
            txt_rent5 = new Label();
            txt_rent6 = new Label();
            txt_rent4 = new Label();
            txt_rent3 = new Label();
            txt_rent2 = new Label();
            txt_rent1 = new Label();
            pic_sendcard = new PictureBox();
            list_sendproperties = new ListBox();
            list_sendoffer = new ListBox();
            btn_sendoffer = new Button();
            btn_sendunoffer = new Button();
            txt_sendmoney = new TextBox();
            label1 = new Label();
            btn_sendaddmoney = new Button();
            btn_sendaccept = new Button();
            txt_sendplayer = new Label();
            list_getoffer = new ListBox();
            list_getproperties = new ListBox();
            btn_getunoffer = new Button();
            btn_getoffer = new Button();
            pic_getcard = new PictureBox();
            pnl_gprice = new Panel();
            txt_grent7 = new Label();
            txt_grent5 = new Label();
            txt_grent6 = new Label();
            txt_grent4 = new Label();
            txt_grent3 = new Label();
            txt_grent2 = new Label();
            txt_grent1 = new Label();
            txt_getmoney = new TextBox();
            label10 = new Label();
            btn_getaddmoney = new Button();
            cmb_getplayer = new ComboBox();
            label11 = new Label();
            btn_getaccept = new Button();
            btn_bothaccept = new Button();
            label2 = new Label();
            txt_sendowned = new Label();
            label3 = new Label();
            txt_getowned = new Label();
            pic_sendaccept = new PictureBox();
            pic_getaccept = new PictureBox();
            btn_cancel = new Button();
            label4 = new Label();
            txt_sendvalue = new Label();
            label5 = new Label();
            txt_getvalue = new Label();
            pnl_price.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic_sendcard).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic_getcard).BeginInit();
            pnl_gprice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic_sendaccept).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic_getaccept).BeginInit();
            SuspendLayout();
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
            pnl_price.Location = new Point(466, 136);
            pnl_price.Name = "pnl_price";
            pnl_price.Size = new Size(47, 145);
            pnl_price.TabIndex = 12;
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
            // pic_sendcard
            // 
            pic_sendcard.Image = Properties.Resources._0_1;
            pic_sendcard.Location = new Point(332, 60);
            pic_sendcard.Name = "pic_sendcard";
            pic_sendcard.Size = new Size(347, 299);
            pic_sendcard.TabIndex = 11;
            pic_sendcard.TabStop = false;
            // 
            // list_sendproperties
            // 
            list_sendproperties.FormattingEnabled = true;
            list_sendproperties.ItemHeight = 15;
            list_sendproperties.Location = new Point(13, 60);
            list_sendproperties.Name = "list_sendproperties";
            list_sendproperties.Size = new Size(130, 379);
            list_sendproperties.TabIndex = 10;
            list_sendproperties.SelectedIndexChanged += SendPic;
            // 
            // list_sendoffer
            // 
            list_sendoffer.FormattingEnabled = true;
            list_sendoffer.ItemHeight = 15;
            list_sendoffer.Location = new Point(189, 60);
            list_sendoffer.Name = "list_sendoffer";
            list_sendoffer.Size = new Size(130, 379);
            list_sendoffer.TabIndex = 10;
            list_sendoffer.SelectedIndexChanged += SendPic;
            // 
            // btn_sendoffer
            // 
            btn_sendoffer.Location = new Point(149, 216);
            btn_sendoffer.Name = "btn_sendoffer";
            btn_sendoffer.Size = new Size(34, 23);
            btn_sendoffer.TabIndex = 13;
            btn_sendoffer.Text = ">>";
            btn_sendoffer.UseVisualStyleBackColor = true;
            btn_sendoffer.Click += SendOffer;
            // 
            // btn_sendunoffer
            // 
            btn_sendunoffer.Location = new Point(149, 245);
            btn_sendunoffer.Name = "btn_sendunoffer";
            btn_sendunoffer.Size = new Size(34, 23);
            btn_sendunoffer.TabIndex = 14;
            btn_sendunoffer.Text = "<<";
            btn_sendunoffer.UseVisualStyleBackColor = true;
            btn_sendunoffer.Click += SendUnoffer;
            // 
            // txt_sendmoney
            // 
            txt_sendmoney.Location = new Point(332, 401);
            txt_sendmoney.Name = "txt_sendmoney";
            txt_sendmoney.Size = new Size(100, 23);
            txt_sendmoney.TabIndex = 15;
            txt_sendmoney.KeyPress += IntValidation;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(332, 383);
            label1.Name = "label1";
            label1.Size = new Size(74, 15);
            label1.TabIndex = 16;
            label1.Text = "Money Offer";
            // 
            // btn_sendaddmoney
            // 
            btn_sendaddmoney.Location = new Point(438, 401);
            btn_sendaddmoney.Name = "btn_sendaddmoney";
            btn_sendaddmoney.Size = new Size(84, 23);
            btn_sendaddmoney.TabIndex = 17;
            btn_sendaddmoney.Text = "Add to offer";
            btn_sendaddmoney.UseVisualStyleBackColor = true;
            btn_sendaddmoney.Click += SendMoney;
            // 
            // btn_sendaccept
            // 
            btn_sendaccept.Location = new Point(528, 401);
            btn_sendaccept.Name = "btn_sendaccept";
            btn_sendaccept.Size = new Size(84, 23);
            btn_sendaccept.TabIndex = 17;
            btn_sendaccept.Text = "Accept offer";
            btn_sendaccept.UseVisualStyleBackColor = true;
            btn_sendaccept.Click += SendAccept;
            // 
            // txt_sendplayer
            // 
            txt_sendplayer.AutoSize = true;
            txt_sendplayer.Location = new Point(13, 28);
            txt_sendplayer.Name = "txt_sendplayer";
            txt_sendplayer.Size = new Size(107, 15);
            txt_sendplayer.TabIndex = 16;
            txt_sendplayer.Text = "Player 1 Trade offer";
            // 
            // list_getoffer
            // 
            list_getoffer.FormattingEnabled = true;
            list_getoffer.ItemHeight = 15;
            list_getoffer.Location = new Point(1038, 60);
            list_getoffer.Name = "list_getoffer";
            list_getoffer.Size = new Size(130, 379);
            list_getoffer.TabIndex = 10;
            list_getoffer.SelectedIndexChanged += GetPic;
            // 
            // list_getproperties
            // 
            list_getproperties.FormattingEnabled = true;
            list_getproperties.ItemHeight = 15;
            list_getproperties.Location = new Point(1214, 60);
            list_getproperties.Name = "list_getproperties";
            list_getproperties.Size = new Size(130, 379);
            list_getproperties.TabIndex = 10;
            list_getproperties.SelectedIndexChanged += GetPic;
            // 
            // btn_getunoffer
            // 
            btn_getunoffer.Location = new Point(1174, 245);
            btn_getunoffer.Name = "btn_getunoffer";
            btn_getunoffer.Size = new Size(34, 23);
            btn_getunoffer.TabIndex = 13;
            btn_getunoffer.Text = ">>";
            btn_getunoffer.UseVisualStyleBackColor = true;
            btn_getunoffer.Click += GetUnoffer;
            // 
            // btn_getoffer
            // 
            btn_getoffer.Location = new Point(1174, 216);
            btn_getoffer.Name = "btn_getoffer";
            btn_getoffer.Size = new Size(34, 23);
            btn_getoffer.TabIndex = 14;
            btn_getoffer.Text = "<<";
            btn_getoffer.UseVisualStyleBackColor = true;
            btn_getoffer.Click += GetOffer;
            // 
            // pic_getcard
            // 
            pic_getcard.Image = Properties.Resources._0_1;
            pic_getcard.Location = new Point(685, 60);
            pic_getcard.Name = "pic_getcard";
            pic_getcard.Size = new Size(347, 299);
            pic_getcard.TabIndex = 11;
            pic_getcard.TabStop = false;
            // 
            // pnl_gprice
            // 
            pnl_gprice.BackColor = Color.White;
            pnl_gprice.Controls.Add(txt_grent7);
            pnl_gprice.Controls.Add(txt_grent5);
            pnl_gprice.Controls.Add(txt_grent6);
            pnl_gprice.Controls.Add(txt_grent4);
            pnl_gprice.Controls.Add(txt_grent3);
            pnl_gprice.Controls.Add(txt_grent2);
            pnl_gprice.Controls.Add(txt_grent1);
            pnl_gprice.Location = new Point(819, 136);
            pnl_gprice.Name = "pnl_gprice";
            pnl_gprice.Size = new Size(47, 145);
            pnl_gprice.TabIndex = 12;
            // 
            // txt_grent7
            // 
            txt_grent7.AutoSize = true;
            txt_grent7.Location = new Point(0, 130);
            txt_grent7.Name = "txt_grent7";
            txt_grent7.Size = new Size(19, 15);
            txt_grent7.TabIndex = 0;
            txt_grent7.Text = "$2";
            // 
            // txt_grent5
            // 
            txt_grent5.AutoSize = true;
            txt_grent5.Location = new Point(0, 85);
            txt_grent5.Name = "txt_grent5";
            txt_grent5.Size = new Size(19, 15);
            txt_grent5.TabIndex = 0;
            txt_grent5.Text = "$2";
            // 
            // txt_grent6
            // 
            txt_grent6.AutoSize = true;
            txt_grent6.Location = new Point(0, 109);
            txt_grent6.Name = "txt_grent6";
            txt_grent6.Size = new Size(19, 15);
            txt_grent6.TabIndex = 0;
            txt_grent6.Text = "$2";
            // 
            // txt_grent4
            // 
            txt_grent4.AutoSize = true;
            txt_grent4.Location = new Point(0, 63);
            txt_grent4.Name = "txt_grent4";
            txt_grent4.Size = new Size(19, 15);
            txt_grent4.TabIndex = 0;
            txt_grent4.Text = "$2";
            // 
            // txt_grent3
            // 
            txt_grent3.AutoSize = true;
            txt_grent3.Location = new Point(0, 43);
            txt_grent3.Name = "txt_grent3";
            txt_grent3.Size = new Size(19, 15);
            txt_grent3.TabIndex = 0;
            txt_grent3.Text = "$2";
            // 
            // txt_grent2
            // 
            txt_grent2.AutoSize = true;
            txt_grent2.Location = new Point(0, 21);
            txt_grent2.Name = "txt_grent2";
            txt_grent2.Size = new Size(19, 15);
            txt_grent2.TabIndex = 0;
            txt_grent2.Text = "$2";
            // 
            // txt_grent1
            // 
            txt_grent1.AutoSize = true;
            txt_grent1.Location = new Point(0, 0);
            txt_grent1.Name = "txt_grent1";
            txt_grent1.Size = new Size(19, 15);
            txt_grent1.TabIndex = 0;
            txt_grent1.Text = "$2";
            // 
            // txt_getmoney
            // 
            txt_getmoney.Location = new Point(819, 401);
            txt_getmoney.Name = "txt_getmoney";
            txt_getmoney.Size = new Size(100, 23);
            txt_getmoney.TabIndex = 15;
            txt_getmoney.Visible = false;
            txt_getmoney.KeyPress += IntValidation;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(819, 383);
            label10.Name = "label10";
            label10.Size = new Size(74, 15);
            label10.TabIndex = 16;
            label10.Text = "Money Offer";
            label10.Visible = false;
            // 
            // btn_getaddmoney
            // 
            btn_getaddmoney.Location = new Point(925, 401);
            btn_getaddmoney.Name = "btn_getaddmoney";
            btn_getaddmoney.Size = new Size(84, 23);
            btn_getaddmoney.TabIndex = 17;
            btn_getaddmoney.Text = "Add to offer";
            btn_getaddmoney.UseVisualStyleBackColor = true;
            btn_getaddmoney.Visible = false;
            btn_getaddmoney.Click += GetMoney;
            // 
            // cmb_getplayer
            // 
            cmb_getplayer.FormattingEnabled = true;
            cmb_getplayer.Location = new Point(1038, 28);
            cmb_getplayer.Name = "cmb_getplayer";
            cmb_getplayer.Size = new Size(69, 23);
            cmb_getplayer.TabIndex = 18;
            cmb_getplayer.SelectedIndexChanged += GetPlayer;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(1113, 31);
            label11.Name = "label11";
            label11.Size = new Size(63, 15);
            label11.TabIndex = 19;
            label11.Text = "Trade offer";
            // 
            // btn_getaccept
            // 
            btn_getaccept.Location = new Point(729, 401);
            btn_getaccept.Name = "btn_getaccept";
            btn_getaccept.Size = new Size(84, 23);
            btn_getaccept.TabIndex = 17;
            btn_getaccept.Text = "Accept offer";
            btn_getaccept.UseVisualStyleBackColor = true;
            btn_getaccept.Visible = false;
            btn_getaccept.Click += GetAccept;
            // 
            // btn_bothaccept
            // 
            btn_bothaccept.Location = new Point(639, 12);
            btn_bothaccept.Name = "btn_bothaccept";
            btn_bothaccept.Size = new Size(84, 23);
            btn_bothaccept.TabIndex = 17;
            btn_bothaccept.Text = "Accept offer";
            btn_bothaccept.UseVisualStyleBackColor = true;
            btn_bothaccept.Visible = false;
            btn_bothaccept.Click += BothAccept;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(332, 368);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 16;
            label2.Text = "Money Owned:";
            // 
            // txt_sendowned
            // 
            txt_sendowned.AutoSize = true;
            txt_sendowned.Location = new Point(426, 368);
            txt_sendowned.Name = "txt_sendowned";
            txt_sendowned.Size = new Size(37, 15);
            txt_sendowned.TabIndex = 16;
            txt_sendowned.Text = "$1500";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(819, 368);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 16;
            label3.Text = "Money Owned:";
            label3.Visible = false;
            // 
            // txt_getowned
            // 
            txt_getowned.AutoSize = true;
            txt_getowned.Location = new Point(913, 368);
            txt_getowned.Name = "txt_getowned";
            txt_getowned.Size = new Size(37, 15);
            txt_getowned.TabIndex = 16;
            txt_getowned.Text = "$1500";
            txt_getowned.Visible = false;
            // 
            // pic_sendaccept
            // 
            pic_sendaccept.Image = Properties.Resources.Tickmark;
            pic_sendaccept.Location = new Point(583, 4);
            pic_sendaccept.Name = "pic_sendaccept";
            pic_sendaccept.Size = new Size(50, 50);
            pic_sendaccept.SizeMode = PictureBoxSizeMode.StretchImage;
            pic_sendaccept.TabIndex = 20;
            pic_sendaccept.TabStop = false;
            pic_sendaccept.Visible = false;
            // 
            // pic_getaccept
            // 
            pic_getaccept.Image = Properties.Resources.Tickmark;
            pic_getaccept.Location = new Point(729, 4);
            pic_getaccept.Name = "pic_getaccept";
            pic_getaccept.Size = new Size(50, 50);
            pic_getaccept.SizeMode = PictureBoxSizeMode.StretchImage;
            pic_getaccept.TabIndex = 20;
            pic_getaccept.TabStop = false;
            pic_getaccept.Visible = false;
            // 
            // btn_cancel
            // 
            btn_cancel.Location = new Point(639, 430);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(84, 23);
            btn_cancel.TabIndex = 17;
            btn_cancel.Text = "Cancel Trade";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += Canel;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(528, 368);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 16;
            label4.Text = "Property Value:";
            // 
            // txt_sendvalue
            // 
            txt_sendvalue.AutoSize = true;
            txt_sendvalue.Location = new Point(622, 368);
            txt_sendvalue.Name = "txt_sendvalue";
            txt_sendvalue.Size = new Size(25, 15);
            txt_sendvalue.TabIndex = 16;
            txt_sendvalue.Text = "$50";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(685, 368);
            label5.Name = "label5";
            label5.Size = new Size(86, 15);
            label5.TabIndex = 16;
            label5.Text = "Property Value:";
            // 
            // txt_getvalue
            // 
            txt_getvalue.AutoSize = true;
            txt_getvalue.Location = new Point(779, 368);
            txt_getvalue.Name = "txt_getvalue";
            txt_getvalue.Size = new Size(25, 15);
            txt_getvalue.TabIndex = 16;
            txt_getvalue.Text = "$50";
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1359, 461);
            Controls.Add(pic_getaccept);
            Controls.Add(pic_sendaccept);
            Controls.Add(label11);
            Controls.Add(cmb_getplayer);
            Controls.Add(btn_getaccept);
            Controls.Add(btn_cancel);
            Controls.Add(btn_bothaccept);
            Controls.Add(btn_sendaccept);
            Controls.Add(btn_getaddmoney);
            Controls.Add(btn_sendaddmoney);
            Controls.Add(txt_getowned);
            Controls.Add(txt_getvalue);
            Controls.Add(txt_sendvalue);
            Controls.Add(txt_sendowned);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(txt_sendplayer);
            Controls.Add(label10);
            Controls.Add(label1);
            Controls.Add(txt_getmoney);
            Controls.Add(txt_sendmoney);
            Controls.Add(btn_getoffer);
            Controls.Add(btn_sendunoffer);
            Controls.Add(btn_getunoffer);
            Controls.Add(btn_sendoffer);
            Controls.Add(pnl_gprice);
            Controls.Add(pnl_price);
            Controls.Add(pic_getcard);
            Controls.Add(pic_sendcard);
            Controls.Add(list_getproperties);
            Controls.Add(list_getoffer);
            Controls.Add(list_sendoffer);
            Controls.Add(list_sendproperties);
            MaximumSize = new Size(1375, 500);
            MinimumSize = new Size(1375, 500);
            Name = "Form6";
            Text = "Form6";
            Load += LoadForm;
            pnl_price.ResumeLayout(false);
            pnl_price.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pic_sendcard).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic_getcard).EndInit();
            pnl_gprice.ResumeLayout(false);
            pnl_gprice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pic_sendaccept).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic_getaccept).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnl_price;
        private Label txt_rent7;
        private Label txt_rent5;
        private Label txt_rent6;
        private Label txt_rent4;
        private Label txt_rent3;
        private Label txt_rent2;
        private Label txt_rent1;
        private PictureBox pic_sendcard;
        private ListBox list_sendproperties;
        private ListBox list_sendoffer;
        private Button btn_sendoffer;
        private Button btn_sendunoffer;
        private TextBox txt_sendmoney;
        private Label label1;
        private Button btn_sendaddmoney;
        private Button btn_sendaccept;
        private Label txt_sendplayer;
        private ListBox list_getoffer;
        private ListBox list_getproperties;
        private Button btn_getunoffer;
        private Button btn_getoffer;
        private PictureBox pic_getcard;
        private Panel pnl_gprice;
        private Label txt_grent7;
        private Label txt_grent5;
        private Label txt_grent6;
        private Label txt_grent4;
        private Label txt_grent3;
        private Label txt_grent2;
        private Label txt_grent1;
        private TextBox txt_getmoney;
        private Label label10;
        private Button btn_getaddmoney;
        private ComboBox cmb_getplayer;
        private Label label11;
        private Button btn_getaccept;
        private Button btn_bothaccept;
        private Label label2;
        private Label txt_sendowned;
        private Label label3;
        private Label txt_getowned;
        private PictureBox pic_sendaccept;
        private PictureBox pic_getaccept;
        private Button btn_cancel;
        private Label label4;
        private Label txt_sendvalue;
        private Label label5;
        private Label txt_getvalue;
    }
}