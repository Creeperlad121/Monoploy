using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monoploy
{
    public partial class Form4 : Form
    {
        ImageClass imageClass = new();
        private Form1 mainform;
        public string currentdeed;
        public int deedowner = 0;
        public int rentowed;
        public int currentbid;
        public int bidcycle;
        public bool special = false;
        public string auction;

        public Form4(Form1 form, bool special, string auction)
        {
            this.special = special;
            this.auction = auction;
            mainform = form;
            InitializeComponent();
        }

        private void LoadForm(object sender, EventArgs e)
        {
            string spotcheck = mainform.playerpositions[mainform.currentplayer].ToString();
            if (auction != "0") spotcheck = auction;
            var rentTextBoxes = new[] { txt_rent1, txt_rent2, txt_rent3, txt_rent4, txt_rent5, txt_rent6, txt_rent7 };
            txt_p1value.Text = mainform.playermoney[1].ToString("C");
            txt_p2value.Text = mainform.playermoney[2].ToString("C");
            if (mainform.numberofplayers > 3) { txt_p3money.Visible = true; txt_p3value.Visible = true; txt_p3value.Text = mainform.playermoney[3].ToString("C"); }
            if (mainform.numberofplayers > 4) { txt_p4money.Visible = true; txt_p4value.Visible = true; txt_p4value.Text = mainform.playermoney[4].ToString("C"); }
            foreach (var owner in mainform.properties)
            {
                foreach (string property in owner)
                {
                    string[] bits = property.Split(',');
                    if (bits[1] == spotcheck)
                    {
                        currentdeed = property;
                        txt_value.Text = "$" + bits[3];
                        pic_deed.Image = imageClass.GetPropertyImage(bits[1]);
                        for (int i = 0; i < rentTextBoxes.Length; i++)
                        {
                            rentTextBoxes[i].Text = (int.Parse(bits[4]) * mainform.rentmulti[i]).ToString("$#");
                        }
                        if (deedowner == 0)
                        {
                            btn_auction.Visible = true;
                            if (mainform.playermoney[mainform.currentplayer] - int.Parse(bits[3]) > 0) { btn_buy.Visible = true; }
                        }
                        else if (auction == "0")
                        {
                            if (mainform.currentplayer == deedowner)
                            {
                                MessageBox.Show("You own this, No need to pay!");
                                this.DialogResult = DialogResult.OK;
                                return;
                            }
                            else
                            {
                                rentTextBoxes[int.Parse(bits[5])].Font = new Font(rentTextBoxes[int.Parse(bits[5])].Font, FontStyle.Bold);
                                SetupRent();
                            }
                        }
                        if (bits[0] == "8" || bits[0] == "9") { pnl_price.Visible = false; }
                        if (auction != "0")
                        {
                            StartAuction(null, null);
                        }
                        return;
                    }
                }
                deedowner += 1;
            }
        }

        private void BuyProperty(object sender, EventArgs e)
        {
            string[] bits = currentdeed.Split(',');
            Buy(mainform.currentplayer, int.Parse(bits[3]));
        }

        public void Buy(int buyer, int cost)
        {
            mainform.properties[buyer].Add(currentdeed);
            mainform.properties[0].Remove(currentdeed);
            mainform.playermoney[buyer] -= cost;
            mainform.FullSetCheck();
            this.Close();
        }

        private void StartAuction(object sender, EventArgs e)
        {
            bidcycle = mainform.currentplayer - 1;
            for (int i = 1; i < mainform.outgame.Length; i++)
            {
                if (mainform.outgame[i])
                {
                    surrendered[i] = 1;
                }
            }
            AuctionContinue();
            btn_auction.Visible = false;
            btn_buy.Visible = false;
            btn_surrender.Visible = true;
            txt_bittittle.Visible = true;
            txt_bidvalue.Visible = true;
            txt_currentbidder.Visible = true;
            txt_bidderplayer.Visible = true;
        }

        private void AuctionContinue()
        {
            bidcycle += 1;
            if (bidcycle > mainform.numberofplayers) bidcycle = 1;
            if (surrendered[bidcycle] == 1)
            {
                AuctionContinue();
                return;
            }
            if (surrendered.Sum() >= 4)
            {
                MessageBox.Show($"Player {bidcycle} Wins Auction");
                Buy(bidcycle, currentbid);
            }
            txt_bidvalue.Text = currentbid.ToString("C");
            txt_bidderplayer.Text = $"Player {bidcycle}";
            if (mainform.playermoney[bidcycle] - currentbid < 1) btn_bid1.Visible = false; else btn_bid1.Visible = true;
            if (mainform.playermoney[bidcycle] - currentbid < 10) btn_bid10.Visible = false; else btn_bid10.Visible = true;
            if (mainform.playermoney[bidcycle] - currentbid < 100) btn_bid100.Visible = false; else btn_bid100.Visible = true;
        }

        private void Bid1(object sender, EventArgs e)
        {
            currentbid += 1;
            AuctionContinue();
        }

        private void Bid10(object sender, EventArgs e)
        {
            currentbid += 10;
            AuctionContinue();
        }

        private void Bid100(object sender, EventArgs e)
        {
            currentbid += 100;
            AuctionContinue();
        }
        public int[] surrendered = { 1, 0, 0, 0, 0 };
        private void Surrender(object sender, EventArgs e)
        {
            surrendered[bidcycle] = 1;
            AuctionContinue();
        }

        public void SetupRent()
        {
            string[] bits = currentdeed.Split(',');
            rentowed = int.Parse(bits[4]) * mainform.rentmulti[int.Parse(bits[5])];
            btn_pay.Visible = true;
            if (bits[0] == "8")
            {
                int check = 0;
                foreach (string property in mainform.properties[deedowner])
                {
                    string[] parts = property.Split(',');
                    if (parts[0] == "8") check++;
                }
                rentowed = 25 * (int)Math.Pow(2, check - 1);
                if (special) { rentowed = rentowed * 2; } //Chance Card special case
            }
            else if (bits[0] == "9")
            {
                int check = 0;
                foreach (string property in mainform.properties[deedowner])
                {
                    string[] parts = property.Split(',');
                    if (parts[0] == "9") check++;
                }
                if (check == 1) { rentowed = mainform.dicetotal * 4; }
                if (check == 2) { rentowed = mainform.dicetotal * 10; }
                if (special) { rentowed = mainform.dicetotal * 10; } //Chance Card special case
            }
            txt_value.Text = rentowed.ToString("C");
            txt_valuelabel.Text = "Rent Owed:";
        }

        private void PayRent(object sender, EventArgs e)
        {
            mainform.playermoney[mainform.currentplayer] -= rentowed;
            mainform.playermoney[deedowner] += rentowed;
            this.Close();
        }
    }
}
